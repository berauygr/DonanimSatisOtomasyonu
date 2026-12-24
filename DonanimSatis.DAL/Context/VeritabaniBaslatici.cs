using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace DonanimSatis.DAL.Context;

/// <summary>
/// Uygulama açılırken veritabanını hazırlar: dosya yoksa oluşturur,
/// boşsa örnek verilerle doldurur.
/// Migration kullanmadığımız için tablo yapısı değiştiğinde <see cref="SemaSurumu"/> bir artırılır;
/// eski sürümdeki veritabanı silinip yeniden oluşturulur (geliştirme aşaması için).
/// </summary>
public static class VeritabaniBaslatici
{
    /// <summary>
    /// 1: ilk sürüm, 2: Islemci.DahiliGrafikVar, 3: Musteri.PerakendeMi + örnek satışlar.
    /// Entity'lere alan eklendiğinde bu sayı artırılmalı.
    /// </summary>
    public const int SemaSurumu = 3;

    public static void Baslat()
    {
        using (var ctx = new AppDbContext())
        {
            if (SurumOku(ctx) != SemaSurumu)
            {
                // Açık kalan bağlantılar dosyayı kilitlemesin
                SqliteConnection.ClearAllPools();
                ctx.Database.EnsureDeleted();
            }
        }

        using var yeni = new AppDbContext();
        if (yeni.Database.EnsureCreated())
            SurumYaz(yeni);

        if (!yeni.Markalar.Any())
            VeriTohumlayici.Yukle(yeni);
    }

    /// <summary>SQLite'ın dosya başlığındaki user_version alanını okur (yeni dosyada 0'dır).</summary>
    private static int SurumOku(AppDbContext ctx)
    {
        var baglanti = ctx.Database.GetDbConnection();
        baglanti.Open();
        try
        {
            using var komut = baglanti.CreateCommand();
            komut.CommandText = "PRAGMA user_version;";
            return Convert.ToInt32(komut.ExecuteScalar());
        }
        finally
        {
            baglanti.Close();
        }
    }

    private static void SurumYaz(AppDbContext ctx) =>
        ctx.Database.ExecuteSqlRaw($"PRAGMA user_version = {SemaSurumu};");
}
