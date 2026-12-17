using DonanimSatis.Entities.Concrete;

namespace DonanimSatis.DAL.Abstract;

/// <summary>
/// Ürünlere özel sorgular. Ortak CRUD işlemlerini IRepository'den miras alır.
/// </summary>
public interface IUrunRepository : IRepository<Urun>
{
    List<Urun> GetirMarkaIle();

    List<Urun> GetirStoktakiler();

    /// <summary>Sadece belirli bir alt türü getirir, örn: GetirTipe&lt;Islemci&gt;()</summary>
    List<TUrun> GetirTipe<TUrun>() where TUrun : Urun;
}
