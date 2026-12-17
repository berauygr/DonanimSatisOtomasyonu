using DonanimSatis.BLL.Exceptions;
using DonanimSatis.DAL.Abstract;
using DonanimSatis.Entities.Abstract;
using Microsoft.EntityFrameworkCore;

namespace DonanimSatis.BLL.Servisler;

/// <summary>
/// Tüm servislerin soyut atası. Ortak CRUD akışını bir kez tanımlar:
/// önce doğrula, sonra repository'ye ilet, veritabanı hatasını anlamlı mesaja çevir.
/// Her alt servis sadece kendi Dogrula() kuralını yazar (Template Method deseni).
/// </summary>
public abstract class BaseServis<T> where T : BaseEntity
{
    protected readonly IRepository<T> Repo;

    protected BaseServis(IRepository<T> repo)
    {
        Repo = repo ?? throw new ArgumentNullException(nameof(repo));
    }

    public virtual List<T> Listele() => Repo.GetirHepsi();

    public virtual T Getir(int id) => Repo.GetirId(id);

    public virtual void Ekle(T varlik)
    {
        if (varlik == null)
            throw new ValidationException("Kaydedilecek bilgi bulunamadı.");

        Dogrula(varlik);
        Calistir(() => Repo.Ekle(varlik));
    }

    public virtual void Guncelle(T varlik)
    {
        if (varlik == null || varlik.Id <= 0)
            throw new ValidationException("Güncellenecek kayıt seçilmedi.");

        Dogrula(varlik);
        Calistir(() => Repo.Guncelle(varlik));
    }

    public virtual void Sil(int id)
    {
        if (id <= 0)
            throw new ValidationException("Silinecek kayıt seçilmedi.");

        Calistir(() => Repo.Sil(id),
            "Bu kayıt başka kayıtlarda kullanıldığı için silinemez (örneğin satışı yapılmış bir ürün veya müşteri).");
    }

    /// <summary>Her servis kendi iş kurallarını burada kontrol eder; hata varsa ValidationException fırlatır.</summary>
    protected abstract void Dogrula(T varlik);

    /// <summary>Veritabanı hatalarını kullanıcının anlayacağı ValidationException'a çevirir.</summary>
    protected static void Calistir(Action islem, string veritabaniHataMesaji = null)
    {
        try
        {
            islem();
        }
        catch (DbUpdateException ex)
        {
            var mesaj = veritabaniHataMesaji
                        ?? "Kayıt sırasında veritabanı hatası oluştu: " + (ex.InnerException?.Message ?? ex.Message);
            throw new ValidationException(mesaj, ex);
        }
        catch (InvalidOperationException ex)
        {
            throw new ValidationException(ex.Message, ex);
        }
    }
}
