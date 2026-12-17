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
