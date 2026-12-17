using DonanimSatis.Entities.Concrete;
using DonanimSatis.Entities.Enums;

namespace DonanimSatis.BLL.Servisler;

/// <summary>
/// Giriş yapmış kullanıcının bilgisini uygulama boyunca tutar.
/// Sadece KullaniciServisi oturum açabilir (internal set).
/// </summary>
public static class Oturum
{
    public static Kullanici AktifKullanici { get; private set; }

    public static bool GirisYapildiMi => AktifKullanici != null;

    public static bool AdminMi => AktifKullanici?.Rol == KullaniciRol.Admin;

    internal static void Ac(Kullanici kullanici) => AktifKullanici = kullanici;

    public static void Kapat() => AktifKullanici = null;
}
