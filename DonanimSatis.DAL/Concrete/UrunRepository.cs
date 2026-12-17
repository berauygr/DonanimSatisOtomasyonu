using DonanimSatis.DAL.Abstract;
using DonanimSatis.Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace DonanimSatis.DAL.Concrete;

/// <summary>
/// Kalıtım: Repository&lt;Urun&gt;'un tüm CRUD işlemlerini miras alır,
/// üstüne ürünlere özel sorguları ekler.
/// </summary>
public class UrunRepository : Repository<Urun>, IUrunRepository
{
    public List<Urun> GetirMarkaIle()
    {
        using var ctx = YeniBaglam();
        return Sirala(ctx.Urunler.AsNoTracking().Include(u => u.Marka).ToList());
    }

    public List<Urun> GetirStoktakiler()
    {
        using var ctx = YeniBaglam();
        return Sirala(ctx.Urunler.AsNoTracking().Include(u => u.Marka).Where(u => u.Stok > 0).ToList());
    }

    public List<TUrun> GetirTipe<TUrun>() where TUrun : Urun
    {
        using var ctx = YeniBaglam();
        return ctx.Urunler.AsNoTracking()
            .OfType<TUrun>()
            .Include(u => u.Marka)
            .OrderBy(u => u.Fiyat)
            .ToList();
    }

    // KategoriAdi veritabanında bir sütun değil (kodda hesaplanıyor), bu yüzden bellekte sıralıyoruz
    private static List<Urun> Sirala(List<Urun> urunler) =>
        urunler.OrderBy(u => u.KategoriAdi).ThenBy(u => u.Fiyat).ToList();
}
