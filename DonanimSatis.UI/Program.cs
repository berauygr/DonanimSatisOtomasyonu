using System.Globalization;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using DonanimSatis.BLL;
using DonanimSatis.UI.Tema;

namespace DonanimSatis.UI;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        // SystemAware: ekran ölçeği %125, %150 olsa da yazılar net çizilir. Konum ve boyutları Tema/Olcek.cs ölçekler.
        // (Bu satır, herhangi bir pencere açılmadan önce çalışmalı.)
        Application.SetHighDpiMode(HighDpiMode.SystemAware);
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        // Para ve tarih biçimleri her bilgisayarda Türkçe görünsün (1.234 ₺, 24.12.2026)
        var turkce = new CultureInfo("tr-TR");
        CultureInfo.DefaultThreadCurrentCulture = turkce;
        CultureInfo.DefaultThreadCurrentUICulture = turkce;
        Thread.CurrentThread.CurrentCulture = turkce;
        Thread.CurrentThread.CurrentUICulture = turkce;

        // DevExpress görünümü: Windows 11 tarzı WXI teması ve Segoe UI yazı tipi
        WindowsFormsSettings.DefaultFont = Fontlar.Normal;
        WindowsFormsSettings.EnableFormSkins();
        UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);

        try
        {
            // Veritabanı yoksa (veya tablo yapısı değiştiyse) oluşturur ve örnek verilerle doldurur
            UygulamaBaslatici.Baslat();
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show("Veritabanı başlatılamadı:\n\n" + (ex.InnerException?.Message ?? ex.Message),
                "Başlatma Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        // Kullanıcı "Çıkış" derse giriş ekranına geri dönülür
        while (true)
        {
            using (var giris = new GirisForm())
            {
                if (giris.ShowDialog() != DialogResult.OK)
                    return;
            }

            var anaForm = new AnaForm();
            Application.Run(anaForm);

            if (!anaForm.OturumKapatildi)
                return;
        }
    }
}
