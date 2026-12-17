using DonanimSatis.BLL;

namespace DonanimSatis.UI;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        try
        {
            // Veritabanı yoksa oluşturur ve örnek verilerle doldurur
            UygulamaBaslatici.Baslat();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Veritabanı başlatılamadı:\n\n" + (ex.InnerException?.Message ?? ex.Message),
                "Başlatma Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        Application.Run(new AnaForm());
    }
}
