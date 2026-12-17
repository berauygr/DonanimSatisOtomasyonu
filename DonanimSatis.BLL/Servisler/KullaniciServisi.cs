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

    /// <summary>Yeni kullanıcıyı şifresini hash'leyerek ekler.</summary>
    public void KullaniciEkle(Kullanici kullanici, string sifre)
    {
        if (string.IsNullOrWhiteSpace(sifre) || sifre.Length < MinSifreUzunlugu)
            throw new ValidationException($"Şifre en az {MinSifreUzunlugu} karakter olmalıdır.");

        kullanici.SifreHash = SifreHasher.Hashle(sifre);
        Ekle(kullanici);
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
