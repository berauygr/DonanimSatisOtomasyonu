using System.IO;
using System.Text;
using DevExpress.Utils.Svg;

namespace DonanimSatis.UI.Tema;

/// <summary>
/// Menü ve kartlarda kullanılan SVG ikonlar. Ayrı dosya yerine metin olarak tutulur,
/// DevExpress'in SvgImage sınıfına çevrilip kontrollere verilir.
/// </summary>
public static class SvgIkonlar
{
    /// <summary>Koyu menü üzerindeki açık gri.</summary>
    public const string MenuRengi = "#D1D8E6";

    /// <summary>Açık zemin üzerinde kullanılacak koyu renk.</summary>
    public const string KoyuRenk = "#475569";

    private static SvgImage Olustur(string govde, string viewBox = "0 0 24 24") =>
        MetindenOlustur($"<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"{viewBox}\">{govde}</svg>");

    /// <summary>Tam bir SVG metnini DevExpress SvgImage nesnesine çevirir (sanal kasa çizimi de bunu kullanır).</summary>
    public static SvgImage MetindenOlustur(string svg)
    {
        using var akis = new MemoryStream(Encoding.UTF8.GetBytes(svg));
        return SvgImage.FromStream(akis);
    }

    private static string Cizgi(string d, string renk) =>
        $"<path d=\"{d}\" fill=\"none\" stroke=\"{renk}\" stroke-width=\"1.8\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>";

    // ---- Menü ikonları (renk verilmezse koyu menüye uygun açık gri) ----
    public static SvgImage Panel(string renk = MenuRengi) => Olustur(Cizgi("M4 4h7v7H4zM13 4h7v4h-7zM13 10h7v10h-7zM4 13h7v7H4z", renk));
    public static SvgImage Cip(string renk = MenuRengi) => Olustur(Cizgi("M6 6h12v12H6zM9 2v4M15 2v4M9 18v4M15 18v4M2 9h4M2 15h4M18 9h4M18 15h4", renk));
    public static SvgImage Karsilastir(string renk = MenuRengi) => Olustur(Cizgi("M3 6h7v12H3zM14 6h7v12h-7z", renk));
    public static SvgImage Kasa(string renk = MenuRengi) => Olustur(Cizgi("M6 2h12v20H6zM9 6h6M9 10h6M12 17h.01", renk));
    public static SvgImage Musteri(string renk = MenuRengi) => Olustur(Cizgi("M9 11.5a3.5 3.5 0 1 0 0-7 3.5 3.5 0 0 0 0 7zM3 20c0-3.5 2.7-6 6-6s6 2.5 6 6M16 4.5a3.5 3.5 0 0 1 0 7M18 14c2 .8 3 3 3 6", renk));
    public static SvgImage Fis(string renk = MenuRengi) => Olustur(Cizgi("M6 3h12v18l-3-2-3 2-3-2-3 2zM9 8h6M9 12h6", renk));
    public static SvgImage Yorum(string renk = MenuRengi) => Olustur(Cizgi("M4 5h16v11H9l-5 4z", renk));
    public static SvgImage Kullanicilar(string renk = MenuRengi) => Olustur(Cizgi("M12 12a4 4 0 1 0 0-8 4 4 0 0 0 0 8zM4 21c0-4 3.6-7 8-7s8 3 8 7", renk));
    public static SvgImage Cikis(string renk = MenuRengi) => Olustur(Cizgi("M15 4h4v16h-4M10 8l-4 4 4 4M6 12h10", renk));

    /// <summary>Çekirdek Zekâ amblemi: altıgen içinde dört köşeli yıldız.</summary>
    public static SvgImage CekirdekZeka(string cerceve = "#2DD4BF", string ic = "none") => Olustur(
        $"<path d=\"M60 8L104 34V86L60 112L16 86V34Z\" fill=\"{ic}\" stroke=\"{cerceve}\" stroke-width=\"9\"/>" +
        $"<path d=\"M60 36l5.5 15.5L81 57l-15.5 5.5L60 78l-5.5-15.5L39 57l15.5-5.5z\" fill=\"{cerceve}\"/>",
        "0 0 120 120");

    /// <summary>YONGA logosu: turkuaz zemin üzerinde çip.</summary>
    public static SvgImage Logo => Olustur(
        "<rect x=\"0\" y=\"0\" width=\"24\" height=\"24\" rx=\"5\" fill=\"#2DD4BF\"/>" +
        Cizgi("M8 8h8v8H8zM10.5 4.5v3.5M13.5 4.5v3.5M10.5 16v3.5M13.5 16v3.5M4.5 10.5H8M4.5 13.5H8M16 10.5h3.5M16 13.5h3.5", "#0B1220"));
}
