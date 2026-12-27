using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using DonanimSatis.DAL.Ayarlar;

namespace DonanimSatis.DAL.YapayZeka;

/// <summary>
/// Google Gemini REST API istemcisi (generateContent uç noktası).
/// API anahtarı appsettings.json'dan okunur ve istek başlığında (x-goog-api-key) gönderilir;
/// adreste görünmez, koda ve GitHub'a da yazılmaz.
/// </summary>
public class GeminiIstemcisi : IYapayZekaIstemcisi
{
    private const string TemelAdres = "https://generativelanguage.googleapis.com/v1beta/models/";

    // HttpClient her istekte yeniden oluşturulmamalı; tek nesne paylaşılır
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(120) };

    // Model bu sürede cevap vermezse beklemeyi bırakıp sıradaki modele geçilir
    private static readonly TimeSpan AnaModelSuresi = TimeSpan.FromSeconds(35);
    private static readonly TimeSpan YedekModelSuresi = TimeSpan.FromSeconds(60);

    private readonly string _anahtar;
    private readonly string _yedekModel;

    public GeminiIstemcisi() : this(UygulamaAyarlari.GeminiApiAnahtari, UygulamaAyarlari.GeminiModel, UygulamaAyarlari.GeminiYedekModel) { }

    public GeminiIstemcisi(string anahtar, string model, string yedekModel = null)
    {
        _anahtar = anahtar;
        ModelAdi = model;
        _yedekModel = yedekModel;
    }

    public string ModelAdi { get; }

    public bool HazirMi => !string.IsNullOrWhiteSpace(_anahtar) && !_anahtar.StartsWith("BURAYA");

    public async Task<string> CevapAlAsync(string sistemTalimati, IEnumerable<YapayZekaMesaji> mesajlar, bool jsonIste = false, CancellationToken iptal = default)
    {
        if (!HazirMi)
            throw new InvalidOperationException("Gemini API anahtarı bulunamadı. DonanimSatis.UI/appsettings.json dosyasına anahtarınızı ekleyin.");

        var liste = mesajlar.ToList();

        // Google'ın sunucuları yoğunken (503) önce aynı modeli birkaç saniye arayla tekrar dener,
        // olmazsa appsettings'teki yedek modele geçer. Model hiç cevap vermiyorsa tekrar denemeden yedeğe geçer.
        var modeller = new List<string> { ModelAdi };
        if (!string.IsNullOrWhiteSpace(_yedekModel) && !_yedekModel.Equals(ModelAdi, StringComparison.OrdinalIgnoreCase))
            modeller.Add(_yedekModel);

        var zamanAsimi = false;
        foreach (var model in modeller)
        {
            var sonModelMi = model == modeller[^1];
            var sure = sonModelMi ? YedekModelSuresi : AnaModelSuresi;

            for (var deneme = 1; deneme <= 3; deneme++)
            {
                try
                {
                    return await ModeleGonderAsync(model, sistemTalimati, liste, jsonIste, sure, iptal);
                }
                catch (ZamanAsimiException)
                {
                    zamanAsimi = true;
                    break; // aynı modeli beklemek yerine sıradaki modele geç
                }
                catch (GeciciHataException) when (deneme < 3)
                {
                    await Task.Delay(TimeSpan.FromSeconds(2 * deneme), iptal); // 2 sn, sonra 4 sn bekle
                }
                catch (GeciciHataException)
                {
                    // Bu model yoğun; döngü bir sonraki (yedek) modelle devam eder
                }
            }
        }

        if (zamanAsimi)
            throw new InvalidOperationException("Gemini zamanında cevap vermedi. Biraz sonra tekrar deneyin.");
        throw new InvalidOperationException("Gemini şu anda çok yoğun (Google sunucuları kaynaklı geçici bir durum). Bir dakika sonra tekrar deneyin.");
    }

    private async Task<string> ModeleGonderAsync(string model, string sistemTalimati, List<YapayZekaMesaji> mesajlar, bool jsonIste, TimeSpan sure, CancellationToken iptal)
    {
        try
        {
            // Önce "az düşün" ayarıyla iste: cevap çok daha hızlı gelir
            return await GonderAsync(model, IstekGovdesiOlustur(model, sistemTalimati, mesajlar, jsonIste, azDusun: true), sure, iptal);
        }
        catch (DusunmeAyariDesteklenmiyorException)
        {
            // Bu model düşünme ayarını tanımıyorsa ayarsız tekrar dene
            return await GonderAsync(model, IstekGovdesiOlustur(model, sistemTalimati, mesajlar, jsonIste, azDusun: false), sure, iptal);
        }
    }

    /// <summary>Model düşünme ayarını (thinkingConfig) kabul etmediğinde fırlatılır; ayarsız tekrar denenir.</summary>
    private sealed class DusunmeAyariDesteklenmiyorException : Exception { }

    /// <summary>Sunucu tarafı geçici hata (503 yoğunluk, 500/502/504); biraz sonra tekrar denenir.</summary>
    private sealed class GeciciHataException : Exception { }

    /// <summary>Model verilen sürede cevap vermediğinde fırlatılır; yedek modele geçilir.</summary>
    private sealed class ZamanAsimiException : Exception { }

    private async Task<string> GonderAsync(string model, JsonObject govde, TimeSpan sure, CancellationToken iptal)
    {
        using var sureli = CancellationTokenSource.CreateLinkedTokenSource(iptal);
        sureli.CancelAfter(sure);

        using var istek = new HttpRequestMessage(HttpMethod.Post, $"{TemelAdres}{model}:generateContent");
        istek.Headers.Add("x-goog-api-key", _anahtar);
        istek.Content = new StringContent(govde.ToJsonString(), Encoding.UTF8, "application/json");

        HttpResponseMessage cevap;
        try
        {
            cevap = await Http.SendAsync(istek, sureli.Token);
        }
        catch (HttpRequestException ex)
        {
            throw new InvalidOperationException("Gemini'ye bağlanılamadı. İnternet bağlantınızı kontrol edin.", ex);
        }
        catch (OperationCanceledException) when (!iptal.IsCancellationRequested)
        {
            throw new ZamanAsimiException();
        }

        using (cevap)
        {
            var metin = await cevap.Content.ReadAsStringAsync(iptal);
            if (cevap.StatusCode == HttpStatusCode.BadRequest && metin.Contains("thinking", StringComparison.OrdinalIgnoreCase))
                throw new DusunmeAyariDesteklenmiyorException();
            if (cevap.StatusCode is HttpStatusCode.ServiceUnavailable or HttpStatusCode.InternalServerError
                                    or HttpStatusCode.BadGateway or HttpStatusCode.GatewayTimeout)
                throw new GeciciHataException();
            if (!cevap.IsSuccessStatusCode)
                throw new InvalidOperationException(HataMesaji(model, cevap.StatusCode, metin));

            return CevapMetniniAyikla(metin);
        }
    }

    private static JsonObject IstekGovdesiOlustur(string model, string sistemTalimati, IEnumerable<YapayZekaMesaji> mesajlar, bool jsonIste, bool azDusun)
    {
        var icerikler = new JsonArray();
        foreach (var mesaj in mesajlar)
        {
            icerikler.Add(new JsonObject
            {
                ["role"] = mesaj.Rol == MesajRolu.Kullanici ? "user" : "model",
                ["parts"] = new JsonArray { new JsonObject { ["text"] = mesaj.Metin } }
            });
        }

        var ayarlar = new JsonObject { ["temperature"] = jsonIste ? 0.3 : 0.7 };
        if (jsonIste)
            ayarlar["responseMimeType"] = "application/json";

        // Yeni Gemini modelleri cevaptan önce "düşünür"; bu, cevabı çok geciktirebiliyor (zaman aşımı).
        // Mağaza asistanı için derin düşünmeye gerek yok, en düşük seviyeyi istiyoruz.
        if (azDusun)
        {
            if (model.StartsWith("gemini-3", StringComparison.OrdinalIgnoreCase))
                ayarlar["thinkingConfig"] = new JsonObject { ["thinkingLevel"] = "low" };
            else if (model.StartsWith("gemini-2.5-flash", StringComparison.OrdinalIgnoreCase))
                ayarlar["thinkingConfig"] = new JsonObject { ["thinkingBudget"] = 0 };
        }

        var govde = new JsonObject
        {
            ["contents"] = icerikler,
            ["generationConfig"] = ayarlar
        };

        if (!string.IsNullOrWhiteSpace(sistemTalimati))
            govde["systemInstruction"] = new JsonObject { ["parts"] = new JsonArray { new JsonObject { ["text"] = sistemTalimati } } };

        return govde;
    }

    /// <summary>candidates[0].content.parts[*].text alanlarını birleştirir (modelin "düşünce" parçaları hariç).</summary>
    private static string CevapMetniniAyikla(string json)
    {
        using var belge = JsonDocument.Parse(json);
        var kok = belge.RootElement;

        if (!kok.TryGetProperty("candidates", out var adaylar) || adaylar.GetArrayLength() == 0)
            throw new InvalidOperationException("Gemini bu isteğe cevap üretmedi (içerik filtresine takılmış olabilir).");

        var aday = adaylar[0];
        if (!aday.TryGetProperty("content", out var icerik) || !icerik.TryGetProperty("parts", out var parcalar))
            throw new InvalidOperationException("Gemini boş cevap döndürdü. Tekrar deneyin.");

        var sb = new StringBuilder();
        foreach (var parca in parcalar.EnumerateArray())
        {
            if (parca.TryGetProperty("thought", out var dusunce) && dusunce.ValueKind == JsonValueKind.True)
                continue;
            if (parca.TryGetProperty("text", out var metin))
                sb.Append(metin.GetString());
        }

        return sb.ToString().Trim();
    }

    private static string HataMesaji(string model, HttpStatusCode kod, string govde)
    {
        string ayrinti = null;
        try
        {
            using var belge = JsonDocument.Parse(govde);
            ayrinti = belge.RootElement.GetProperty("error").GetProperty("message").GetString();
        }
        catch (Exception)
        {
            // Hata gövdesi JSON değilse sadece durum koduyla mesaj verilir
        }

        return kod switch
        {
            HttpStatusCode.BadRequest or HttpStatusCode.Forbidden when ayrinti?.Contains("API key", StringComparison.OrdinalIgnoreCase) == true
                => "Gemini API anahtarı geçersiz. appsettings.json'daki anahtarı kontrol edin.",
            HttpStatusCode.NotFound
                => $"\"{model}\" modeli bulunamadı. appsettings.json'da Gemini:Model değerini güncel bir modelle değiştirin (ör. gemini-3.5-flash-lite).",
            HttpStatusCode.TooManyRequests
                => "Gemini kullanım sınırına ulaşıldı. Bir dakika bekleyip tekrar deneyin.",
            _ => $"Gemini hatası ({(int)kod}): {ayrinti ?? "bilinmeyen hata"}"
        };
    }
}
