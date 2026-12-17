using System.Security.Cryptography;
using System.Text;

namespace DonanimSatis.DAL.Yardimcilar;

/// <summary>
/// Şifreleri veritabanında düz metin yerine SHA256 özeti (hash) olarak saklamak için.
/// </summary>
public static class SifreHasher
{
    public static string Hashle(string sifre)
    {
        var baytlar = SHA256.HashData(Encoding.UTF8.GetBytes(sifre ?? string.Empty));
        return Convert.ToHexString(baytlar);
    }
}
