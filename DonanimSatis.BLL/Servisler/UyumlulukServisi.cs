using System.Text;
using DonanimSatis.Entities.Concrete;

namespace DonanimSatis.BLL.Servisler;

public enum IsiSeviyesi { Yok, Dusuk, Orta, Yuksek }

/// <summary>Uyumluluk kontrolünün sonucu.</summary>
public class UyumlulukSonucu
{
    public List<string> Hatalar { get; } = new();
    public List<string> Uyarilar { get; } = new();
    public List<string> EksikParcalar { get; } = new();

    public int ToplamGucWatt { get; internal set; }

    /// <summary>Güç kaynağında %30 pay bırakınca önerilen en düşük watt.</summary>
    public int GerekenPsuWatt { get; internal set; }

    /// <summary>Isı yükü: işlemci TDP + ekran kartı TDP (soğutulması gereken ana kaynaklar).</summary>
    public int IsiYukuWatt { get; internal set; }

    public IsiSeviyesi IsiSeviyesi { get; internal set; }

    public List<string> SogutmaOnerileri { get; } = new();

    public bool UyumluMu => Hatalar.Count == 0;

    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.AppendLine(UyumluMu ? "✔ Parçalar birbiriyle uyumlu." : "✖ Uyumsuz parçalar var:");
        Hatalar.ForEach(h => sb.AppendLine("  • " + h));

        if (Uyarilar.Count > 0)
        {
            sb.AppendLine("Uyarılar:");
            Uyarilar.ForEach(u => sb.AppendLine("  • " + u));
        }

        if (EksikParcalar.Count > 0)
            sb.AppendLine("Eksik parçalar: " + string.Join(", ", EksikParcalar));

        sb.AppendLine($"Tahmini güç tüketimi: {ToplamGucWatt} W");
        if (IsiYukuWatt > 0)
            sb.AppendLine($"Isı yükü: {IsiYukuWatt} W ({IsiSeviyesi})");
        return sb.ToString();
    }
}

/// <summary>
/// Kural tabanlı (yapay zekasız) uyumluluk kontrolü.
/// Yapay zekanın önerdiği sistemler de bu servisle doğrulanacak.
/// </summary>
public class UyumlulukServisi
{
    /// <summary>Güç kaynağında bırakılacak pay: toplam tüketimin %30 fazlası.</summary>
    private const double GucPayi = 1.3;

    /// <summary>Isı seviyesi sınırları (W).</summary>
    public const int DusukIsiSiniri = 200;
    public const int YuksekIsiSiniri = 400;

    /// <summary>Bu TDP'nin üstündeki işlemcilere kutu fanı yetmez.</summary>
    private const int KutuFaniSiniri = 105;

    /// <summary>Güç kaynağı seçilmeden işlemci/ekran kartı takılınca verilen uyarı (sanal kasada ayrıca ele alınır).</summary>
    public const string GucKaynagiYokUyarisi = "Sistemde güç kaynağı yok; mevcut güç kaynağının yeterli olduğundan emin olun.";

    public UyumlulukSonucu Kontrol(IEnumerable<Urun> parcalar)
    {
        var liste = parcalar?.ToList() ?? new List<Urun>();
        var sonuc = new UyumlulukSonucu();

        // OfType<T>: listeden sadece istenen alt türü seçer
        var islemciler = liste.OfType<Islemci>().ToList();
        var anakartlar = liste.OfType<Anakart>().ToList();
        var ramler = liste.OfType<Ram>().ToList();
        var ekranKartlari = liste.OfType<EkranKarti>().ToList();
        var depolamalar = liste.OfType<Depolama>().ToList();
        var gucKaynaklari = liste.OfType<GucKaynagi>().ToList();

        if (islemciler.Count > 1) sonuc.Hatalar.Add("Sistemde birden fazla işlemci var.");
        if (anakartlar.Count > 1) sonuc.Hatalar.Add("Sistemde birden fazla anakart var.");
        if (gucKaynaklari.Count > 1) sonuc.Uyarilar.Add("Birden fazla güç kaynağı seçilmiş.");

        var islemci = islemciler.FirstOrDefault();
        var anakart = anakartlar.FirstOrDefault();
        var guc = gucKaynaklari.FirstOrDefault();

        // 1) Soket uyumu
        if (islemci != null && anakart != null &&
            !string.Equals(islemci.Soket, anakart.Soket, StringComparison.OrdinalIgnoreCase))
        {
            sonuc.Hatalar.Add($"İşlemci soketi ({islemci.Soket}) ile anakart soketi ({anakart.Soket}) uyumsuz.");
        }

        // 2) RAM tipi ve yuva sayısı
        if (ramler.Select(r => r.BellekTipi).Distinct().Count() > 1)
            sonuc.Hatalar.Add("Farklı tipte (DDR4/DDR5) RAM'ler birlikte kullanılamaz.");

        if (anakart != null)
        {
            foreach (var ram in ramler.Where(r => r.BellekTipi != anakart.BellekTipi).Distinct())
                sonuc.Hatalar.Add($"{ram} {ram.BellekTipi}, ancak anakart {anakart.BellekTipi} destekliyor.");

            var toplamModul = ramler.Sum(r => r.ModulSayisi);
            if (toplamModul > anakart.RamSlotSayisi)
                sonuc.Hatalar.Add($"Toplam {toplamModul} RAM modülü var, anakartta {anakart.RamSlotSayisi} yuva bulunuyor.");
        }

        // 3) Güç hesabı: her parça kendi tüketimini bilir (çok biçimlilik)
        sonuc.ToplamGucWatt = liste.Sum(p => p.GucTuketimiWatt);
        sonuc.GerekenPsuWatt = (int)Math.Ceiling(sonuc.ToplamGucWatt * GucPayi);

        if (guc != null)
        {
            var gerekenWatt = sonuc.GerekenPsuWatt;
            if (guc.Watt < gerekenWatt)
                sonuc.Hatalar.Add($"Güç kaynağı yetersiz: sistem yaklaşık {sonuc.ToplamGucWatt} W çekiyor, " +
                                  $"en az {gerekenWatt} W önerilir (seçilen: {guc.Watt} W).");

            foreach (var kart in ekranKartlari.Where(k => k.OnerilenPsuWatt > guc.Watt).Distinct())
                sonuc.Uyarilar.Add($"{kart} için üretici en az {kart.OnerilenPsuWatt} W güç kaynağı öneriyor.");
        }
        else if (islemci != null || ekranKartlari.Count > 0)
        {
            sonuc.Uyarilar.Add(GucKaynagiYokUyarisi);
        }

        // 4) Tam sistem için eksik parçalar (bilgi amaçlı)
        if (islemci == null) sonuc.EksikParcalar.Add("İşlemci");
        if (anakart == null) sonuc.EksikParcalar.Add("Anakart");
        if (ramler.Count == 0) sonuc.EksikParcalar.Add("RAM");
        if (depolamalar.Count == 0) sonuc.EksikParcalar.Add("Depolama");
        if (guc == null) sonuc.EksikParcalar.Add("Güç Kaynağı");

        // 5) Dahili grafiği olmayan işlemci + ekran kartı yok = görüntü alınamaz
        if (ekranKartlari.Count == 0 && islemci is { DahiliGrafikVar: false })
            sonuc.Uyarilar.Add($"{islemci} dahili grafik içermiyor; ekran kartı olmadan görüntü alınamaz.");

        // 6) Isı yükü ve soğutma önerisi (gerçek sıcaklık değil, TDP'ye dayalı tahmin)
        IsiYukuHesapla(sonuc, islemci, ekranKartlari);

        return sonuc;
    }

    private static void IsiYukuHesapla(UyumlulukSonucu sonuc, Islemci islemci, List<EkranKarti> ekranKartlari)
    {
        var islemciTdp = islemci?.TDP ?? 0;
        sonuc.IsiYukuWatt = islemciTdp + ekranKartlari.Sum(k => k.TDP);

        sonuc.IsiSeviyesi = sonuc.IsiYukuWatt switch
        {
            0 => IsiSeviyesi.Yok,
            < DusukIsiSiniri => IsiSeviyesi.Dusuk,
            <= YuksekIsiSiniri => IsiSeviyesi.Orta,
            _ => IsiSeviyesi.Yuksek
        };

        if (islemci != null)
        {
            sonuc.SogutmaOnerileri.Add(islemciTdp <= KutuFaniSiniri
                ? $"{islemciTdp} W işlemci: kutu fanı yeterli."
                : $"{islemciTdp} W işlemci: kule tipi hava soğutucu veya 240 mm sıvı soğutma önerilir.");
        }

        switch (sonuc.IsiSeviyesi)
        {
            case IsiSeviyesi.Dusuk:
                sonuc.SogutmaOnerileri.Add("1 arka egzoz fanı yeterli.");
                break;
            case IsiSeviyesi.Orta:
                sonuc.SogutmaOnerileri.Add("1 ön emiş + 1 arka egzoz fanı yeterli.");
                break;
            case IsiSeviyesi.Yuksek:
                sonuc.SogutmaOnerileri.Add("Yüksek ısı yükü: en az 3 kasa fanı (2 ön emiş + 1 arka egzoz) önerilir.");
                break;
        }
    }
}
