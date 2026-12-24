using DonanimSatis.BLL.Exceptions;
using DevExpress.XtraEditors;

namespace DonanimSatis.UI.Tema;

/// <summary>Kullanıcıya gösterilen mesaj kutuları tek yerden yönetilir.</summary>
public static class Mesaj
{
    public static void Bilgi(string metin, string baslik = "Bilgi") =>
        XtraMessageBox.Show(metin, baslik, MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static bool Onay(string metin, string baslik = "Onay") =>
        XtraMessageBox.Show(metin, baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    /// <summary>
    /// İş kuralı hatası (ValidationException) veya entity'nin kendi doğrulaması (ArgumentException) ise
    /// mesajı olduğu gibi gösterir;
    /// beklenmeyen bir hataysa teknik ayrıntıyı da ekler.
    /// </summary>
    public static void Hata(Exception ex, string baslik = "Hata")
    {
        if (ex is ValidationException or ArgumentException)
        {
            XtraMessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var ayrinti = ex.InnerException?.Message ?? ex.Message;
        XtraMessageBox.Show("Beklenmeyen bir hata oluştu:\n\n" + ayrinti, baslik, MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
