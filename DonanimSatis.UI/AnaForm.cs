namespace DonanimSatis.UI;

/// <summary>
/// Geçici ana form. DevExpress kurulunca RibbonForm'a dönüştürülecek.
/// </summary>
public class AnaForm : Form
{
    public AnaForm()
    {
        Text = "Donanım Satış Otomasyonu";
        Width = 1000;
        Height = 650;
        StartPosition = FormStartPosition.CenterScreen;

        var bilgi = new Label
        {
            Text = "Proje iskeleti çalışıyor. Arayüz DevExpress ile eklenecek.",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 14)
        };
        Controls.Add(bilgi);
    }
}
