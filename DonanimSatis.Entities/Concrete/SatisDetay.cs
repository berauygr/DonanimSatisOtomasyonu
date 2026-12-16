using DonanimSatis.Entities.Abstract;

namespace DonanimSatis.Entities.Concrete;

/// <summary>
/// Bir satıştaki tek bir ürün satırı. Satis ile Urun arasındaki
/// çoka-çok ilişkiyi kurar.
/// </summary>
public class SatisDetay : BaseEntity
{
    private int _adet;

    public int SatisId { get; set; }
    public Satis Satis { get; set; }

    public int UrunId { get; set; }
    public Urun Urun { get; set; }

    public int Adet
    {
        get => _adet;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Adet en az 1 olmalıdır.");
            _adet = value;
        }
    }

    /// <summary>Satış anındaki fiyat. Ürün fiyatı sonradan değişse de bu değişmez.</summary>
    public decimal BirimFiyat { get; set; }

    public decimal AraToplam => Adet * BirimFiyat;
}
