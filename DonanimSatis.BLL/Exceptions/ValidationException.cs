namespace DonanimSatis.BLL.Exceptions;

/// <summary>
/// İş kuralı veya doğrulama hatası. Mesajı doğrudan kullanıcıya gösterilecek şekilde yazılır.
/// Arayüz bu hatayı yakalayıp (try/catch) uyarı kutusunda gösterir.
/// </summary>
public class ValidationException : Exception
{
    public ValidationException(string mesaj) : base(mesaj) { }

    public ValidationException(string mesaj, Exception icHata) : base(mesaj, icHata) { }
}
