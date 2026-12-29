using System.ComponentModel;
using DevExpress.XtraEditors;
using static DonanimSatis.UI.Tema.Olcek;

namespace DonanimSatis.UI.Tema;

/// <summary>
/// Beyaz zeminli, ince kenarlıklı içerik kutusu. Üstte başlık şeridi, altında içerik alanı vardır.
/// Özet panelindeki tüm kutular bu sınıftan üretilir.
/// </summary>
public class Kart : Panel
{
    private readonly LabelControl _baslik;
    private readonly LabelControl _altBaslik;

    /// <summary>Başlık şeridinin sağına buton gibi kontroller eklemek için.</summary>
    public FlowLayoutPanel BaslikSagi { get; }

    /// <summary>Kartın içeriği buraya eklenir.</summary>
    public Panel Icerik { get; }

    public Kart(string baslik, string altBaslik = null)
    {
        BackColor = Renkler.Kart;
        Padding = new Padding(1); // kenar çizgisi için
        Margin = new Padding(Px(6));
        Dock = DockStyle.Fill;
        DoubleBuffered = true;

        var serit = new Panel { Dock = DockStyle.Top, Height = Px(40), Padding = new Padding(Px(14), 0, Px(8), 0), BackColor = Renkler.Kart };

        _baslik = new LabelControl
        {
            Text = baslik,
            AutoSizeMode = LabelAutoSizeMode.Horizontal,
            Location = new Point(Px(14), Px(11))
        };
        _baslik.Appearance.Font = Fontlar.KartBaslik;
        _baslik.Appearance.ForeColor = Renkler.Yazi;

        _altBaslik = new LabelControl
        {
            Text = altBaslik ?? "",
            AutoSizeMode = LabelAutoSizeMode.Horizontal,
            Visible = !string.IsNullOrEmpty(altBaslik)
        };
        _altBaslik.Appearance.Font = Fontlar.Kucuk;
        _altBaslik.Appearance.ForeColor = Renkler.YaziSoluk;

        BaslikSagi = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            AutoSize = true,
            WrapContents = false,
            Padding = new Padding(0, Px(6), 0, 0),
            BackColor = Renkler.Kart
        };

        serit.Controls.Add(_baslik);
        serit.Controls.Add(_altBaslik);
        serit.Controls.Add(BaslikSagi);
        serit.Layout += (_, _) => _altBaslik.Location = new Point(_baslik.Right + Px(8), Px(14));

        Icerik = new Panel { Dock = DockStyle.Fill, Padding = new Padding(Px(14), Px(4), Px(14), Px(12)), BackColor = Renkler.Kart };

        Controls.Add(Icerik);
        Controls.Add(serit);
    }

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string AltBaslik
    {
        get => _altBaslik.Text;
        set
        {
            _altBaslik.Text = value ?? "";
            _altBaslik.Visible = !string.IsNullOrEmpty(value);
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using var kalem = new Pen(Renkler.Kenar);
        e.Graphics.DrawRectangle(kalem, 0, 0, Width - 1, Height - 1);
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        Invalidate();
    }
}
