using DevExpress.XtraEditors;

namespace DonanimSatis.UI.Tema;

/// <summary>Özet panelinin üst sırasındaki sayı kutusu (ör. "Bu ay ciro · 351.561 ₺").</summary>
public class KpiKarti : Kart
{
    private readonly LabelControl _deger;
    private readonly LabelControl _aciklama;

    public KpiKarti(string baslik, Color vurgu) : base(baslik)
    {
        // Sol kenardaki renkli şerit kartı diğerlerinden ayırır
        Controls.Add(new Panel { Dock = DockStyle.Left, Width = 4, BackColor = vurgu });

        _deger = new LabelControl { Dock = DockStyle.Top, AutoSizeMode = LabelAutoSizeMode.Vertical };
        _deger.Appearance.Font = Fontlar.BuyukSayi;
        _deger.Appearance.ForeColor = Renkler.Yazi;

        _aciklama = new LabelControl { Dock = DockStyle.Top, AutoSizeMode = LabelAutoSizeMode.Vertical };
        _aciklama.Appearance.Font = Fontlar.Kucuk;
        _aciklama.Appearance.ForeColor = Renkler.YaziSoluk;

        Icerik.Padding = new Padding(14, 0, 14, 8);
        Icerik.Controls.Add(_aciklama);
        Icerik.Controls.Add(_deger);
    }

    public void Ayarla(string deger, string aciklama, Color? aciklamaRengi = null)
    {
        _deger.Text = deger;
        _aciklama.Text = aciklama;
        _aciklama.Appearance.ForeColor = aciklamaRengi ?? Renkler.YaziSoluk;
    }
}
