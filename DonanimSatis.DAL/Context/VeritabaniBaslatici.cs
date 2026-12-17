namespace DonanimSatis.DAL.Context;

/// <summary>
/// Uygulama açılırken veritabanını hazırlar: dosya yoksa oluşturur,
/// boşsa örnek verilerle doldurur.
/// </summary>
public static class VeritabaniBaslatici
{
    public static void Baslat()
    {
        using var ctx = new AppDbContext();
        ctx.Database.EnsureCreated();

        if (!ctx.Markalar.Any())
            VeriTohumlayici.Yukle(ctx);
    }
}
