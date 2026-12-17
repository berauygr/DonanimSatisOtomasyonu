using DonanimSatis.BLL.Exceptions;
using DonanimSatis.DAL.Abstract;
using DonanimSatis.DAL.Concrete;
using DonanimSatis.Entities.Concrete;

namespace DonanimSatis.BLL.Servisler;

public class MarkaServisi : BaseServis<Marka>
{
    public MarkaServisi() : this(new Repository<Marka>()) { }

    // Dışarıdan repository verilebilir (test veya farklı veri kaynağı için)
    public MarkaServisi(IRepository<Marka> repo) : base(repo) { }

    public override List<Marka> Listele() => base.Listele().OrderBy(m => m.Ad).ToList();

    protected override void Dogrula(Marka marka)
    {
        var ad = marka.Ad;
        if (Repo.GetirHepsi(m => m.Ad == ad && m.Id != marka.Id).Any())
            throw new ValidationException($"\"{ad}\" adında bir marka zaten var.");
    }
}
