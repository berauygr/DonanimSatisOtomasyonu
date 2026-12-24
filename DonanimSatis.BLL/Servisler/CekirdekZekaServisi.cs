using System.Globalization;
using System.Text;
using System.Text.Json;
using DonanimSatis.BLL.Exceptions;
using DonanimSatis.BLL.Modeller;
using DonanimSatis.DAL.YapayZeka;
using DonanimSatis.Entities.Concrete;

namespace DonanimSatis.BLL.Servisler;

/// <summary>Bütçeye göre önerilen sistem ve kod tarafındaki doğrulama sonucu.</summary>
public enum Duygu { Olumlu, Notr, Olumsuz }

/// <summary>Tek bir yorumun yapay zeka analizi.</summary>
public record YorumEtiketi(int YorumId, Duygu Duygu, string Konu);

/// <summary>Tüm yorumların analizi: her yorumun duygusu/konusu ve genel özet.</summary>
public record YorumAnalizi(List<YorumEtiketi> Etiketler, List<string> Artilar, List<string> Eksiler, string Ozet);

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

    // ------------------------------------------------------------------ Müşteriye özel öneri

    /// <summary>
    /// Müşterinin geçmiş alışverişlerine ve yorumlarına bakarak stoktan kişiye özel öneri üretir.
    /// Satış personeli müşteriyi aradığında veya mağazaya geldiğinde kullanır.
    /// </summary>
    public Task<string> MusteriyeOzelOneriAsync(Musteri musteri, IEnumerable<Satis> satislar, IEnumerable<Yorum> yorumlar, CancellationToken iptal = default)
    {
        if (musteri == null)
            throw new ValidationException("Önce bir müşteri seçin.");

        var sb = new StringBuilder();
        sb.AppendLine($"Müşteri: {musteri.AdSoyad}");

        var satisListesi = satislar?.ToList() ?? new List<Satis>();
        if (satisListesi.Count == 0)
        {
            sb.AppendLine("Bu müşterinin henüz alışverişi yok.");
        }
        else
        {
            sb.AppendLine("Geçmiş alışverişleri:");
            foreach (var satis in satisListesi.OrderBy(s => s.OlusturmaTarihi))
                foreach (var d in satis.Detaylar)
                    sb.AppendLine($"- {satis.OlusturmaTarihi:dd.MM.yyyy}: {d.Urun?.KategoriAdi} · {d.Urun} ({Para(d.BirimFiyat)}) — {d.Urun?.OzellikOzeti()}");
        }

        var yorumListesi = yorumlar?.ToList() ?? new List<Yorum>();
        if (yorumListesi.Count > 0)
        {
            sb.AppendLine("Yaptığı yorumlar:");
            foreach (var y in yorumListesi)
                sb.AppendLine($"- {y.Urun}: {y.Puan}/5 — \"{y.Metin}\"");
        }

        sb.AppendLine();
        sb.AppendLine("Bu müşteriye stok listesinden 2-3 kişiye özel öneri yap (sistemini tamamlayacak veya yükseltecek parçalar). " +
                      "Her öneri için tek cümlelik gerekçe yaz ve sahip olduğu parçalarla uyumlu olmasına dikkat et " +
                      "(soket, RAM tipi, güç kaynağı yeterliliği). Satış personeline hitap et, en fazla 8 satır.");

        var talimat = TemelTalimat() + "\n\n" + StokListesi();
        var mesajlar = new[] { new YapayZekaMesaji(MesajRolu.Kullanici, sb.ToString()) };
        return GuvenliCagirAsync(() => _istemci.CevapAlAsync(talimat, mesajlar, false, iptal));
    }

    // ------------------------------------------------------------------ Yorum analizi

    /// <summary>
    /// Müşteri yorumlarının duygu analizi: her yorum için Olumlu/Nötr/Olumsuz ve tek kelimelik konu,
    /// ayrıca genel artılar, eksiler ve kısa özet. Model JSON döndürür; bilinmeyen Id'ler atılır.
    /// </summary>
    public async Task<YorumAnalizi> YorumlariAnalizEtAsync(IReadOnlyList<Yorum> yorumlar, CancellationToken iptal = default)
    {
        if (yorumlar == null || yorumlar.Count == 0)
            throw new ValidationException("Analiz edilecek yorum yok.");

        var sb = new StringBuilder("Aşağıdaki müşteri yorumlarını analiz et (Id | Ürün | Puan | Metin):\n");
        foreach (var y in yorumlar)
            sb.AppendLine($"{y.Id} | {y.Urun} | {y.Puan}/5 | {y.Metin}");
        sb.AppendLine();
        sb.AppendLine("Her yorum için duygu (Olumlu, Notr veya Olumsuz) ve yorumun ana konusunu tek kelimeyle " +
                      "(ör. Performans, Fiyat, Ses, Sıcaklık, Kurulum, Kalite) belirle. Puanı değil metnin içeriğini esas al. " +
                      "Sonra tüm yorumlardan en fazla 3 artı, en fazla 3 eksi ve mağaza için 2 cümlelik bir özet çıkar.");
        sb.AppendLine("Cevabı SADECE şu JSON biçiminde ver: {\"yorumlar\":[{\"id\":1,\"duygu\":\"Olumlu\",\"konu\":\"Performans\"}]," +
                      "\"artilar\":[\"...\"],\"eksiler\":[\"...\"],\"ozet\":\"...\"}");

        var mesajlar = new[] { new YapayZekaMesaji(MesajRolu.Kullanici, sb.ToString()) };
        var json = await GuvenliCagirAsync(() => _istemci.CevapAlAsync(TemelTalimat(), mesajlar, true, iptal));

        try
        {
            var bas = json.IndexOf('{');
            var son = json.LastIndexOf('}');
            if (bas >= 0 && son > bas) json = json[bas..(son + 1)];

            using var belge = JsonDocument.Parse(json);
            var kok = belge.RootElement;
            var gecerliIdler = yorumlar.Select(y => y.Id).ToHashSet();

            var etiketler = new List<YorumEtiketi>();
            foreach (var e in kok.GetProperty("yorumlar").EnumerateArray())
            {
                var id = e.GetProperty("id").GetInt32();
                if (!gecerliIdler.Contains(id)) continue; // modelin uydurduğu Id'leri at

                var duyguMetni = e.TryGetProperty("duygu", out var d) ? d.GetString() ?? "" : "";
                var duygu = duyguMetni.StartsWith("Olumlu", StringComparison.OrdinalIgnoreCase) ? Duygu.Olumlu
                          : duyguMetni.StartsWith("Olumsuz", StringComparison.OrdinalIgnoreCase) ? Duygu.Olumsuz
                          : Duygu.Notr;
                var konu = e.TryGetProperty("konu", out var k) ? k.GetString() : "";
                etiketler.Add(new YorumEtiketi(id, duygu, konu));
            }

            List<string> Liste(string ad) => kok.TryGetProperty(ad, out var dizi) && dizi.ValueKind == JsonValueKind.Array
                ? dizi.EnumerateArray().Select(x => x.GetString()).Where(x => !string.IsNullOrWhiteSpace(x)).ToList()
                : new List<string>();

            var ozet = kok.TryGetProperty("ozet", out var o) ? o.GetString() : "";
            return new YorumAnalizi(etiketler, Liste("artilar"), Liste("eksiler"), ozet);
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException or FormatException)
        {
            throw new ValidationException("Çekirdek Zekâ anlaşılmayan bir cevap verdi. Lütfen tekrar deneyin.", ex);
        }
    }

    // ------------------------------------------------------------------ Ürün karşılaştırma

    /// <summary>Aynı kategoriden 2-3 ürünü karşılaştırıp hangisinin kime uygun olduğunu söyler.</summary>
    public Task<string> KarsilastirAsync(IReadOnlyList<Urun> urunler, CancellationToken iptal = default)
    {
        if (urunler == null || urunler.Count < 2)
            throw new ValidationException("Karşılaştırmak için en az iki ürün seçin.");

        var sb = new StringBuilder("Şu ürünleri karşılaştır:\n");
        foreach (var u in urunler)
            sb.AppendLine($"- {u} ({u.KategoriAdi}, {Para(u.Fiyat)}, stok {u.Stok}): {u.OzellikOzeti()}");
        sb.AppendLine();
        sb.AppendLine("Her ürün için tek cümleyle kime/hangi kullanıma uygun olduğunu yaz (• ile başlayarak), " +
                      "sonra fiyat/performans açısından hangisini önerdiğini bir cümleyle söyle. En fazla 6 satır.");

        var mesajlar = new[] { new YapayZekaMesaji(MesajRolu.Kullanici, sb.ToString()) };
        return GuvenliCagirAsync(() => _istemci.CevapAlAsync(TemelTalimat(), mesajlar, false, iptal));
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
        "Cevaplarına \"Merhaba\" gibi bir selamlamayla başlama; doğrudan konuya gir. " +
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
