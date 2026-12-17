using System.Linq.Expressions;
using DonanimSatis.DAL.Abstract;
using DonanimSatis.DAL.Context;
using DonanimSatis.Entities.Abstract;
using Microsoft.EntityFrameworkCore;

namespace DonanimSatis.DAL.Concrete;

/// <summary>
/// IRepository'nin EF Core ile yazılmış genel (generic) uygulaması.
/// Her işlem kendi kısa ömürlü DbContext'ini açıp kapatır; masaüstü uygulamada
/// bayat veri ve takip (tracking) sorunlarını önlemenin en basit yolu budur.
/// Metotlar virtual: özel repository'ler gerekirse bunları ezebilir (override).
/// </summary>
public class Repository<T> : IRepository<T> where T : BaseEntity
{
    protected AppDbContext YeniBaglam() => new AppDbContext();

    public virtual List<T> GetirHepsi(Expression<Func<T, bool>> filtre = null, params Expression<Func<T, object>>[] dahilEt)
    {
        using var ctx = YeniBaglam();
        IQueryable<T> sorgu = ctx.Set<T>().AsNoTracking();

        foreach (var iliski in dahilEt)
            sorgu = sorgu.Include(iliski);

        if (filtre != null)
            sorgu = sorgu.Where(filtre);

        return sorgu.ToList();
    }

    public virtual T GetirId(int id, params Expression<Func<T, object>>[] dahilEt)
    {
        using var ctx = YeniBaglam();
        IQueryable<T> sorgu = ctx.Set<T>().AsNoTracking();

        foreach (var iliski in dahilEt)
            sorgu = sorgu.Include(iliski);

        return sorgu.FirstOrDefault(x => x.Id == id);
    }

    public virtual void Ekle(T varlik)
    {
        using var ctx = YeniBaglam();
        ctx.Entry(varlik).State = EntityState.Added;

        // Varlığa bağlı nesneler (örn. Urun.Marka) zaten veritabanında var;
        // tekrar eklenmeye çalışılmasın diye sadece kök nesneyi "eklenecek" bırakıyoruz.
        ctx.ChangeTracker.DetectChanges();
        foreach (var giris in ctx.ChangeTracker.Entries().Where(g => !ReferenceEquals(g.Entity, varlik)).ToList())
            giris.State = EntityState.Unchanged;

        ctx.SaveChanges();
    }

    public virtual void Guncelle(T varlik)
    {
        using var ctx = YeniBaglam();
        var mevcut = ctx.Set<T>().Find(varlik.Id)
            ?? throw new InvalidOperationException("Güncellenecek kayıt bulunamadı.");

        // Sadece sütun değerlerini kopyalar (ilişkili nesnelere dokunmaz)
        ctx.Entry(mevcut).CurrentValues.SetValues(varlik);
        ctx.SaveChanges();
    }

    public virtual void Sil(int id)
    {
        using var ctx = YeniBaglam();
        var mevcut = ctx.Set<T>().Find(id);
        if (mevcut == null)
            return;

        ctx.Set<T>().Remove(mevcut);
        ctx.SaveChanges();
    }
}
