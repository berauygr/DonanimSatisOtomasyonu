using DonanimSatis.Entities.Abstract;

namespace DonanimSatis.Entities.Concrete;

/// <summary>
/// Tüm donanım parçalarının soyut atası.
/// İşlemci, ekran kartı, anakart vb. bu sınıftan türer (kalıtım).
/// EF Core hepsini tek bir "Urunler" tablosunda saklar (TPH - Table Per Hierarchy).
/// </summary>
public abstract class Urun : BaseEntity
{
    // Kapsülleme: alanlar private, dışarıya doğrulamalı property'ler açılır.
    private string _ad;
    private decimal _fiyat;
    private int _stok;

    public string Ad
    {
        get => _ad;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Ürün adı boş olamaz.");
            _ad = value.Trim();
        }
    }

    public decimal Fiyat
    {
        get => _fiyat;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Fiyat sıfırdan büyük olmalıdır.");
            _fiyat = value;
        }
    }

    public int Stok
    {
        get => _stok;
        set
        {
            if (value < 0)
                throw new ArgumentException("Stok negatif olamaz.");
            _stok = value;
        }
    }

    public string Aciklama { get; set; }

    // İlişki: her ürünün bir markası vardır
    public int MarkaId { get; set; }
    public Marka Marka { get; set; }

    public List<Yorum> Yorumlar { get; set; } = new();
    public List<SatisDetay> SatisDetaylari { get; set; } = new();

    // ---- Çok biçimlilik (polymorphism) ----

    /// <summary>Her alt sınıf kendi kategori adını döndürür.</summary>
    public abstract string KategoriAdi { get; }

    /// <summary>Her alt sınıf teknik özelliklerini kendine göre özetler.</summary>
    public abstract string OzellikOzeti();

    /// <summary>Parçanın yaklaşık güç tüketimi (W). Varsayılan 0, gerekenler ezer.</summary>
    public virtual int GucTuketimiWatt => 0;

    public bool StoktaVarMi => Stok > 0;

    public override string ToString() => $"{Marka?.Ad} {Ad}".Trim();
}
