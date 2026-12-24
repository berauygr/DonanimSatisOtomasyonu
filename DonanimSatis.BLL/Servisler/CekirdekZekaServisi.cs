using System.Globalization;
using System.Text;
using System.Text.Json;
using DonanimSatis.BLL.Exceptions;
using DonanimSatis.BLL.Modeller;
using DonanimSatis.DAL.YapayZeka;
using DonanimSatis.Entities.Concrete;

namespace DonanimSatis.BLL.Servisler;

/// <summary>Bütçeye göre önerilen sistem ve kod tarafındaki doğrulama sonucu.</summary>
public record SistemOnerisi(List<Urun> Parcalar, string Gerekce, UyumlulukSonucu Sonuc, int DenemeSayisi)
{
    public decimal Toplam => Parcalar.Sum(p => p.Fiyat);
}

/// <summary>
/// Çekirdek Zekâ: mağazanın yapay zeka asistanı.
/// Modelden gelen cevaplar körü körüne kullanılmaz: önerilen ürünlerin stokta olduğu ve
/// birbiriyle uyumlu olduğu UyumlulukServisi ile kod tarafında kontrol edilir.
/// </summary>
public class CekirdekZekaServisi
{
    private static readonly CultureInfo Tr = new("tr-TR");

    private readonly IYapayZekaIstemcisi _istemci;
    private readonly UrunServisi _urunServisi;
    private readonly UyumlulukServisi _uyumluluk;

    public CekirdekZekaServisi() : this(new GeminiIstemcisi(), new UrunServisi(), new UyumlulukServisi()) { }

    // Bağımlılıklar dışarıdan verilebilir (ör. test için sahte bir yapay zeka istemcisi)
    public CekirdekZekaServisi(IYapayZekaIstemcisi istemci, UrunServisi urunServisi, UyumlulukServisi uyumluluk)
    {
        _istemci = istemci ?? throw new ArgumentNullException(nameof(istemci));
        _urunServisi = urunServisi;
        _uyumluluk = uyumluluk;
    }

    public bool HazirMi => _istemci.HazirMi;

    public string ModelAdi => _istemci.ModelAdi;

    // ------------------------------------------------------------------ Sohbet

    /// <summary>Mağaza asistanıyla sohbet. Geçmiş, modelin önceki konuşmayı hatırlaması için her seferinde gönderilir.</summary>
    public Task<string> SohbetEtAsync(IReadOnlyList<YapayZekaMesaji> gecmis, CancellationToken iptal = default)
    {
        var talimat = TemelTalimat() +
                      "\nKullanıcının sorusuna kısa ve net cevap ver (en fazla 8-10 satır). " +
                      "Her cevaba \"Merhaba\" gibi bir selamlamayla başlama; doğrudan konuya gir. " +
                      "Ürün önerirken mutlaka aşağıdaki stok listesinden seç ve fiyatını yaz. " +
                      "Mağazayla ilgisi olmayan sorularda kibarca donanım konusuna yönlendir.\n\n" +
                      StokListesi();

        return GuvenliCagirAsync(() => _istemci.CevapAlAsync(talimat, gecmis, false, iptal));
    }

    // ------------------------------------------------------------------ Sanal kasa yorumu

    /// <summary>Sanal kasadaki sistemi yorumlar: kime uygun, darboğaz var mı, neyi iyileştirmeli.</summary>
    public Task<string> KasaYorumlaAsync(SanalKasa kasa, CancellationToken iptal = default)
    {
        if (kasa == null || kasa.BosMu)
            throw new ValidationException("Yorumlanacak parça yok. Önce kasaya parça takın.");

        var sonuc = kasa.Kontrol();
        var sb = new StringBuilder();
        sb.AppendLine("Sanal kasadaki sistem:");
        foreach (var parca in kasa.Parcalar)
            sb.AppendLine($"- {parca.KategoriAdi}: {parca} ({Para(parca.Fiyat)}) — {parca.OzellikOzeti()}");
        sb.AppendLine($"Toplam: {Para(kasa.ToplamTutar)}");
        sb.AppendLine($"Kural kontrolü: {(sonuc.UyumluMu ? "uyumlu" : "uyumsuz: " + string.Join("; ", sonuc.Hatalar))}");
        if (sonuc.Uyarilar.Count > 0) sb.AppendLine("Uyarılar: " + string.Join("; ", sonuc.Uyarilar));
        if (sonuc.EksikParcalar.Count > 0) sb.AppendLine("Eksik: " + string.Join(", ", sonuc.EksikParcalar));
        sb.AppendLine($"Güç: {sonuc.ToplamGucWatt} W, ısı yükü: {sonuc.IsiYukuWatt} W ({sonuc.IsiSeviyesi}).");
        sb.AppendLine();
        sb.AppendLine("Bu sistemi 3-4 cümleyle yorumla: hangi kullanım için uygun (ör. 1080p/1440p oyun, ofis, video düzenleme), " +
                      "işlemci ile ekran kartı arasında darboğaz var mı, varsa stok listesinden somut bir iyileştirme öner. " +
                      "Kural kontrolündeki hataları tekrar etme, kullanıcı onları zaten görüyor.");

        var talimat = TemelTalimat() + "\n\n" + StokListesi();
        var mesajlar = new[] { new YapayZekaMesaji(MesajRolu.Kullanici, sb.ToString()) };
        return GuvenliCagirAsync(() => _istemci.CevapAlAsync(talimat, mesajlar, false, iptal));
    }

    // ------------------------------------------------------------------ Bütçeye göre sistem önerisi

    /// <summary>
    /// Bütçe ve kullanım amacına göre stoktaki ürünlerden tam sistem önerir.
    /// Model JSON olarak ürün Id'leri döndürür; Id'ler gerçek ürünlere çevrilip uyumluluk kontrolünden geçirilir.
    /// Kontrol başarısızsa hatalar modele geri gönderilir ve bir kez daha denenir.
    /// </summary>
    public async Task<SistemOnerisi> SistemOnerAsync(decimal butce, string amac, CancellationToken iptal = default)
    {
        if (butce < 10_000)
            throw new ValidationException("Tam bir sistem için bütçe en az 10.000 ₺ olmalıdır.");
        if (string.IsNullOrWhiteSpace(amac))
            throw new ValidationException("Kullanım amacını seçin.");

        var urunler = _urunServisi.StoktakileriGetir();
        var talimat = TemelTalimat() + "\n\n" + StokListesi(urunler) + "\n\n" +
                      "Cevabı SADECE şu JSON biçiminde ver: {\"urunIdleri\": [sayılar], \"gerekce\": \"Türkçe 3-4 cümle\"}";

        var mesajlar = new List<YapayZekaMesaji>
        {
            new(MesajRolu.Kullanici,
                $"Bütçe: {Para(butce)}. Kullanım amacı: {amac}.\n" +
                "Stok listesinden tam bir masaüstü sistem seç: 1 işlemci, 1 anakart, 1 RAM kiti, 1 depolama, 1 güç kaynağı; " +
                "amaç oyun veya görüntü işleme ise 1 ekran kartı da ekle (dahili grafiği olmayan işlemcide ekran kartı zorunlu).\n" +
                "Kurallar: işlemci ve anakart soketi aynı olmalı; RAM tipi (DDR4/DDR5) anakartla aynı olmalı; " +
                "güç kaynağı watt değeri toplam tüketimin en az 1,3 katı ve ekran kartının önerdiği değerden büyük olmalı; " +
                "toplam fiyat bütçeyi aşmamalı. Bütçeyi amaca uygun en iyi şekilde kullan.")
        };

        SistemOnerisi sonOneri = null;
        for (var deneme = 1; deneme <= 2; deneme++)
        {
            var json = await GuvenliCagirAsync(() => _istemci.CevapAlAsync(talimat, mesajlar, true, iptal));
            var (idler, gerekce) = OneriyiCoz(json);

            var parcalar = idler.Select(id => urunler.FirstOrDefault(u => u.Id == id))
                                .Where(u => u != null)
                                .GroupBy(u => u.KategoriAdi).Select(g => g.First()) // her kategoriden bir tane
                                .ToList();
            var kontrol = _uyumluluk.Kontrol(parcalar);
            sonOneri = new SistemOnerisi(parcalar, gerekce, kontrol, deneme);

            var sorunlar = new List<string>(kontrol.Hatalar);
            sorunlar.AddRange(kontrol.EksikParcalar.Select(e => $"{e} eksik"));
            if (sonOneri.Toplam > butce) sorunlar.Add($"toplam {Para(sonOneri.Toplam)}, bütçeyi aşıyor");

            if (sorunlar.Count == 0)
                return sonOneri;

            // Modele hatalarını söyleyip düzeltmesini iste (ikinci deneme)
            mesajlar.Add(new YapayZekaMesaji(MesajRolu.Model, json));
            mesajlar.Add(new YapayZekaMesaji(MesajRolu.Kullanici,
                "Önerin kontrolden geçmedi: " + string.Join("; ", sorunlar) + ". Kuralları sağlayacak şekilde düzeltip aynı JSON biçiminde tekrar ver."));
        }

        return sonOneri; // ikinci denemede de sorun varsa arayüz hataları gösterir
    }

    private static (List<int> Idler, string Gerekce) OneriyiCoz(string json)
    {
        try
        {
            // Model bazen JSON'u ``` işaretleri arasında verebilir; sadece { } arasını al
            var bas = json.IndexOf('{');
            var son = json.LastIndexOf('}');
            if (bas >= 0 && son > bas) json = json[bas..(son + 1)];

            using var belge = JsonDocument.Parse(json);
            var kok = belge.RootElement;
            var idler = kok.GetProperty("urunIdleri").EnumerateArray()
                           .Select(e => e.ValueKind == JsonValueKind.Number ? e.GetInt32() : int.Parse(e.GetString()!))
                           .ToList();
            var gerekce = kok.TryGetProperty("gerekce", out var g) ? g.GetString() : "";
            return (idler, gerekce);
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException or FormatException or InvalidOperationException)
        {
            throw new ValidationException("Çekirdek Zekâ anlaşılmayan bir cevap verdi. Lütfen tekrar deneyin.", ex);
        }
    }

    // ------------------------------------------------------------------ Ortak

    private static string TemelTalimat() =>
        "Sen YONGA bilgisayar donanım mağazasının yapay zeka asistanı \"Çekirdek Zekâ\"sın. " +
        "Mağaza personeline ve müşterilere donanım seçiminde yardım edersin. Her zaman Türkçe, samimi ama profesyonel konuş. " +
        "Fiyatları Türk lirası olarak (ör. 12.499 ₺) yaz. Markdown kullanma (yıldız, kare işareti yok); " +
        "liste gerekiyorsa satır başına • koy. Sadece aşağıdaki stok listesinde olan ürünleri öner, ürün uydurma. " +
        "Gerçek sıcaklık değeri (°C) veya FPS uydurma; bilmediğin konuda tahmin olduğunu belirt.";

    private string StokListesi(List<Urun> urunler = null)
    {
        urunler ??= _urunServisi.StoktakileriGetir();
        var sb = new StringBuilder("STOK LİSTESİ (Id | Kategori | Ürün | Fiyat | Stok | Özellikler):\n");
        foreach (var u in urunler)
            sb.AppendLine($"{u.Id} | {u.KategoriAdi} | {u} | {Para(u.Fiyat)} | {u.Stok} | {u.OzellikOzeti()}");
        return sb.ToString();
    }

    private static string Para(decimal tutar) => tutar.ToString("N0", Tr) + " ₺";

    /// <summary>İstemcinin teknik hatalarını kullanıcıya gösterilecek ValidationException'a çevirir.</summary>
    private static async Task<string> GuvenliCagirAsync(Func<Task<string>> cagri)
    {
        try
        {
            var cevap = await cagri();
            if (string.IsNullOrWhiteSpace(cevap))
                throw new ValidationException("Çekirdek Zekâ boş cevap verdi. Tekrar deneyin.");
            return cevap;
        }
        catch (InvalidOperationException ex)
        {
            throw new ValidationException(ex.Message, ex);
        }
    }
}
