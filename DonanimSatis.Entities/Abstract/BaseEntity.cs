namespace DonanimSatis.Entities.Abstract;

/// <summary>
/// Tüm varlıkların ortak atası. Soyut (abstract) olduğu için
/// tek başına nesnesi oluşturulamaz, sadece kalıtım için kullanılır.
/// </summary>
public abstract class BaseEntity : IEntity
{
    public int Id { get; set; }
    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
}
