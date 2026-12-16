using DonanimSatis.Entities.Abstract;

namespace DonanimSatis.Entities.Concrete;

/// <summary>
/// Müşterinin bir ürüne yazdığı yorum. Yapay zeka bu yorumları özetleyecek.
/// </summary>
public class Yorum : BaseEntity
{
    private int _puan;
    private string _metin;

    public int UrunId { get; set; }
    public Urun Urun { get; set; }

    public int MusteriId { get; set; }
    public Musteri Musteri { get; set; }

    public int Puan
    {
        get => _puan;
        set
        {
            if (value < 1 || value > 5)
                throw new ArgumentException("Puan 1 ile 5 arasında olmalıdır.");
            _puan = value;
        }
    }

    public string Metin
    {
        get => _metin;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Yorum metni boş olamaz.");
            _metin = value.Trim();
        }
    }
}
