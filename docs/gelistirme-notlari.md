# Geliştirme Notları

Raporun "Karşılaşılan zorluklar ve çözümler" bölümü için tutulan notlar.

## 16 Aralık – Proje iskeleti

- **Kategori bilgisi nerede tutulmalı?** İlk tasarımda ayrı bir Kategoriler tablosu vardı. Ancak ürün türleri
  (İşlemci, Ekran Kartı...) zaten ayrı sınıflar olduğu için kategori bilgisi iki yerde tutulmuş olacaktı.
  **Çözüm:** Kategoriler tablosu kaldırıldı; her alt sınıf `KategoriAdi` özelliğini kendisi ezerek (override) döndürüyor.
- **Visual Studio sürümü:** Proje .NET 8 ile başladı, Visual Studio 2026 kurulunca .NET 10'a geçirildi.

## 17 Aralık – Veri erişim ve iş katmanı

- **Farklı ürün türleri tek tabloda nasıl saklanır?** EF Core'un TPH (Table Per Hierarchy) yöntemi kullanıldı.
  Tüm ürünler `Urunler` tablosunda, türü `UrunTipi` sütununda. Aynı isimli özellikler (ör. İşlemci ve Anakart'taki
  `Soket`) `HasColumnName` ile aynı sütunu paylaşacak şekilde ayarlandı.
- **SQLite ve decimal:** SQLite'ta gerçek bir decimal türü olmadığı için EF Core, decimal alanlarda sıralama ve
  karşılaştırma yapamıyor. **Çözüm:** Fiyat ve tutar alanları `HasConversion<double>()` ile double olarak saklandı.
- **Doğrulama ve veritabanından okuma:** Entity'lerde property içinde doğrulama var (ör. fiyat ≤ 0 ise hata).
  EF Core private alanları (`_fiyat`) kullanarak okuduğu için veritabanından yükleme bu kontrole takılmıyor.
- **Masaüstünde DbContext ömrü:** Uzun süre açık kalan tek bir DbContext bayat veri ve takip hatalarına yol açabiliyor.
  **Çözüm:** Repository her işlemde kısa ömürlü yeni bir DbContext açıp kapatıyor.
- **Satış ve stok tutarlılığı:** Satış kaydı ile stok düşme işlemi tek bir transaction içinde yapılıyor;
  biri başarısız olursa ikisi de geri alınıyor.
- **Şifre güvenliği:** Şifreler düz metin yerine SHA256 hash olarak saklanıyor.

## Tablo yapısı değişince eski veritabanının kalması

**Sorun:** Migration yerine `EnsureCreated()` kullanıyoruz. Bu metot veritabanı dosyası zaten varsa hiçbir şey yapmaz;
entity'ye yeni bir alan (ör. `Musteri.PerakendeMi`) eklenince eski dosyada o sütun olmadığı için uygulama hata veriyordu
ve her seferinde `.db` dosyasını elle silmek gerekiyordu.

**Çözüm:** SQLite dosyasının başlığındaki `user_version` alanına bir şema sürümü yazdık (`PRAGMA user_version`).
Açılışta bu sayı koddaki `SemaSurumu` sabitiyle karşılaştırılıyor; farklıysa eski dosya silinip yeniden oluşturuluyor
ve örnek veriler tekrar yükleniyor. Windows'ta açık bağlantı dosyayı kilitlediği için silmeden önce
`SqliteConnection.ClearAllPools()` çağrılıyor. (Gerçek bir üründe bunun yerine EF Core migration kullanılmalı; veri kaybolmaz.)

## Her ürün türü için ayrı form yazmamak

**Sorun:** Altı ürün türünün (işlemci, ekran kartı...) her birinin farklı alanları var. Her tür için ayrı ekleme formu
yazmak hem uzun hem de yeni tür eklenince bakımı zor olurdu.

**Çözüm:** Entity'lerdeki türe özel property'lere `[Display(Name = "Çekirdek sayısı", Order = 2)]` etiketi koyduk.
`UrunForm`, seçilen türün property'lerini yansıma (reflection) ile okuyup her biri için türüne uygun düzenleyiciyi
(metin, sayı, onay kutusu, açılır liste) kendisi üretiyor. Yeni ürün nesnesi de `Activator.CreateInstance` ile oluşturuluyor.

## Sanal kasa çiziminin dinamik olması

**Sorun:** Kasa çizimindeki yazılar (takılı parçanın adı, fiyatı, uyum rozetleri) kasanın durumuna göre değişmeli,
yuvalar da tıklanabilmeli.

**Çözüm:** SVG'yi sabit bir dosya olarak değil, kasanın o anki durumundan metin olarak üretiyoruz (`KasaSvg`) ve her
değişimde DevExpress `SvgImageBox`'a yeniden veriyoruz. Her yuvanın üstüne `id="yuva-Islemci"` gibi görünmez bir dikdörtgen
koyduk; `ItemClick` olayında tıklanan öğenin id'sinden hangi yuvaya tıklandığı anlaşılıyor.

## Sol menüyü koyu yapınca bütün uygulamanın kararması

**Sorun:** Sol menüyü (AccordionControl) koyu göstermek için menünün temasına WXI'nin "Darkness" paletini verdik.
Palet temaya ait ortak bir ayar olduğu için tablo, butonlar ve galeri de koyulaştı; bazı yazılar okunmaz oldu.
Ayrıca sanal kasa çizimindeki beyaz kartlar koyu görünüyordu: DevExpress SVG motoru tam beyaz (#FFFFFF) gibi
"standart" renkleri temanın paletine göre yeniden boyuyor.

**Çözüm:** Menüye WXI'nin paleti yerine ayrı bir koyu tema (Office 2019 Black) verdik; ana tema etkilenmiyor.
SVG'de tam beyaz yerine neredeyse beyaz (#FEFEFE) kullandık, böylece renk temadan bağımsız kaldı.

## Yapay zekanın olmayan ürün veya uyumsuz sistem önermesi

**Sorun:** Dil modelleri bazen listede olmayan bir ürün uydurabiliyor veya birbiriyle uyumsuz parçalar (farklı soket,
yetersiz güç kaynağı) önerebiliyor. Bu öneriyle satış yapılırsa müşteri çalışmayan bir sistem alır.

**Çözüm:** Modelden serbest metin yerine sadece stoktaki ürünlerin Id'lerini içeren bir JSON istiyoruz. Gelen Id'ler
veritabanındaki gerçek ürünlere çevriliyor (listede olmayan Id atılıyor) ve kural tabanlı `UyumlulukServisi`'nden geçiriliyor.
Sorun bulunursa hatalar modele geri gönderilip bir kez daha düzeltmesi isteniyor; yine geçmezse ekranda uyarı olarak
gösteriliyor. Yani yapay zeka öneriyor, son sözü kod söylüyor.

## Yapay zekanın geç cevap vermesi (zaman aşımı)

**Sorun:** Yeni Gemini modelleri cevap vermeden önce "düşünme" adımı yapıyor. Özellikle kurallı sistem önerisinde
bu adım uzayınca istek zaman aşımına uğradı ("Gemini zamanında cevap vermedi").

**Çözüm:** İstekte düşünme seviyesini en düşüğe çektik (`thinkingConfig`: Gemini 3 modellerinde `thinkingLevel = low`).
Mağaza asistanı için derin düşünme gerekmiyor; cevap çok daha hızlı geliyor. Bir model bu ayarı tanımazsa istek
ayarsız olarak otomatik tekrar gönderiliyor. Model 35 saniyede hiç cevap vermezse
uygulama beklemeyi bırakıp yedek modele geçiyor (yedek model için sınır 60 saniye).

## Google sunucularının yoğun olması (503 hatası)

**Sorun:** Bazen Gemini "Bu model şu anda çok yoğun" (HTTP 503) cevabı veriyor. Hata bizim kodumuzdan değil, geçici bir durum;
ama kullanıcı her seferinde elle tekrar denemek zorunda kalıyordu.

**Çözüm:** Geçici sunucu hatalarında (503, 500, 502, 504) istek 2 ve 4 saniye arayla otomatik tekrar gönderiliyor.
Yine olmazsa appsettings'teki yedek modele (`Gemini:YedekModel`) geçiliyor. Hepsi başarısız olursa kullanıcıya
Türkçe ve anlaşılır bir mesaj gösteriliyor.

## Laptop ekranında yazıların üst üste binmesi (ekran ölçeği)

**Sorun:** Uygulama monitörde (%100 ölçek) düzgündü, laptopta (%150 ölçek) yazılar üst üste biniyordu. Windows ölçeği
yazı tiplerini büyütüyor, ama kodda piksel olarak verdiğimiz konum ve boyutlar aynı kalıyordu.

**Denenen ama yetmeyen:** Uygulamayı `DpiUnaware` yapmak düzeni düzeltti, fakat Windows pencereyi resim gibi büyüttüğü için
yazılar bulanık göründü.

**Çözüm:** `Tema/Olcek.cs` sınıfındaki `Px()` metodu piksel değerlerini ekranın ölçeğiyle çarpıyor (%150'de `Px(100)` = 150).
Tüm ekranlardaki konum ve boyutlar `Px()` ile yazıldı; `SystemAware` modunda yazılar da net kalıyor.
