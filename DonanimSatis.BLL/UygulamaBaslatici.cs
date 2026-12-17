using DonanimSatis.DAL.Context;

namespace DonanimSatis.BLL;

/// <summary>
/// Arayüzün veri katmanını doğrudan bilmemesi için açılış işlemleri buradan yapılır.
/// </summary>
public static class UygulamaBaslatici
{
    public static void Baslat() => VeritabaniBaslatici.Baslat();
}
