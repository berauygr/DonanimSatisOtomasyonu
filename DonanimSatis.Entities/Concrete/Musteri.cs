using DonanimSatis.Entities.Abstract;

namespace DonanimSatis.Entities.Concrete;

public class Musteri : BaseEntity
{
    private string _ad;
    private string _soyad;
    private string _eposta;

    public string Ad
    {
        get => _ad;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Müşteri adı boş olamaz.");
            _ad = value.Trim();
        }
    }

    public string Soyad
    {
        get => _soyad;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Müşteri soyadı boş olamaz.");
            _soyad = value.Trim();
        }
    }

    public string Telefon { get; set; }

    public string Eposta
    {
        get => _eposta;
        set
        {
            // E-posta zorunlu değil, ama girildiyse geçerli olmalı
            if (!string.IsNullOrWhiteSpace(value) && !value.Contains('@'))
                throw new ArgumentException("Geçerli bir e-posta adresi girin.");
            _eposta = value?.Trim();
        }
    }

    public string Adres { get; set; }

    /// <summary>
    /// Kayıt bırakmadan alışveriş yapan müşteriler için tek bir özel kayıt kullanılır.
    /// Bu kayıt müşteri listesinde gösterilmez, düzenlenemez ve silinemez.
    /// </summary>
    public bool PerakendeMi { get; set; }

    public List<Satis> Satislar { get; set; } = new();
    public List<Yorum> Yorumlar { get; set; } = new();

    public string AdSoyad => $"{Ad} {Soyad}";

    public override string ToString() => AdSoyad;
}
