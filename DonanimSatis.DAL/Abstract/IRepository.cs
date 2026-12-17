using System.Linq.Expressions;
using DonanimSatis.Entities.Abstract;

namespace DonanimSatis.DAL.Abstract;

/// <summary>
/// Her tablo için ortak CRUD işlemleri. Generic (T) olduğu için
/// Marka, Musteri, Urun... hepsi aynı arayüzle yönetilir.
/// </summary>
public interface IRepository<T> where T : BaseEntity
{
    /// <param name="filtre">İsteğe bağlı koşul, örn: m => m.Ad == "AMD"</param>
    /// <param name="dahilEt">Birlikte yüklenecek ilişkiler, örn: u => u.Marka</param>
    List<T> GetirHepsi(Expression<Func<T, bool>> filtre = null, params Expression<Func<T, object>>[] dahilEt);

    T GetirId(int id, params Expression<Func<T, object>>[] dahilEt);

    void Ekle(T varlik);

    void Guncelle(T varlik);

    void Sil(int id);
}
