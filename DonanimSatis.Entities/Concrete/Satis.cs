using DonanimSatis.Entities.Abstract;

namespace DonanimSatis.Entities.Concrete;

/// <summary>
/// Bir satış işlemi (fatura başlığı). Satış tarihi BaseEntity'deki OlusturmaTarihi'dir.
/// </summary>
public class Satis : BaseEntity
{
    public int MusteriId { get; set; }
    public Musteri Musteri { get; set; }

    public int KullaniciId { get; set; }
    public Kullanici Kullanici { get; set; }

    public decimal ToplamTutar { get; set; }
    public string Aciklama { get; set; }

    public List<SatisDetay> Detaylar { get; set; } = new();

    /// <summary>Satır toplamlarından genel toplamı hesaplar.</summary>
    public void ToplamiHesapla()
    {
        ToplamTutar = Detaylar.Sum(d => d.AraToplam);
    }
}
