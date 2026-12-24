using DonanimSatis.BLL.Modeller;

namespace DonanimSatis.BLL.Servisler;

/// <summary>
/// Özet paneli için istatistikleri hesaplar. Kendi tablosu olmadığı için
/// diğer servisleri kullanır (bileşim / composition).
/// </summary>
public class PanelServisi
{
    /// <summary>Stok bu sayıya eşit veya altındaysa ürün "kritik" sayılır.</summary>
    public const int KritikStokEsigi = 3;

    /// <summary>Mağazanın aylık satış hedefi (örnek değer).</summary>
    public const decimal AylikHedef = 500_000m;

    private readonly UrunServisi _urunServisi;
    private readonly SatisServisi _satisServisi;
    private readonly YorumServisi _yorumServisi;

    public PanelServisi() : this(new UrunServisi(), new SatisServisi(), new YorumServisi()) { }

    public PanelServisi(UrunServisi urunServisi, SatisServisi satisServisi, YorumServisi yorumServisi)
    {
        _urunServisi = urunServisi;
        _satisServisi = satisServisi;
        _yorumServisi = yorumServisi;
    }

    public PanelOzeti OzetGetir()
    {
        var bugun = DateTime.Today;
        var ayBasi = new DateTime(bugun.Year, bugun.Month, 1);
        var kalanGun = DateTime.DaysInMonth(bugun.Year, bugun.Month) - bugun.Day + 1;

        var urunler = _urunServisi.Listele();
        var satislar = _satisServisi.Listele();
        var yorumlar = _yorumServisi.Listele();

        var buAy = satislar.Where(s => s.OlusturmaTarihi >= ayBasi).ToList();
        var buAyCiro = buAy.Sum(s => s.ToplamTutar);

        var kritikler = urunler
            .Where(u => u.Stok <= KritikStokEsigi)
            .OrderBy(u => u.Stok)
            .Select(u => new KritikStok(u.Id, u.ToString().Trim(), u.KategoriAdi, u.Stok))
            .ToList();

        // Son 30 gün: satış olmayan günler de grafikte 0 olarak görünsün
        var gunluk = Enumerable.Range(0, 30)
            .Select(i => bugun.AddDays(i - 29))
            .Select(gun => new GunlukCiro(gun, satislar.Where(s => s.OlusturmaTarihi.Date == gun).Sum(s => s.ToplamTutar)))
            .ToList();

        var ozet = new PanelOzeti
        {
            BuAyCiro = buAyCiro,
            BuAySatisSayisi = buAy.Count,
            AylikHedef = AylikHedef,
            GunlukGereken = buAyCiro >= AylikHedef ? 0 : Math.Ceiling((AylikHedef - buAyCiro) / kalanGun / 100) * 100,
            BugunCiro = satislar.Where(s => s.OlusturmaTarihi.Date == bugun).Sum(s => s.ToplamTutar),
            StoktakiParca = urunler.Sum(u => u.Stok),
            OrtalamaPuan = yorumlar.Count == 0 ? 0 : Math.Round(yorumlar.Average(y => y.Puan), 1),
            YorumSayisi = yorumlar.Count,
            KritikStoklar = kritikler,
            KategoriStoklari = urunler.GroupBy(u => u.KategoriAdi)
                                      .Select(g => new KategoriStok(g.Key, g.Sum(u => u.Stok)))
                                      .OrderByDescending(k => k.Adet)
                                      .ToList(),
            GunlukCirolar = gunluk,
            SonYorumlar = yorumlar.Take(3).ToList()
        };

        ozet.Selamlama = SelamlamaOlustur(ozet);
        ozet.Oneri = OneriOlustur(ozet);
        return ozet;
    }

    /// <summary>
    /// Şimdilik kural tabanlı. Yapay zeka servisi eklendiğinde bu mesajı Çekirdek Zekâ (Gemini) üretecek.
    /// </summary>
    private static string SelamlamaOlustur(PanelOzeti ozet)
    {
        var saat = DateTime.Now.Hour;
        var selam = saat < 12 ? "Günaydın" : saat < 18 ? "İyi günler" : "İyi akşamlar";
        var ad = Oturum.AktifKullanici?.AdSoyad ?? "";
        return $"{selam} {ad}! Aylık hedefte %{ozet.HedefYuzdesi} seviyesindeyiz.".Replace("  ", " ");
    }

    private static string OneriOlustur(PanelOzeti ozet)
    {
        var tukenenler = ozet.KritikStoklar.Where(k => k.Stok == 0).ToList();
        var kritikSayisi = ozet.KritikStoklar.Count - tukenenler.Count;

        if (tukenenler.Count == 1 && kritikSayisi > 0)
            return $"{tukenenler[0].Urun} tükendi, {kritikSayisi} ürün de kritik seviyede. Sipariş listesini senin için hazırladım.";
        if (tukenenler.Count > 1)
            return $"{tukenenler.Count} ürün tükendi, {kritikSayisi} ürün de kritik seviyede. Sipariş listesine göz at.";
        if (kritikSayisi > 0)
            return $"{kritikSayisi} ürün kritik stok seviyesinde. Sipariş listesini senin için hazırladım.";
        return "Stoklar yolunda görünüyor. Bugün sanal kasada bir sistem toplamaya ne dersin?";
    }
}
