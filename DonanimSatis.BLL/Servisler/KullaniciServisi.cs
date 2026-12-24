using DonanimSatis.BLL.Exceptions;
using DonanimSatis.DAL.Abstract;
using DonanimSatis.DAL.Concrete;
using DonanimSatis.DAL.Yardimcilar;
using DonanimSatis.Entities.Concrete;

namespace DonanimSatis.BLL.Servisler;

public class KullaniciServisi : BaseServis<Kullanici>
{
    private const int MinSifreUzunlugu = 6;

    public KullaniciServisi() : this(new Repository<Kullanici>()) { }

    public KullaniciServisi(IRepository<Kullanici> repo) : base(repo) { }

    /// <summary>Bilgiler doğruysa oturumu açar, yanlışsa ValidationException fırlatır.</summary>
    public Kullanici GirisYap(string kullaniciAdi, string sifre)
    {
        if (string.IsNullOrWhiteSpace(kullaniciAdi) || string.IsNullOrWhiteSpace(sifre))
            throw new ValidationException("Kullanıcı adı ve şifre boş bırakılamaz.");

        var ad = kullaniciAdi.Trim();
        var hash = SifreHasher.Hashle(sifre);

        var kullanici = Repo.GetirHepsi(k => k.KullaniciAdi == ad && k.SifreHash == hash && k.Aktif)
                            .FirstOrDefault()
                        ?? throw new ValidationException("Kullanıcı adı veya şifre hatalı.");

        Oturum.Ac(kullanici);
        return kullanici;
    }

    public override List<Kullanici> Listele() =>
        base.Listele().OrderBy(k => k.Rol).ThenBy(k => k.AdSoyad).ToList();

    /// <summary>Yeni kullanıcıyı şifresini hash'leyerek ekler (sadece yönetici).</summary>
    public void KullaniciEkle(Kullanici kullanici, string sifre)
    {
        YoneticiMi();

        if (string.IsNullOrWhiteSpace(sifre) || sifre.Length < MinSifreUzunlugu)
            throw new ValidationException($"Şifre en az {MinSifreUzunlugu} karakter olmalıdır.");

        kullanici.SifreHash = SifreHasher.Hashle(sifre);
        Ekle(kullanici);
    }

    /// <summary>Kullanıcının şifresini sıfırlar (sadece yönetici).</summary>
    public void SifreSifirla(int kullaniciId, string yeniSifre)
    {
        YoneticiMi();
        if (string.IsNullOrWhiteSpace(yeniSifre) || yeniSifre.Length < MinSifreUzunlugu)
            throw new ValidationException($"Şifre en az {MinSifreUzunlugu} karakter olmalıdır.");

        var kullanici = Getir(kullaniciId) ?? throw new ValidationException("Kullanıcı bulunamadı.");
        kullanici.SifreHash = SifreHasher.Hashle(yeniSifre);
        Guncelle(kullanici);
    }

    /// <summary>Hesabı pasif/aktif yapar. Pasif kullanıcı giriş yapamaz; kişi kendi hesabını kapatamaz.</summary>
    public void AktiflikDegistir(int kullaniciId)
    {
        YoneticiMi();
        if (Oturum.AktifKullanici?.Id == kullaniciId)
            throw new ValidationException("Kendi hesabınızı pasif yapamazsınız.");

        var kullanici = Getir(kullaniciId) ?? throw new ValidationException("Kullanıcı bulunamadı.");
        kullanici.Aktif = !kullanici.Aktif;
        Guncelle(kullanici);
    }

    public override void Sil(int id)
    {
        YoneticiMi();
        if (Oturum.AktifKullanici?.Id == id)
            throw new ValidationException("Kendi hesabınızı silemezsiniz.");
        base.Sil(id);
    }

    /// <summary>Rol yetkisi: kullanıcı yönetimi sadece yöneticiye açık.</summary>
    private static void YoneticiMi()
    {
        if (!Oturum.AdminMi)
            throw new ValidationException("Bu işlem için yönetici yetkisi gerekir.");
    }

    protected override void Dogrula(Kullanici kullanici)
    {
        if (string.IsNullOrWhiteSpace(kullanici.KullaniciAdi))
            throw new ValidationException("Kullanıcı adı boş olamaz.");

        if (string.IsNullOrWhiteSpace(kullanici.SifreHash))
            throw new ValidationException("Kullanıcının şifresi belirlenmemiş.");

        var ad = kullanici.KullaniciAdi.Trim();
        kullanici.KullaniciAdi = ad;
        if (Repo.GetirHepsi(k => k.KullaniciAdi == ad && k.Id != kullanici.Id).Any())
            throw new ValidationException("Bu kullanıcı adı zaten kullanılıyor.");
    }
}
