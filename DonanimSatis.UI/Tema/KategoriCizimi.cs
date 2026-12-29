using System.Drawing.Drawing2D;

namespace DonanimSatis.UI.Tema;

/// <summary>
/// Her kategori için tasarımdaki renkli parça çizimini (işlemci, ekran kartı, RAM...) GDI+ ile üretir.
/// Ürün kartlarında ve sanal kasada kullanılır. Aynı boyut tekrar istenirse önbellekten verilir.
/// </summary>
public static class KategoriCizimi
{
    private static readonly Dictionary<(string, int, int), Image> Onbellek = new();

    public static Image Getir(string kategori, int genislik = 64, int yukseklik = 44)
    {
        genislik = Olcek.Px(genislik);
        yukseklik = Olcek.Px(yukseklik);
        var anahtar = (kategori, genislik, yukseklik);
        if (Onbellek.TryGetValue(anahtar, out var resim))
            return resim;

        var bmp = new Bitmap(genislik, yukseklik);
        using (var g = Graphics.FromImage(bmp))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);
            // Çizimler 64x44'lük bir alana göre tasarlandı; istenen boyuta ölçeklenir
            g.ScaleTransform(genislik / 64f, yukseklik / 44f);
            Ciz(g, kategori);
        }

        Onbellek[anahtar] = bmp;
        return bmp;
    }

    private static void Ciz(Graphics g, string kategori)
    {
        var renk = Renkler.KategoriRengi(kategori);
        var acik = Color.FromArgb(235, 240, 255);

        switch (kategori)
        {
            case "İşlemci":
                using (var b = new SolidBrush(renk)) g.FillPath(b, Yuvarlak(14, 4, 36, 36, 6));
                using (var b = new SolidBrush(acik)) g.FillPath(b, Yuvarlak(22, 12, 20, 20, 3));
                using (var k = new Pen(renk, 2.5f))
                    for (var i = 0; i < 3; i++)
                    {
                        var p = 18 + i * 10;
                        g.DrawLine(k, p + 2, 0, p + 2, 4); g.DrawLine(k, p + 2, 40, p + 2, 44);
                        g.DrawLine(k, 10, p - 4, 14, p - 4); g.DrawLine(k, 50, p - 4, 54, p - 4);
                    }
                break;

            case "Ekran Kartı":
                using (var b = new SolidBrush(renk)) g.FillPath(b, Yuvarlak(2, 8, 60, 28, 5));
                using (var b = new SolidBrush(acik))
                {
                    g.FillEllipse(b, 10, 12, 20, 20);
                    g.FillEllipse(b, 34, 12, 20, 20);
                }
                using (var b = new SolidBrush(renk))
                {
                    g.FillEllipse(b, 17, 19, 6, 6);
                    g.FillEllipse(b, 41, 19, 6, 6);
                }
                break;

            case "RAM":
                using (var b = new SolidBrush(renk)) g.FillPath(b, Yuvarlak(4, 12, 56, 20, 3));
                using (var b = new SolidBrush(acik))
                    for (var i = 0; i < 4; i++)
                        g.FillRectangle(b, 9 + i * 13, 16, 9, 9);
                using (var k = new Pen(renk, 2f))
                    for (var i = 0; i < 9; i++)
                        g.DrawLine(k, 8 + i * 6, 32, 8 + i * 6, 36);
                break;

            case "Depolama":
                using (var b = new SolidBrush(renk)) g.FillPath(b, Yuvarlak(4, 14, 56, 16, 3));
                using (var b = new SolidBrush(acik))
                {
                    g.FillRectangle(b, 12, 18, 14, 8);
                    g.FillRectangle(b, 30, 18, 10, 8);
                }
                using (var b = new SolidBrush(Color.FromArgb(255, 210, 120))) g.FillRectangle(b, 52, 17, 4, 10);
                break;

            case "Güç Kaynağı":
                using (var b = new SolidBrush(renk)) g.FillPath(b, Yuvarlak(10, 4, 44, 36, 5));
                using (var b = new SolidBrush(acik)) g.FillEllipse(b, 18, 8, 28, 28);
                using (var k = new Pen(renk, 2f))
                    for (var i = 0; i < 4; i++)
                        g.DrawLine(k, 32, 22, 32 + (float)(11 * Math.Cos(i * Math.PI / 2 + 0.5)), 22 + (float)(11 * Math.Sin(i * Math.PI / 2 + 0.5)));
                break;

            case "Anakart":
                using (var b = new SolidBrush(renk)) g.FillPath(b, Yuvarlak(8, 2, 48, 40, 4));
                using (var b = new SolidBrush(acik))
                {
                    g.FillRectangle(b, 14, 8, 14, 14);
                    g.FillRectangle(b, 34, 8, 3, 20);
                    g.FillRectangle(b, 40, 8, 3, 20);
                    g.FillRectangle(b, 14, 30, 30, 4);
                }
                break;

            default:
                using (var b = new SolidBrush(renk)) g.FillPath(b, Yuvarlak(12, 4, 40, 36, 6));
                break;
        }
    }

    private static GraphicsPath Yuvarlak(float x, float y, float w, float h, float r)
    {
        var yol = new GraphicsPath();
        var d = r * 2;
        yol.AddArc(x, y, d, d, 180, 90);
        yol.AddArc(x + w - d, y, d, d, 270, 90);
        yol.AddArc(x + w - d, y + h - d, d, d, 0, 90);
        yol.AddArc(x, y + h - d, d, d, 90, 90);
        yol.CloseFigure();
        return yol;
    }
}
