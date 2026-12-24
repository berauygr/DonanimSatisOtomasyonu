namespace DonanimSatis.UI.Tema;

/// <summary>YONGA kurumsal renkleri. Tüm ekranlar renkleri buradan alır.</summary>
public static class Renkler
{
    public static readonly Color Lacivert = ColorTranslator.FromHtml("#111A2E");
    public static readonly Color LacivertAcik = ColorTranslator.FromHtml("#1F3A52");
    public static readonly Color LacivertCizgi = ColorTranslator.FromHtml("#22304D");
    public static readonly Color Turkuaz = ColorTranslator.FromHtml("#2DD4BF");
    public static readonly Color TurkuazKoyu = ColorTranslator.FromHtml("#0F766E");
    public static readonly Color TurkuazAcik = ColorTranslator.FromHtml("#F0FDFA");

    public static readonly Color MenuYazi = ColorTranslator.FromHtml("#D1D8E6");
    public static readonly Color MenuGrup = ColorTranslator.FromHtml("#8E9AB5");

    public static readonly Color ArkaPlan = ColorTranslator.FromHtml("#F3F4F6");
    public static readonly Color Kart = Color.White;
    public static readonly Color Kenar = ColorTranslator.FromHtml("#E5E7EB");
    public static readonly Color Yazi = ColorTranslator.FromHtml("#1F2937");
    public static readonly Color YaziSoluk = ColorTranslator.FromHtml("#6B7280");

    public static readonly Color Mavi = ColorTranslator.FromHtml("#0F6CBD");
    public static readonly Color Yesil = ColorTranslator.FromHtml("#10B981");
    public static readonly Color YesilKoyu = ColorTranslator.FromHtml("#047857");
    public static readonly Color Turuncu = ColorTranslator.FromHtml("#F59E0B");
    public static readonly Color TuruncuKoyu = ColorTranslator.FromHtml("#B45309");
    public static readonly Color Kirmizi = ColorTranslator.FromHtml("#E11D48");
    public static readonly Color Mor = ColorTranslator.FromHtml("#7C3AED");

    /// <summary>Her ürün kategorisinin grafiklerde ve kartlarda kullanılan rengi.</summary>
    public static Color KategoriRengi(string kategori) => kategori switch
    {
        "İşlemci" => ColorTranslator.FromHtml("#2563EB"),
        "Anakart" => ColorTranslator.FromHtml("#0D9488"),
        "RAM" => ColorTranslator.FromHtml("#10B981"),
        "Ekran Kartı" => ColorTranslator.FromHtml("#7C3AED"),
        "Depolama" => ColorTranslator.FromHtml("#EA580C"),
        "Güç Kaynağı" => ColorTranslator.FromHtml("#D97706"),
        _ => YaziSoluk
    };
}
