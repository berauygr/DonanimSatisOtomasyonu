using DonanimSatis.BLL.Exceptions;
using DonanimSatis.Entities.Concrete;

namespace DonanimSatis.BLL.Modeller;

/// <summary>Sepetteki tek bir satır (ürün + adet).</summary>
public class SepetKalemi
{
    public Urun Urun { get; }
    public int Adet { get; internal set; }

    public SepetKalemi(Urun urun, int adet)
    {
        Urun = urun ?? throw new ArgumentNullException(nameof(urun));
        Adet = adet;
    }

    // Grid'de göstermek için kolay erişilen özellikler
    public string Kategori => Urun.KategoriAdi;
    public string UrunAdi => Urun.ToString();
    public decimal BirimFiyat => Urun.Fiyat;
    public decimal AraToplam => BirimFiyat * Adet;
}

/// <summary>
/// Satış ekranındaki alışveriş sepeti. Veritabanında değil, bellekte tutulur.
/// Kalemler listesi dışarıya salt okunur açılır (kapsülleme):
/// sepete sadece Ekle/Cikar metotlarıyla, kurallara uygun şekilde dokunulabilir.
/// </summary>
public class Sepet
{
    private readonly List<SepetKalemi> _kalemler = new();

    public IReadOnlyList<SepetKalemi> Kalemler => _kalemler;

    public bool BosMu => _kalemler.Count == 0;

    public int UrunSayisi => _kalemler.Sum(k => k.Adet);

    public decimal ToplamTutar => _kalemler.Sum(k => k.AraToplam);

    public void Ekle(Urun urun, int adet = 1)
    {
        if (urun == null)
            throw new ValidationException("Sepete eklenecek ürünü seçin.");
        if (adet <= 0)
            throw new ValidationException("Adet en az 1 olmalıdır.");

        var mevcut = _kalemler.FirstOrDefault(k => k.Urun.Id == urun.Id);
        var yeniAdet = (mevcut?.Adet ?? 0) + adet;

        if (yeniAdet > urun.Stok)
            throw new ValidationException($"Stokta yalnızca {urun.Stok} adet \"{urun}\" var.");

        if (mevcut == null)
            _kalemler.Add(new SepetKalemi(urun, adet));
        else
            mevcut.Adet = yeniAdet;
    }

    public void Cikar(int urunId) => _kalemler.RemoveAll(k => k.Urun.Id == urunId);

    public void Temizle() => _kalemler.Clear();

    /// <summary>Uyumluluk kontrolü için her ürünü adedi kadar tekrarlayan liste.</summary>
    public List<Urun> ParcaListesi() =>
        _kalemler.SelectMany(k => Enumerable.Repeat(k.Urun, k.Adet)).ToList();
}
