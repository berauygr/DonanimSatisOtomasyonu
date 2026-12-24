using DonanimSatis.BLL.Exceptions;
using DonanimSatis.DAL.Abstract;
using DonanimSatis.DAL.Concrete;
using DonanimSatis.Entities.Concrete;

namespace DonanimSatis.BLL.Servisler;

public class YorumServisi : BaseServis<Yorum>
{
    public YorumServisi() : this(new Repository<Yorum>()) { }

    public YorumServisi(IRepository<Yorum> repo) : base(repo) { }

    public override List<Yorum> Listele() =>
        Repo.GetirHepsi(null, y => y.Urun.Marka, y => y.Musteri)
            .OrderByDescending(y => y.OlusturmaTarihi)
            .ToList();

    public List<Yorum> UrunYorumlari(int urunId) =>
        Repo.GetirHepsi(y => y.UrunId == urunId, y => y.Musteri)
            .OrderByDescending(y => y.OlusturmaTarihi)
            .ToList();

    public double OrtalamaPuan(int urunId)
    {
        var yorumlar = UrunYorumlari(urunId);
        return yorumlar.Count == 0 ? 0 : Math.Round(yorumlar.Average(y => y.Puan), 1);
    }

    protected override void Dogrula(Yorum yorum)
    {
        if (yorum.UrunId <= 0)
            throw new ValidationException("Yorum yapılacak ürünü seçin.");
        if (yorum.MusteriId <= 0)
            throw new ValidationException("Yorumu yapan müşteriyi seçin.");
    }
}
