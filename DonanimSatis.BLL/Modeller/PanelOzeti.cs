using DonanimSatis.Entities.Concrete;

namespace DonanimSatis.BLL.Modeller;

/// <summary>Özet panelinde gösterilen tüm sayıları tek pakette taşır (arayüz hesap yapmaz).</summary>
public class PanelOzeti
{
    public decimal BuAyCiro { get; init; }
    public int BuAySatisSayisi { get; init; }
    public decimal AylikHedef { get; init; }
    public int HedefYuzdesi => AylikHedef <= 0 ? 0 : (int)Math.Min(100, Math.Round(BuAyCiro / AylikHedef * 100));

    /// <summary>Hedefe ulaşmak için ay sonuna kadar günlük gereken ortalama satış (hedef aşıldıysa 0).</summary>
    public decimal GunlukGereken { get; init; }

    public decimal BugunCiro { get; init; }
    public int StoktakiParca { get; init; }
    public double OrtalamaPuan { get; init; }
    public int YorumSayisi { get; init; }

    public List<KritikStok> KritikStoklar { get; init; } = new();
    public List<KategoriStok> KategoriStoklari { get; init; } = new();

    /// <summary>Son 30 günün günlük cirosu; satış olmayan günler 0 olarak yer alır.</summary>
    public List<GunlukCiro> GunlukCirolar { get; init; } = new();

    public List<Yorum> SonYorumlar { get; init; } = new();

    /// <summary>Çekirdek Zekâ kartında gösterilecek iki satırlık mesaj.</summary>
    public string Selamlama { get; set; }
    public string Oneri { get; set; }
}

public record KritikStok(int UrunId, string Urun, string Kategori, int Stok);

public record KategoriStok(string Kategori, int Adet);

public record GunlukCiro(DateTime Gun, decimal Tutar);
