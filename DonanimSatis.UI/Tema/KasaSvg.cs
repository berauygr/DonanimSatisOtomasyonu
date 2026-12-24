using System.Globalization;
using System.Security;
using System.Text;
using DonanimSatis.BLL.Modeller;
using DonanimSatis.BLL.Servisler;
using DonanimSatis.Entities.Concrete;

namespace DonanimSatis.UI.Tema;

/// <summary>
/// Sanal kasanın SVG çizimini (tasarım E: kasa çerçevesi + gerçek yuva yerleşimli anakart) kasanın
/// o anki durumuna göre metin olarak üretir. Sonuç DevExpress SvgImageBox'ta gösterilir.
/// Her yuvanın üstüne id'si "yuva-..." olan görünmez bir dikdörtgen konur; tıklama bu id'den anlaşılır.
/// </summary>
public static class KasaSvg
{
    public const string YuvaOnEki = "yuva-";

    // Renkler (SVG içinde metin olarak kullanılır)
    private const string Zemin = "#0B1220";
    private const string AnakartZemin = "#0B3D36";
    private const string AnakartKenar = "#14B8A6";
    private const string BosYuva = "#123B44";
    private const string Turkuaz = "#2DD4BF";
    private const string Baski = "#A7F3D0";
    private const string Yesil = "#10B981";
    private const string Turuncu = "#F59E0B";
    private const string Kirmizi = "#F43F5E";
    // DevExpress SVG motoru tam beyazı (#FFFFFF) temanın paletine göre yeniden boyar; bu yüzden #FEFEFE
    private const string Beyaz = "#FEFEFE";
    private const string KoyuYazi = "#111827";
    private const string SolukYazi = "#475569";
    private const string Font = "font-family=\"Segoe UI\"";

    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static string Olustur(SanalKasa kasa, UyumlulukSonucu sonuc, YuvaTuru? seciliYuva)
    {
        var sb = new StringBuilder();
        sb.Append("<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 420 640\" width=\"420\" height=\"640\">");

        var islemci = kasa[YuvaTuru.Islemci] as Islemci;
        var anakart = kasa[YuvaTuru.Anakart] as Anakart;
        var ram = kasa[YuvaTuru.Ram] as Ram;
        var ekranKarti = kasa[YuvaTuru.EkranKarti] as EkranKarti;
        var depolama = kasa[YuvaTuru.Depolama];
        var guc = kasa[YuvaTuru.GucKaynagi] as GucKaynagi;

        // Kasa gövdesi ve başlık
        Dikdortgen(sb, 10, 10, 400, 620, Zemin, rx: 10);
        Yazi(sb, 26, 34, "YONGA ATX KASA", 11, "#94A3B8", kalin: true);
        Yazi(sb, 318, 34, $"{kasa.DoluYuvaSayisi} / 6 yuva dolu", 11, Turkuaz);

        // ---- Anakart ----
        Dikdortgen(sb, 24, 46, 314, 408, anakart != null ? AnakartZemin : "#0F2A2E", kenar: AnakartKenar, kenarKalinlik: anakart != null ? 1 : 2);
        Dikdortgen(sb, 34, 58, 22, 108, "#64748B", rx: 3); // arka G/Ç paneli
        if (anakart != null)
        {
            Dikdortgen(sb, 232, 354, 52, 52, "#1F2937", rx: 5); // yonga seti
            Yazi(sb, 240, 384, Kisalt(anakart.Yonga, 5), 10, "#94A3B8", mono: true);
            Yazi(sb, 38, 440, Kisalt($"{anakart} · {Bicim.Para(anakart.Fiyat)}", 46), 10, "#E2E8F0", mono: true);
        }
        else
        {
            Yazi(sb, 38, 440, "Anakart takılı değil · zemine tıkla", 10, Turkuaz, mono: true);
        }

        // ---- İşlemci (CPU1) ----
        if (islemci != null)
        {
            Dikdortgen(sb, 70, 62, 142, 114, Beyaz, rx: 5);
            Dikdortgen(sb, 118, 74, 46, 36, "#2563EB", rx: 5);
            Dikdortgen(sb, 130, 82, 22, 20, "#DBEAFE", rx: 3);
            Yazi(sb, 78, 134, Kisalt(islemci.Ad, 17), 12, KoyuYazi, kalin: true);
            Yazi(sb, 78, 152, Bicim.Para(islemci.Fiyat), 11, SolukYazi);
            Yazi(sb, 78, 168, $"{islemci.CekirdekSayisi} çekirdek · {islemci.TDP} W", 10, SolukYazi);
            Rozet(sb, 92, 50, 64, $"{islemci.TDP} W ısı", "#F97316", "#3A1400");
        }
        else
        {
            BosYuvaCiz(sb, 70, 62, 142, 114, "İşlemci");
        }
        Yazi(sb, 72, 192, $"CPU1 · {anakart?.Soket ?? islemci?.Soket ?? "soket"}", 10, Baski, mono: true);

        if (islemci != null && anakart != null)
        {
            var uyumlu = string.Equals(islemci.Soket, anakart.Soket, StringComparison.OrdinalIgnoreCase);
            Rozet(sb, 160, 50, 62, $"{anakart.Soket} {(uyumlu ? "✓" : "✕")}", uyumlu ? Yesil : Kirmizi, uyumlu ? "#04281C" : Beyaz);
        }

        // ---- RAM (DIMM) ----
        var takiliModul = ram?.ModulSayisi ?? 0;
        var yuvaSayisi = anakart?.RamSlotSayisi ?? 4;
        for (var i = 0; i < Math.Min(4, yuvaSayisi); i++)
        {
            var dolu = i < takiliModul;
            Dikdortgen(sb, 234 + i * 19, 60, 13, 148, dolu ? Yesil : "#134E4A", kenar: dolu ? null : AnakartKenar, rx: 2);
        }
        Yazi(sb, 234, 222, "DIMM_A1..B2", 10, Baski, mono: true);
        if (ram != null)
        {
            Dikdortgen(sb, 232, 228, 100, 38, Beyaz, rx: 4);
            Yazi(sb, 240, 244, $"{ram.KapasiteGB} GB {ram.BellekTipi}", 11, KoyuYazi, kalin: true);
            Yazi(sb, 240, 259, Bicim.Para(ram.Fiyat), 10, SolukYazi);
            if (anakart != null)
            {
                var uyumlu = ram.BellekTipi == anakart.BellekTipi;
                Rozet(sb, 262, 50, 60, $"{ram.BellekTipi} {(uyumlu ? "✓" : "✕")}", uyumlu ? Yesil : Kirmizi, uyumlu ? "#04281C" : Beyaz);
            }
        }
        else
        {
            BosYuvaCiz(sb, 232, 228, 100, 38, "RAM", kucuk: true);
        }

        // ---- Ekran kartı (PCIE_X16) ----
        if (ekranKarti != null)
        {
            Dikdortgen(sb, 36, 272, 272, 60, Beyaz, rx: 6);
            Dikdortgen(sb, 46, 284, 58, 36, "#7C3AED", rx: 5);
            Daire(sb, 62, 302, 10, "#EDE9FE");
            Daire(sb, 88, 302, 10, "#EDE9FE");
            Yazi(sb, 116, 298, Kisalt(ekranKarti.Ad, 24), 12, KoyuYazi, kalin: true);
            Yazi(sb, 116, 315, $"{Bicim.Para(ekranKarti.Fiyat)} · {ekranKarti.VramGB} GB", 11, SolukYazi);
            Rozet(sb, 236, 303, 66, $"{ekranKarti.TDP} W ısı", "#F97316", "#3A1400");
        }
        else
        {
            BosYuvaCiz(sb, 36, 272, 272, 60, "Ekran kartı");
        }
        Yazi(sb, 38, 346, "PCIE_X16", 10, Baski, mono: true);

        // ---- Depolama (M2_1) ----
        if (depolama != null)
        {
            Dikdortgen(sb, 36, 354, 176, 44, Beyaz, rx: 5);
            Dikdortgen(sb, 46, 368, 34, 14, "#EA580C", rx: 3);
            Yazi(sb, 90, 372, Kisalt(depolama.Ad, 15), 11, KoyuYazi, kalin: true);
            Yazi(sb, 90, 388, Bicim.Para(depolama.Fiyat), 10, SolukYazi);
        }
        else
        {
            BosYuvaCiz(sb, 36, 354, 176, 44, "Depolama", kucuk: true);
        }
        Yazi(sb, 38, 414, "M2_1", 10, Baski, mono: true);

        // ---- Güç bağlantısı ve fanlar ----
        Dikdortgen(sb, 316, 282, 14, 70, "#F8FAFC", kenar: Turuncu, kenarKalinlik: 2, rx: 3);
        Yazi(sb, 288, 368, "ATX_PWR", 10, "#FDE68A", mono: true);
        if (guc != null && anakart != null)
            Dikdortgen(sb, 321, 352, 4, 124, Turuncu); // kablo

        var onerilenFan = sonuc.IsiSeviyesi switch
        {
            IsiSeviyesi.Yuksek => 3,
            IsiSeviyesi.Orta => 2,
            IsiSeviyesi.Dusuk => 1,
            _ => 0
        };
        for (var i = 0; i < 3; i++)
        {
            var aktif = i < onerilenFan;
            sb.Append(Inv, $"<circle cx=\"376\" cy=\"{88 + i * 70}\" r=\"22\" fill=\"none\" stroke=\"{(aktif ? "#38BDF8" : "#334155")}\" stroke-width=\"3\"/>");
            if (aktif)
                sb.Append(Inv, $"<path d=\"M372 {82 + i * 70}l-8 6 8 6z\" fill=\"#38BDF8\"/>");
        }
        if (onerilenFan > 0)
        {
            Yazi(sb, 358, 300, $"{onerilenFan} fan", 9.5, "#94A3B8", mono: true);
            Yazi(sb, 352, 312, "önerilir", 9.5, "#94A3B8", mono: true);
        }

        // ---- Güç kaynağı bölmesi ----
        Dikdortgen(sb, 24, 476, 372, 140, "#111827", kenar: "#1F2937", rx: 6);
        if (guc != null)
        {
            var kenar = guc.Watt < sonuc.GerekenPsuWatt ? Kirmizi : sonuc.Uyarilar.Any(u => u.Contains("güç kaynağı öneriyor")) ? Turuncu : Yesil;
            Dikdortgen(sb, 38, 500, 232, 90, Beyaz, kenar: kenar, kenarKalinlik: 2, rx: 5);
            Dikdortgen(sb, 50, 526, 36, 34, "#D97706", rx: 5);
            Daire(sb, 68, 543, 10, "#FEF3C7");
            Yazi(sb, 98, 534, Kisalt(guc.ToString(), 22), 12, KoyuYazi, kalin: true);
            Yazi(sb, 98, 551, $"{guc.Watt} W · {guc.Sertifika}", 11, SolukYazi);
            Yazi(sb, 98, 567, Bicim.Para(guc.Fiyat), 11, SolukYazi);

            var durum = kenar == Kirmizi ? "yetersiz" : kenar == Turuncu ? "sınırda" : "yeterli";
            var yazi = kenar == Turuncu ? "#3A2500" : kenar == Yesil ? "#04281C" : Beyaz;
            Rozet(sb, 230, 466, 100, $"{guc.Watt} W · {durum}", kenar, yazi);
        }
        else
        {
            BosYuvaCiz(sb, 38, 500, 232, 90, "Güç kaynağı");
        }
        Yazi(sb, 296, 540, "Güç kaynağı", 11, "#64748B");
        Yazi(sb, 296, 556, "bölmesi", 11, "#64748B");

        // ---- Seçili yuvanın vurgusu ----
        if (seciliYuva.HasValue)
        {
            var (x, y, w, h) = YuvaAlani(seciliYuva.Value);
            sb.Append(Inv, $"<rect x=\"{x - 3}\" y=\"{y - 3}\" width=\"{w + 6}\" height=\"{h + 6}\" rx=\"8\" fill=\"none\" stroke=\"{Turkuaz}\" stroke-width=\"3\"/>");
        }

        // ---- Tıklama alanları (en üstte, görünmez). Anakart en önce: diğerleri onun üstünde kalır ----
        foreach (var yuva in new[] { YuvaTuru.Anakart, YuvaTuru.Islemci, YuvaTuru.Ram, YuvaTuru.EkranKarti, YuvaTuru.Depolama, YuvaTuru.GucKaynagi })
        {
            var (x, y, w, h) = YuvaAlani(yuva);
            sb.Append(Inv, $"<rect id=\"{YuvaOnEki}{yuva}\" x=\"{x}\" y=\"{y}\" width=\"{w}\" height=\"{h}\" fill=\"#FEFEFE\" fill-opacity=\"0.01\"/>");
        }

        sb.Append("</svg>");
        return sb.ToString();
    }

    /// <summary>Her yuvanın çizim üzerindeki tıklanabilir alanı.</summary>
    private static (int X, int Y, int W, int H) YuvaAlani(YuvaTuru yuva) => yuva switch
    {
        YuvaTuru.Anakart => (24, 46, 314, 408),
        YuvaTuru.Islemci => (66, 46, 150, 152),
        YuvaTuru.Ram => (228, 46, 106, 224),
        YuvaTuru.EkranKarti => (32, 274, 280, 76),
        YuvaTuru.Depolama => (32, 352, 184, 66),
        YuvaTuru.GucKaynagi => (24, 466, 372, 150),
        _ => (0, 0, 0, 0)
    };

    // ------------------------------------------------------------------ Çizim yardımcıları

    private static void BosYuvaCiz(StringBuilder sb, int x, int y, int w, int h, string ad, bool kucuk = false)
    {
        Dikdortgen(sb, x, y, w, h, BosYuva, kenar: Turkuaz, kenarKalinlik: 2, rx: 6);
        var cx = x + (kucuk ? 16 : 22);
        var cy = y + h / 2;
        Daire(sb, cx, cy, kucuk ? 9 : 12, Turkuaz);
        sb.Append(Inv, $"<path d=\"M{cx} {cy - 6}v12M{cx - 6} {cy}h12\" stroke=\"{Zemin}\" stroke-width=\"2.5\"/>");
        Yazi(sb, cx + (kucuk ? 14 : 20), cy + 4, kucuk ? ad : ad + " tak", kucuk ? 10.5 : 12, Beyaz, kalin: true);
    }

    private static void Rozet(StringBuilder sb, int x, int y, int w, string metin, string zemin, string yazi)
    {
        Dikdortgen(sb, x, y, w, 18, zemin, rx: 3);
        Yazi(sb, x + 6, y + 13, metin, 10.5, yazi, kalin: true);
    }

    private static void Dikdortgen(StringBuilder sb, int x, int y, int w, int h, string dolgu, string kenar = null, double kenarKalinlik = 1, int rx = 0)
    {
        sb.Append(Inv, $"<rect x=\"{x}\" y=\"{y}\" width=\"{w}\" height=\"{h}\" rx=\"{rx}\" fill=\"{dolgu}\"");
        if (kenar != null)
            sb.Append(Inv, $" stroke=\"{kenar}\" stroke-width=\"{kenarKalinlik}\"");
        sb.Append("/>");
    }

    private static void Daire(StringBuilder sb, int cx, int cy, int r, string dolgu) =>
        sb.Append(Inv, $"<circle cx=\"{cx}\" cy=\"{cy}\" r=\"{r}\" fill=\"{dolgu}\"/>");

    private static void Yazi(StringBuilder sb, int x, int y, string metin, double boyut, string renk, bool kalin = false, bool mono = false)
    {
        var aile = mono ? "font-family=\"Consolas\"" : Font;
        var agirlik = kalin ? " font-weight=\"bold\"" : "";
        sb.Append(Inv, $"<text x=\"{x}\" y=\"{y}\" font-size=\"{boyut}\" {aile}{agirlik} fill=\"{renk}\">{SecurityElement.Escape(metin)}</text>");
    }

    private static string Kisalt(string metin, int enFazla) =>
        string.IsNullOrEmpty(metin) || metin.Length <= enFazla ? metin ?? "" : metin[..(enFazla - 1)] + "…";
}
