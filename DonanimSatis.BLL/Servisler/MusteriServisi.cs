using DonanimSatis.BLL.Exceptions;
using DonanimSatis.DAL.Abstract;
using DonanimSatis.DAL.Concrete;
using DonanimSatis.Entities.Concrete;

namespace DonanimSatis.BLL.Servisler;

public class MusteriServisi : BaseServis<Musteri>
{
    public MusteriServisi() : this(new Repository<Musteri>()) { }

    public MusteriServisi(IRepository<Musteri> repo) : base(repo) { }

    public override List<Musteri> Listele() =>
        base.Listele().OrderBy(m => m.Ad).ThenBy(m => m.Soyad).ToList();

    protected override void Dogrula(Musteri musteri)
    {
        if (!string.IsNullOrWhiteSpace(musteri.Telefon))
        {
            var rakamlar = new string(musteri.Telefon.Where(char.IsDigit).ToArray());
            if (rakamlar.Length < 10 || rakamlar.Length > 11)
                throw new ValidationException("Telefon numarası 10 veya 11 haneli olmalıdır (örn: 05321234567).");
            musteri.Telefon = rakamlar;
        }

        var eposta = musteri.Eposta;
        if (!string.IsNullOrWhiteSpace(eposta) &&
            Repo.GetirHepsi(m => m.Eposta == eposta && m.Id != musteri.Id).Any())
            throw new ValidationException("Bu e-posta adresiyle kayıtlı başka bir müşteri var.");
    }
}
