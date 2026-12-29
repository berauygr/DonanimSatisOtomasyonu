# YONGA · Yapay Zekâ Destekli Bilgisayar Donanım Satış Otomasyonu

Bilgisayar donanım parçası (işlemci, anakart, RAM, ekran kartı, depolama, güç kaynağı) satan bir mağaza için
geliştirilmiş masaüstü satış otomasyonu. Ürün, müşteri, satış ve yorum yönetiminin yanında iki özgün özelliği var:

- **Sanal Kasa:** Parçalar, gerçek yuva yerleşimine sahip bir anakart çizimine tıklanarak "takılır". Uygulama soket,
  bellek tipi, RAM yuvası ve güç kaynağı uyumunu anında kontrol eder; güç tüketimini ve ısı yükünü hesaplar.
- **Çekirdek Zekâ:** Google Gemini destekli mağaza asistanı. Bütçeye göre sistem önerir, kasadaki sistemi yorumlar,
  müşteriye özel öneri hazırlar ve müşteri yorumlarının duygu analizini yapar. Yapay zekanın önerdiği her sistem,
  satışa geçmeden önce kod tarafındaki uyumluluk kurallarından geçirilir.

> Nesne Tabanlı Programlama dersi (2. sınıf) bireysel dönem projesidir.

![Özet paneli](docs/ekranlar/ozet-paneli.png)

## İçindekiler

- [Özellikler](#özellikler)
- [Ekran görüntüleri](#ekran-görüntüleri)
- [Kullanılan teknolojiler](#kullanılan-teknolojiler)
- [Kurulum ve çalıştırma](#kurulum-ve-çalıştırma)
- [Mimari](#mimari)
- [Veritabanı](#veritabanı)
- [Nesne tabanlı programlama kavramları](#nesne-tabanlı-programlama-kavramları)
- [Yapay zeka](#yapay-zeka)
- [Güvenlik](#güvenlik)

## Özellikler

| Ekran | Neler yapılabilir |
|---|---|
| **Giriş** | Personel girişi (SHA256 ile saklanan şifreler), rol bazlı yetki: yönetici / satış personeli |
| **Özet Paneli** | Aylık ciro ve hedef, kritik stok listesi, satış trendi ve kategori grafikleri, son yorumlar |
| **Ürünler** | Kart görünümünde galeri, arama, kategori filtresi; ürün ekleme / düzenleme / silme (silme sadece yönetici) |
| **Sanal Kasa** | Tıklanabilir kasa çizimi, uyumlu parça listesi, güç ve ısı yükü göstergesi, kayıtlı veya perakende müşteriye satış |
| **Karşılaştır** | Aynı kategoriden 3 ürünü yan yana karşılaştırma, her satırda en iyi değerin vurgulanması |
| **Müşteriler** | Müşteri ekleme / düzenleme / silme, alışveriş geçmişi, Çekirdek Zekâ ile müşteriye özel öneri |
| **Satış Geçmişi** | Arama, sürükle-bırak gruplama, toplamlar; satış faturasını önizleme ve PDF olarak kaydetme |
| **Çekirdek Zekâ** | Sohbet asistanı ve bütçeye göre sistem önerisi (önerilen sistem tek tıkla sanal kasaya aktarılır) |
| **Yorum Analizi** | Yorum ekleme / silme, yapay zeka ile duygu analizi (olumlu / nötr / olumsuz), artılar, eksiler ve özet |
| **Kullanıcılar** | Personel hesabı açma, şifre sıfırlama, hesabı pasif yapma (sadece yönetici) |

## Ekran görüntüleri

| | |
|---|---|
| ![Giriş](docs/ekranlar/giris.png) | ![Sanal kasa](docs/ekranlar/sanal-kasa.png) |
| Giriş ekranı | Sanal kasa: uyumluluk, güç ve ısı yükü |
| ![Ürünler](docs/ekranlar/urunler.png) | ![Çekirdek Zekâ](docs/ekranlar/cekirdek-zeka.png) |
| Ürün galerisi | Çekirdek Zekâ: sohbet ve bütçeye göre sistem önerisi |
| ![Müşteriler](docs/ekranlar/musteriler.png) | ![Yorum analizi](docs/ekranlar/yorum-analizi.png) |
| Müşteriye özel öneri | Yorumların duygu analizi |
| ![Satış geçmişi](docs/ekranlar/satis-gecmisi.png) | ![Fatura](docs/ekranlar/fatura.png) |
| Satış geçmişi | PDF fatura (XtraReports) |

## Kullanılan teknolojiler

| Alan | Teknoloji |
|---|---|
| Dil ve platform | C# 14, .NET 10, Windows Forms |
| Geliştirme ortamı | Visual Studio 2026 |
| Arayüz | DevExpress WinForms 26.1 (30 günlük deneme sürümü): FluentDesignForm, AccordionControl, GridControl (GridView ve TileView), ChartControl, SvgImageBox, LookUpEdit, SearchControl, RatingControl, XtraReports |
| Veritabanı | SQLite, Entity Framework Core 10 (code-first, `EnsureCreated` + örnek veri) |
| Yapay zeka | Google Gemini API (`generateContent`, HttpClient ile) |
| Sürüm kontrolü | Git ve GitHub |

## Kurulum ve çalıştırma

### Gereksinimler

- Windows 10/11
- Visual Studio 2026 (".NET masaüstü geliştirme" iş yükü) ve .NET 10 SDK
- DevExpress WinForms 26.1: [devexpress.com/try](https://www.devexpress.com/try) adresinden "Unified Component Installer"
  ile ücretsiz 30 günlük deneme. Kurulumda **WinForms Controls** ve **Reporting for WinForms** seçili olmalı.
- Yapay zeka özellikleri için ücretsiz bir Google Gemini API anahtarı: [aistudio.google.com/apikey](https://aistudio.google.com/apikey)

### Adımlar

1. Repoyu klonlayın:
   ```bash
   git clone https://github.com/berauygr/DonanimSatisOtomasyonu.git
   ```
2. `DonanimSatis.UI` klasöründeki `appsettings.example.json` dosyasının bir kopyasını aynı klasörde
   `appsettings.json` adıyla oluşturun ve Gemini anahtarınızı yazın:
   ```json
   {
     "VeritabaniDosyasi": "DonanimSatis.db",
     "Gemini": {
       "ApiAnahtari": "KENDI_ANAHTARINIZ",
       "Model": "gemini-3.5-flash",
       "YedekModel": "gemini-3.5-flash-lite"
     }
   }
   ```
   `appsettings.json` `.gitignore` ile repodan hariç tutulur; anahtar GitHub'a yüklenmez.
3. `DonanimSatis.sln` dosyasını Visual Studio ile açın. `DonanimSatis.UI` başlangıç projesi olmalı.
4. Derleyip çalıştırın (**F5**). İlk açılışta SQLite veritabanı otomatik oluşturulur ve örnek verilerle doldurulur:
   14 marka, 30 ürün, 5 müşteri, 18 satış ve 8 yorum.
5. Demo hesaplarla giriş yapın:

   | Kullanıcı adı | Şifre | Rol |
   |---|---|---|
   | `admin` | `admin123` | Yönetici (tüm ekranlar) |
   | `satis` | `satis123` | Satış personeli (ürün silemez, Kullanıcılar ekranını göremez) |

Anahtar tanımlı değilse uygulama yine çalışır; yalnızca yapay zeka özellikleri "API anahtarı bulunamadı" uyarısı verir.

## Mimari

Çözüm dört katmandan oluşur. Her katman yalnızca altındaki katmanları tanır:

```
DonanimSatis.UI        DevExpress arayüzü: formlar, sayfalar, tema, fatura raporu
      │
DonanimSatis.BLL       İş kuralları: servisler, doğrulama, uyumluluk, sanal kasa, Çekirdek Zekâ
      │
DonanimSatis.DAL       Veri erişimi: DbContext, generic repository, örnek veri, Gemini istemcisi
      │
DonanimSatis.Entities  Varlık sınıfları: Urun ve alt türleri, Musteri, Satis, Yorum...
```

```
DonanimSatis/
├── DonanimSatis.Entities/   Abstract (IEntity, BaseEntity), Concrete (Urunler/…), Enums
├── DonanimSatis.DAL/        Abstract (IRepository<T>…), Concrete (Repository<T>…), Context, YapayZeka, Ayarlar
├── DonanimSatis.BLL/        Servisler (BaseServis<T>, UrunServisi, UyumlulukServisi, CekirdekZekaServisi…), Modeller
├── DonanimSatis.UI/         AnaForm, GirisForm, Sayfalar/, Raporlar/, Tema/
└── docs/                    Geliştirme notları ve ekran görüntüleri
```

## Veritabanı

SQLite üzerinde 7 tablo bulunur. Ürünler tek tabloda tutulur (Table-per-Hierarchy kalıtımı): `UrunTipi` sütunu
satırın işlemci mi ekran kartı mı olduğunu belirtir.

| Tablo | Açıklama | İlişkiler |
|---|---|---|
| `Markalar` | Üretici markalar | 1 marka → N ürün |
| `Urunler` | Tüm ürün türleri (TPH) | N ürün → 1 marka |
| `Musteriler` | Kayıtlı müşteriler + tek bir "perakende" kaydı | 1 müşteri → N satış, N yorum |
| `Kullanicilar` | Personel hesapları (şifre SHA256) | 1 kullanıcı → N satış |
| `Satislar` | Satış başlığı (tarih, müşteri, personel, toplam) | 1 satış → N satış detayı |
| `SatisDetaylari` | Satılan ürün, adet, birim fiyat | N detay → 1 ürün |
| `Yorumlar` | Müşterinin ürüne verdiği puan ve yorum | N yorum → 1 ürün, 1 müşteri |

Satış kaydı tek bir transaction içinde yapılır: stok kontrol edilir, stok düşülür, satış ve detayları yazılır.
Herhangi bir adım başarısız olursa hiçbiri kaydedilmez.

## Nesne tabanlı programlama kavramları

| Kavram | Projede nerede |
|---|---|
| Soyut sınıf ve kalıtım | `Urun` soyut sınıfından `Islemci`, `Anakart`, `Ram`, `EkranKarti`, `Depolama`, `GucKaynagi` türer. `BaseEntity`, `BaseServis<T>`, `SayfaBase` |
| Çok biçimlilik | Her ürün `KategoriAdi`, `OzellikOzeti()` ve `GucTuketimiWatt` üyelerini kendine göre uygular; güç hesabı tür bilmeden yapılır. Ana pencere tüm sayfaları `SayfaBase` üzerinden yönetir |
| Kapsülleme ve doğrulama | Entity property'leri private alanlar üzerinden doğrular (ör. fiyat > 0, puan 1–5). Kurallar servislerde de korunur |
| Arayüzler | `IEntity`, `IRepository<T>`, `IUrunRepository`, `ISatisRepository`, `IYapayZekaIstemcisi` (Gemini yerine başka bir model takılabilir) |
| Generic yapılar | `Repository<T>`, `BaseServis<T>`, `UrunServisi.TipeGoreGetir<T>()`; `List`, `Dictionary`, `HashSet` koleksiyonları |
| Şablon metot (Template Method) | `BaseServis<T>.Ekle/Guncelle` ortak akışı yürütür, alt sınıf `Dogrula()` ile kendi kuralını ekler |
| İstisna yönetimi | Özel `ValidationException`; veritabanı ve yapay zeka hataları anlaşılır Türkçe mesajlara çevrilir |
| Desen eşleştirme ve yansıma | Uyumluluk kontrolünde `switch` desenleri; ürün formundaki türe özel alanlar `[Display]` etiketlerinden reflection ile üretilir |

## Yapay zeka

Çekirdek Zekâ, Google Gemini API'sine `HttpClient` ile bağlanır (`DonanimSatis.DAL/YapayZeka/GeminiIstemcisi.cs`).
İş katmanı yalnızca `IYapayZekaIstemcisi` arayüzünü bilir.

- **Sohbet:** Asistan her istekte mağazanın güncel stok listesini görür ve yalnızca stoktaki ürünleri önerir.
- **Bütçeye göre sistem önerisi:** Model, ürün Id'lerinden oluşan bir JSON döndürür. Id'ler gerçek ürünlere çevrilir
  ve `UyumlulukServisi`'nden geçirilir. Uyumsuzluk, eksik parça veya bütçe aşımı varsa hatalar modele geri
  gönderilip bir kez daha düzeltmesi istenir.
- **Sanal kasa yorumu, müşteriye özel öneri, ürün karşılaştırma ve yorum duygu analizi.**
- **Dayanıklılık:** Sunucu yoğunluğunda (HTTP 503) otomatik tekrar deneme ve yedek modele geçiş; düşük "düşünme"
  seviyesiyle hızlı cevap.

## Güvenlik

- API anahtarı ve yerel ayarlar `appsettings.json` dosyasındadır; bu dosya `.gitignore` ile hariç tutulur.
  Repoda yalnızca anahtarsız `appsettings.example.json` şablonu bulunur.
- Kullanıcı şifreleri düz metin olarak değil, SHA256 özetiyle saklanır.
- Rol yetkileri hem arayüzde (buton ve menülerin gizlenmesi) hem de iş katmanında kontrol edilir.

## Notlar

- DevExpress deneme sürümüyle derlenmiştir; deneme süresi dolduğunda arayüzde "trial" uyarısı görünür.
- Faturalar örnek amaçlıdır ve resmi belge yerine geçmez.
- Proje raporu: [docs/YONGA-Proje-Raporu.pdf](docs/YONGA-Proje-Raporu.pdf)
- Kodun büyük bölümü yapay zekâ asistanı Claude (Anthropic) ile birlikte hazırlanmıştır. Proje konusunu ve özellikleri
  ben belirledim; uygulamayı Visual Studio'da derleyip ekranları elle test ettim, bulduğum hataları düzelttirdim.
  Karşılaşılan sorunlar ve çözümleri [docs/gelistirme-notlari.md](docs/gelistirme-notlari.md) dosyasındadır.
