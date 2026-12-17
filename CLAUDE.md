# Proje Bağlamı: Yapay Zeka Destekli Donanım Satış Otomasyonu

Bu dosya, projeyi geliştiren yapay zeka asistanı (Claude Code) için bağlam notudur.
Öğrenci ile Türkçe konuş. Kod içi isimler ASCII Türkçe (Urun, Musteri), arayüz metinleri ve yorumlar Türkçe karakterli olabilir.

## Ders ve föy gereksinimleri (Nesne Tabanlı Programlama, 2. sınıf, bireysel proje)

- Visual Studio 2026 + C#, **Windows Forms** masaüstü uygulaması
- **DevExpress** bileşenleri zorunlu (GridControl, form kontrolleri, rapor/dışa aktarma). Standart WinForms tek başına yetmez.
  Öğrenci 30 günlük deneme sürümü kullanıyor.
- Veritabanı: Access hariç. **Seçim: SQLite + Entity Framework Core 10**
- **GitHub** zorunlu: süreç içinde düzenli, anlamlı commit'ler (tek seferde yükleme yok), açıklayıcı README.
  API anahtarı, şifre, bağlantı dizesi ASLA repoya girmez (.gitignore'da `appsettings.json` var, repoya `appsettings.example.json` konur).
- **Yapay zeka entegrasyonu** zorunlu. **Seçim: Google Gemini API (HttpClient ile)**, `IAiService` arayüzü arkasında
  (ileride Ollama gibi başka bir sağlayıcı eklenebilsin diye).
- OOP beklentileri: sınıflar, kapsülleme (doğrulamalı property), kalıtım + çok biçimlilik, interface/soyut sınıf,
  generic koleksiyonlar, try/catch ile hata yönetimi, katmanlı mimari (UI – BLL – DAL).
- Asgari kapsam: CRUD, birden çok ilişkili tablo, DevExpress ile düzenli arayüz, girdi doğrulama ve anlamlı hata mesajları,
  (opsiyonel) raporlama/dışa aktarma.
- Teslim: GitHub reposu + yazılı rapor (kapak, özet, teknolojiler, ER şeması, sınıf yapısı/UML, ekran görüntüleri,
  zorluklar, sonuç) + canlı demo. Raporda yapay zeka araçlarından yardım alındığı belirtilecek.
- Rubrik: işlevsellik 25, OOP/kod kalitesi 20, veritabanı 15, DevExpress arayüz 10, GitHub 10, rapor 10, sunum 10, yapay zeka +10.

## Hedef tarih

Pazartesi, 21 Aralık 2026. Plan:
- Çar (16 Ara): iskelet + Entities ✅
- Per (17 Ara): DbContext (SQLite), örnek veri (seed), generic Repository, BLL servisleri, UyumlulukServisi ✅ (yazıldı; AnaForm geçici test ekranı). Akşam DevExpress kurulumu.
- Cum: DevExpress arayüz: giriş formu, RibbonForm ana form, Ürünler / Müşteriler / Satış-Sepet / Satış Geçmişi ekranları.
- Cmt: Yapay zeka özellikleri, Excel/PDF dışa aktarma, hata düzeltme.
- Paz: README, rapor, sunum, demo provası.

## Mimari

| Proje | Hedef | Görev |
|---|---|---|
| DonanimSatis.Entities | net10.0 | Varlıklar. `IEntity`, `BaseEntity` (abstract: Id, OlusturmaTarihi), enum'lar |
| DonanimSatis.DAL | net10.0 | `AppDbContext`, `IRepository<T>`, `Repository<T>` (T : BaseEntity) |
| DonanimSatis.BLL | net10.0 | Servisler, doğrulama, `ValidationException`, `UyumlulukServisi`, `IAiService` + `GeminiAiService` |
| DonanimSatis.UI | net10.0-windows | DevExpress WinForms arayüzü (başlangıç projesi) |

## Veritabanı (7 tablo)

- **Urunler** (TPH kalıtım, Discriminator sütunu): soyut `Urun` → `Islemci`, `EkranKarti`, `Anakart`, `Ram`, `Depolama`, `GucKaynagi`.
  Ayrı Kategoriler tablosu bilinçli olarak YOK: kategori, alt sınıfın `KategoriAdi` override'ından gelir (veri tekrarını önler).
- **Markalar**, **Musteriler**, **Kullanicilar** (SifreHash, Rol: Admin/SatisPersoneli),
  **Satislar** (Musteri, Kullanici, ToplamTutar; tarih = OlusturmaTarihi), **SatisDetaylari** (Adet, BirimFiyat),
  **Yorumlar** (Urun, Musteri, Puan 1–5, Metin).

Önemli teknik notlar:
- Entity property'lerinde setter içi doğrulama var ve private backing field kullanılıyor (`_ad`, `_fiyat`...).
  EF Core alan erişimiyle (field access) okuduğu için veritabanından yükleme doğrulamaya takılmaz.
- SQLite `decimal` sorgularda sıralama/karşılaştırma desteklemez: DbContext'te decimal alanlara `HasConversion<double>()` uygula.
- Enum'ları okunabilirlik için string olarak sakla (`HasConversion<string>()`).
- Migration yerine başlangıçta `Database.EnsureCreated()` + seed veri (gerçekçi ~30 ürün: AM5/LGA1700 işlemciler,
  uyumlu anakartlar, DDR4/DDR5 RAM, RTX/RX kartlar, PSU'lar; birkaç müşteri ve yorum; admin kullanıcı).
- Şifreler SHA256 ile hash'lenir (`DAL/Yardimcilar/SifreHasher`). Örnek kullanıcılar: admin/admin123, satis/satis123.
- Repository her işlemde yeni, kısa ömürlü DbContext açar; okumalar AsNoTracking.
  Yazma işlemlerinde ilişkiler navigation ile değil **Id ile** verilir (MarkaId, UrunId...).
- `EnsureCreated` kullanıldığı için entity'lerde değişiklik yapılırsa `bin/Debug/.../DonanimSatis.db` silinmeli
  (uygulama açılışta yeniden oluşturur).
- Ayarlar: `DAL/Ayarlar/UygulamaAyarlari` → `DonanimSatis.UI/appsettings.json` (gitignore'da).
  Şablon: `appsettings.example.json`.

## Mevcut BLL yapısı

- `BaseServis<T>` (abstract, Template Method: Ekle/Guncelle → abstract `Dogrula` → Repo; DbUpdateException → ValidationException)
- `MarkaServisi`, `MusteriServisi`, `UrunServisi` (Ara, TipeGoreGetir<T>), `KullaniciServisi` (GirisYap, KullaniciEkle), `YorumServisi`
- `SatisServisi.SatisYap(musteriId, Sepet)` — transaction ile stok düşer; `Oturum.AktifKullanici` gerekir
- `Modeller/Sepet`, `SepetKalemi`; `UyumlulukServisi.Kontrol(IEnumerable<Urun>)` → `UyumlulukSonucu`
- `UygulamaBaslatici.Baslat()` (Program.cs açılışta çağırır)

## Yapay zeka özellikleri

1. **Bütçeye göre sistem önerisi**: kullanıcı bütçe + kullanım amacı yazar; stoktaki ürünler (Id, kategori, ad, fiyat, özellik özeti)
   prompt'a eklenir; Gemini'den sadece bu Id'lerden seçim yapan JSON + Türkçe gerekçe istenir; sonuç `UyumlulukServisi`
   ile kod tarafında doğrulanır (soket eşleşmesi, RAM tipi, PSU watt ≥ toplam tüketim × 1.3 gibi).
2. **Sepet yorumu**: satış ekranındaki sepeti yapay zekaya gönderip darboğaz/uyumluluk yorumu almak.
3. **Müşteri yorumu özeti**: bir ürünün yorumlarını artılar/eksiler olarak özetlemek.

API anahtarı `appsettings.json`'dan (gitignore'da) okunur.

## Çalışma kuralları

- Öğrenci demoda kodu anlatabilmeli: her adımda neyi neden yaptığını kısa ve sade Türkçe ile açıkla,
  özellikle hangi OOP kavramının nerede kullanıldığını belirt.
- Her mantıklı adımdan sonra derle (`dotnet build`) ve küçük, anlamlı, Türkçe mesajlı commit at.
- DevExpress formlarını tasarlarken mümkünse kodla oluştur veya Designer dosyalarıyla uyumlu yaz; öğrenci VS Designer'da açabilmeli.
- Raporun "karşılaşılan zorluklar" bölümü için önemli sorunları ve çözümlerini `docs/gelistirme-notlari.md` dosyasına not et.
