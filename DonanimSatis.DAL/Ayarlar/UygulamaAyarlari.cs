using System.Text.Json;

namespace DonanimSatis.DAL.Ayarlar;

/// <summary>
/// appsettings.json dosyasındaki ayarları okur.
/// Bu dosya .gitignore'dadır; API anahtarı gibi gizli bilgiler GitHub'a gitmez.
/// Dosya yoksa varsayılan değerler kullanılır.
/// </summary>
public static class UygulamaAyarlari
{
    private const string DosyaAdi = "appsettings.json";

    // Dosya bir kez okunur ve bellekte tutulur
    private static readonly JsonElement? Kok = DosyayiOku();

    private static JsonElement? DosyayiOku()
    {
        var yol = Path.Combine(AppContext.BaseDirectory, DosyaAdi);
        if (!File.Exists(yol))
            return null;

        try
        {
            using var belge = JsonDocument.Parse(File.ReadAllText(yol));
            return belge.RootElement.Clone();
        }
        catch (JsonException)
        {
            // Bozuk dosya varsa uygulama çökmesin, varsayılanlarla devam etsin
            return null;
        }
    }

    /// <summary>"Bolum:Anahtar" şeklindeki bir ayarı okur. Bulamazsa varsayılanı döndürür.</summary>
    public static string Oku(string yol, string varsayilan = null)
    {
        if (Kok is not JsonElement eleman)
            return varsayilan;

        foreach (var parca in yol.Split(':'))
        {
            if (eleman.ValueKind != JsonValueKind.Object || !eleman.TryGetProperty(parca, out var alt))
                return varsayilan;
            eleman = alt;
        }

        var deger = eleman.ValueKind == JsonValueKind.String ? eleman.GetString() : eleman.ToString();
        return string.IsNullOrWhiteSpace(deger) ? varsayilan : deger;
    }

    public static string VeritabaniYolu =>
        Path.Combine(AppContext.BaseDirectory, Oku("VeritabaniDosyasi", "DonanimSatis.db"));

    public static string BaglantiDizesi => $"Data Source={VeritabaniYolu}";

    public static string GeminiApiAnahtari => Oku("Gemini:ApiAnahtari");

    public static string GeminiModel => Oku("Gemini:Model", "gemini-3.5-flash");

    /// <summary>Ana model yoğunsa (503) veya zamanında cevap vermezse kullanılacak yedek model.</summary>
    public static string GeminiYedekModel => Oku("Gemini:YedekModel", "gemini-3.5-flash-lite");
}
