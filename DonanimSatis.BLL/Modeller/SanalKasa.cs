using DonanimSatis.BLL.Servisler;
using DonanimSatis.Entities.Concrete;

namespace DonanimSatis.BLL.Modeller;

/// <summary>Sanal kasadaki altı yuva. Her yuvaya bir kategori takılır.</summary>
public enum YuvaTuru
{
    Islemci,
    Anakart,
    Ram,
    EkranKarti,
    Depolama,
    GucKaynagi
}

public static class YuvaTuruBilgisi
{
    /// <summary>Anakart üzerindeki baskı etiketi (tasarımdaki gibi).</summary>
    public static string Etiket(this YuvaTuru yuva) => yuva switch
    {
        YuvaTuru.Islemci => "CPU1",
        YuvaTuru.Anakart => "ANAKART",
        YuvaTuru.Ram => "DIMM_A1..B2",
        YuvaTuru.EkranKarti => "PCIE_X16",
        YuvaTuru.Depolama => "M2_1",
        YuvaTuru.GucKaynagi => "ATX_PWR",
        _ => yuva.ToString()
    };

    public static string KategoriAdi(this YuvaTuru yuva) => yuva switch
    {
        YuvaTuru.Islemci => "İşlemci",
        YuvaTuru.Anakart => "Anakart",
        YuvaTuru.Ram => "RAM",
        YuvaTuru.EkranKarti => "Ekran Kartı",
        YuvaTuru.Depolama => "Depolama",
        YuvaTuru.GucKaynagi => "Güç Kaynağı",
        _ => yuva.ToString()
    };

    /// <summary>Bir ürünün hangi yuvaya takılacağını türünden bulur (desen eşleştirme).</summary>
    public static YuvaTuru YuvasiNe(Urun urun) => urun switch
    {
        Islemci => YuvaTuru.Islemci,
        Anakart => YuvaTuru.Anakart,
        Ram => YuvaTuru.Ram,
        EkranKarti => YuvaTuru.EkranKarti,
        Depolama => YuvaTuru.Depolama,
        GucKaynagi => YuvaTuru.GucKaynagi,
        _ => throw new ArgumentException("Bilinmeyen ürün türü.")
    };

    public static bool UygunMu(this YuvaTuru yuva, Urun urun) => urun != null && YuvasiNe(urun) == yuva;
}

/// <summary>Bir adayın, kasadaki mevcut parçalarla birlikte durumu.</summary>
public enum AdayDurumu { Uyumlu, Uyari, Uyumsuz, StoktaYok }

public record AdayDegerlendirmesi(Urun Urun, AdayDurumu Durum, string Mesaj);

/// <summary>
/// Sanal kasa: yuvalara takılan parçaları tutar. Satışa geçerken içeriği Sepet'e çevrilir.
/// Arayüz kasayı çizer, kuralları bu sınıf ve UyumlulukServisi bilir.
/// </summary>
public class SanalKasa
{
    private readonly Dictionary<YuvaTuru, Urun> _yuvalar = new();
    private readonly UyumlulukServisi _uyumluluk;

    public SanalKasa(UyumlulukServisi uyumluluk = null)
    {
        _uyumluluk = uyumluluk ?? new UyumlulukServisi();
    }

    public static IReadOnlyList<YuvaTuru> TumYuvalar { get; } = Enum.GetValues<YuvaTuru>();

    public Urun this[YuvaTuru yuva] => _yuvalar.GetValueOrDefault(yuva);

    public IEnumerable<Urun> Parcalar => _yuvalar.Values;

    public int DoluYuvaSayisi => _yuvalar.Count;

    public bool BosMu => _yuvalar.Count == 0;

    public decimal ToplamTutar => _yuvalar.Values.Sum(u => u.Fiyat);

    /// <summary>Parçayı türüne uygun yuvaya takar; yuvada parça varsa onun yerine geçer.</summary>
    public void Tak(Urun urun)
    {
        ArgumentNullException.ThrowIfNull(urun);
        _yuvalar[YuvaTuruBilgisi.YuvasiNe(urun)] = urun;
    }

    public void Cikar(YuvaTuru yuva) => _yuvalar.Remove(yuva);

    public void Temizle() => _yuvalar.Clear();

    public UyumlulukSonucu Kontrol() => _uyumluluk.Kontrol(_yuvalar.Values);

    /// <summary>
    /// Aday parça ilgili yuvaya takılsaydı ne olurdu? Mevcut durumda zaten olan hatalar/uyarılar
    /// adayın suçu sayılmaz; sadece adayla birlikte yeni ortaya çıkanlar gösterilir.
    /// </summary>
    public AdayDegerlendirmesi Degerlendir(Urun aday)
    {
        if (!aday.StoktaVarMi)
            return new AdayDegerlendirmesi(aday, AdayDurumu.StoktaYok, "Stokta yok");

        var yuva = YuvaTuruBilgisi.YuvasiNe(aday);
        var simdiki = Kontrol();

        var deneme = _yuvalar.Where(p => p.Key != yuva).Select(p => p.Value).Append(aday);
        var sonuc = _uyumluluk.Kontrol(deneme);

        var yeniHata = sonuc.Hatalar.FirstOrDefault(h => !simdiki.Hatalar.Contains(h));
        if (yeniHata != null)
            return new AdayDegerlendirmesi(aday, AdayDurumu.Uyumsuz, yeniHata);

        var yeniUyari = sonuc.Uyarilar.FirstOrDefault(u => !simdiki.Uyarilar.Contains(u) && u != UyumlulukServisi.GucKaynagiYokUyarisi);
        if (yeniUyari != null)
            return new AdayDegerlendirmesi(aday, AdayDurumu.Uyari, yeniUyari);

        return new AdayDegerlendirmesi(aday, AdayDurumu.Uyumlu, "Uyumlu");
    }

    /// <summary>Bir yuvaya takılabilecek ürünleri durumlarıyla birlikte, uyumlular önce gelecek şekilde sıralar.</summary>
    public List<AdayDegerlendirmesi> Adaylar(YuvaTuru yuva, IEnumerable<Urun> tumUrunler) =>
        tumUrunler.Where(u => yuva.UygunMu(u))
                  .Select(Degerlendir)
                  .OrderBy(a => a.Durum)
                  .ThenBy(a => a.Urun.Fiyat)
                  .ToList();

    /// <summary>Boş yuva için en uygun fiyatlı uyumlu ve stokta olan ürün (yoksa null).</summary>
    public Urun EnUygunOneri(YuvaTuru yuva, IEnumerable<Urun> tumUrunler) =>
        Adaylar(yuva, tumUrunler).FirstOrDefault(a => a.Durum == AdayDurumu.Uyumlu)?.Urun;

    /// <summary>Satış için sepete çevirir (her parçadan 1 adet).</summary>
    public Sepet SepeteDonustur()
    {
        var sepet = new Sepet();
        foreach (var urun in _yuvalar.Values)
            sepet.Ekle(urun);
        return sepet;
    }
}
