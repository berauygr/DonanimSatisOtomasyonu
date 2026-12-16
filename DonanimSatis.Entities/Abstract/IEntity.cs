namespace DonanimSatis.Entities.Abstract;

/// <summary>
/// Veritabanında saklanan her nesnenin bir Id'si olmak zorundadır.
/// Generic Repository bu arayüz sayesinde her tabloyla çalışabilir.
/// </summary>
public interface IEntity
{
    int Id { get; set; }
}
