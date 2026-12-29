using System.ComponentModel;
using System.Drawing.Drawing2D;
using static DonanimSatis.UI.Tema.Olcek;

namespace DonanimSatis.UI.Tema;

/// <summary>
/// Düşük / Orta / Yüksek bölgeli yatay gösterge (ısı yükü için). İbre değerin yerini gösterir.
/// Basit olduğu için GDI+ ile kendimiz çiziyoruz.
/// </summary>
public class SeviyeCubugu : Control
{
    private int _deger;

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int AltSinir { get; set; } = 200;
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int UstSinir { get; set; } = 400;
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int Maksimum { get; set; } = 600;

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int Deger
    {
        get => _deger;
        set { _deger = Math.Max(0, value); Invalidate(); }
    }

    public SeviyeCubugu()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        Height = Px(42);
        BackColor = Color.White;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(BackColor);

        var cubukY = Px(6);
        var cubukH = Px(12);
        var genislik = Width - 2;

        float X(int deger) => 1 + genislik * Math.Min(deger, Maksimum) / (float)Maksimum;

        // Üç renkli bölge
        using (var b = new SolidBrush(ColorTranslator.FromHtml("#34D399"))) g.FillRectangle(b, X(0), cubukY, X(AltSinir) - X(0), cubukH);
        using (var b = new SolidBrush(ColorTranslator.FromHtml("#FBBF24"))) g.FillRectangle(b, X(AltSinir), cubukY, X(UstSinir) - X(AltSinir), cubukH);
        using (var b = new SolidBrush(ColorTranslator.FromHtml("#F87171"))) g.FillRectangle(b, X(UstSinir), cubukY, X(Maksimum) - X(UstSinir), cubukH);

        // İbre
        if (_deger > 0)
        {
            var x = X(_deger);
            using var ibre = new SolidBrush(Renkler.Yazi);
            g.FillRectangle(ibre, x - Px(3) / 2f, cubukY - Px(5), Px(3), cubukH + Px(10));
        }

        // Etiketler
        using var yazi = new SolidBrush(Renkler.YaziSoluk);
        var f = Fontlar.Kucuk;
        g.DrawString("Düşük", f, yazi, 0, cubukY + cubukH + Px(6));
        Ortala(g, $"{AltSinir} W", f, yazi, X(AltSinir), cubukY + cubukH + Px(6));
        Ortala(g, $"{UstSinir} W", f, yazi, X(UstSinir), cubukY + cubukH + Px(6));
        var yuksek = g.MeasureString("Yüksek", f);
        g.DrawString("Yüksek", f, yazi, Width - yuksek.Width, cubukY + cubukH + Px(6));
    }

    private static void Ortala(Graphics g, string metin, Font f, Brush b, float x, float y)
    {
        var olcu = g.MeasureString(metin, f);
        g.DrawString(metin, f, b, x - olcu.Width / 2, y);
    }
}
