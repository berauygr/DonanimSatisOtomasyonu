# Yapay Zeka Destekli Donanım Satış Otomasyonu

Bilgisayar donanım parçası satan bir mağaza için masaüstü satış otomasyonu.
Uygulama; ürün, müşteri ve satış yönetiminin yanında yapay zeka ile
**bütçeye göre sistem önerisi**, **sepet yorumu** ve **müşteri yorumu özeti** sunar.

> Nesne Tabanlı Programlama dersi dönem projesidir. (Geliştirme sürüyor.)

## Kullanılan Teknolojiler

- C# / .NET 10, Windows Forms (Visual Studio 2026)
- DevExpress WinForms bileşenleri
- SQLite + Entity Framework Core 10
- Google Gemini API (yapay zeka)

## Proje Yapısı

| Proje | Görevi |
|---|---|
| `DonanimSatis.Entities` | Varlık sınıfları (Urun ve alt sınıfları, Musteri, Satis...) |
| `DonanimSatis.DAL` | Veri erişim katmanı (DbContext, Repository) |
| `DonanimSatis.BLL` | İş mantığı (servisler, doğrulama, yapay zeka) |
| `DonanimSatis.UI` | DevExpress arayüzü |

## Kurulum ve Çalıştırma

_Proje tamamlandığında eklenecek._
