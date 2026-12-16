using DonanimSatis.Entities.Abstract;
using DonanimSatis.Entities.Enums;

namespace DonanimSatis.Entities.Concrete;

/// <summary>
/// Uygulamaya giriş yapan personel. Şifre düz metin olarak değil,
/// hash'lenmiş hâliyle saklanır.
/// </summary>
public class Kullanici : BaseEntity
{
    public string KullaniciAdi { get; set; }
    public string SifreHash { get; set; }
    public string AdSoyad { get; set; }
    public KullaniciRol Rol { get; set; } = KullaniciRol.SatisPersoneli;
    public bool Aktif { get; set; } = true;

    public List<Satis> Satislar { get; set; } = new();

    public override string ToString() => AdSoyad;
}
