using DonanimSatis.Entities.Concrete;

namespace DonanimSatis.DAL.Abstract;

public interface ISatisRepository : IRepository<Satis>
{
    /// <summary>Satışı kaydeder ve ürün stoklarını tek bir işlem (transaction) içinde düşürür.</summary>
    void SatisKaydet(Satis satis);

    /// <summary>Satışları müşteri, personel ve ürün bilgileriyle birlikte getirir.</summary>
    List<Satis> GetirDetayli();
}
