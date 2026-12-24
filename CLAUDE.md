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

## Arayüz kararları (öğrenciyle birlikte seçildi, 17-18 Ara)

Tasarım tuvali: https://claude.ai/artifact/P86bfschpwMeyrLVrE98YF ("Zengin tasarımlar" sayfası esas alınır).

- **Tarz:** "Zengin tasarım": koyu lacivert kenar menü (#151B2B, aktif öğe #24304A, vurgu #2563EB),
  açık içerik zemini (#F4F6FA), beyaz kartlar (radius 12), kategori renkleri: İşlemci #2563EB, Ekran Kartı #7C3AED,
  Anakart #0E7490, RAM #0F8A5F, Depolama #C2410C, Güç Kaynağı #B45309; yapay zeka öğeleri mor (#6D3FD1, zemin #F3EEFD).
  DevExpress karşılıkları: FluentDesignForm + AccordionControl (menü), TileView (ürün kartları),
  ChartControl (alan + halka grafik), GaugeControl (aylık hedef), GridControl, LayoutControl.
- **Ekranlar:** Giriş (zengin tarza uyarlanacak), Özet Paneli, Ürünler (kart galerisi + sağ detay paneli, Tablo görünümüne geçiş),
  Müşteriler (+ müşteriye özel YZ önerisi), Satış (Kasa), Satış Geçmişi (+ fatura PDF), Sistem Asistanı (sohbet tarzı),
  Yorum Analizi (YZ duygu analizi), Kritik Stok, Raporlar.
- **Giriş ekranı:** VAR (personel girişi; müşteriler giriş yapmaz).
- **Roller:** Satış personeli ürün silemez, Raporlar ve Kullanıcılar menüsünü görmez; Admin her şeyi görür.
- **Ek özellikler:** Satış faturası PDF (DevExpress XtraReports), müşteriye özel YZ önerisi (geçmiş alışverişlerden),
  Yorum Analizi ekranında YZ duygu analizi (olumlu/olumsuz etiketi + en çok şikayet edilen konular).
- **Perakende (kayıtsız) satış:** Satış ekranında "Kayıtlı müşteri | Perakende" seçimi. Perakende seçilirse satış,
  seed'de oluşturulan özel "Perakende Müşteri" kaydına yazılır (Musteri'ye `bool PerakendeMi` eklenecek; bu kayıt
  Müşteriler listesinde gösterilmez, silinemez/düzenlenemez). Fatura "Perakende Müşteri" adına kesilir.
- **Seçilmeyenler:** açık/koyu tema geçişi ve kritik stok bildirim balonu (tasarımdaki tema düğmesi kaldırılacak).
- **Örnek veri:** seed'e son ~3 haftaya yayılmış 15-20 örnek satış eklenecek (grafikler dolu görünsün).

### Final görsel kimlik (18 Ara, tuvalde "Final · Orijinal tasarım" sayfası)

- Mağaza adı **YONGA** ("çip"in Türkçesi), alt yazı "Donanım & Sistem". Logo: turkuaz kare içinde çip ikonu.
  Kenar menü #111A2E + silik turkuaz (#2DD4BF) devre yolu deseni, aktif öğe turkuaz.
  Menü yazıları öğrencinin isteğiyle büyütüldü: öğeler 14.5 px (satır 42 px, ikon 20 px), grup başlıkları 12 px,
  logo yazısı 18 px. DevExpress'te AccordionControl öğe fontunu buna yakın tut (~11pt).
- Yapay zeka asistanının adı **Çekirdek Zekâ** ("çekirdek" + "yapay zekâ" kelime oyunu); görseli "H · Çekirdek" amblemi: koyu altıgen, içinde turkuaz çerçeveli
  çip ve ortasında turkuaz yapay zeka ışıltısı (SVG). Menüde küçük turkuaz altıgen ikon. Tüm YZ çıktıları "Çekirdek Zekâ diyor ki" diliyle; ciddi ama samimi, kısa,
  uzman danışman tonu. Menüde "YAPAY ZEKA" grubu altında "Çekirdek Zekâ" (sohbet asistanı) ve "Yorum Analizi".
- Her kategori için renkli SVG parça çizimi (DevExpress SvgImageCollection ile kullanılacak). Fiyat/teknik değerlerde
  monospace yazı (Cascadia Code / Consolas). Kartlar radius 16, zemin #F3F6FB.
- Yeni ekranlar: **Sanal Kasa** (kasa şeması; İşlemci/Anakart/RAM/Ekran Kartı/Depolama/Güç Kaynağı yuvaları,
  uyum rozetleri, boş yuvaya tıklayınca uyumlu ürünler, güç çubuğu, Çekirdek Zekâ'nın önerisi) ve **Ürün Karşılaştır**
  (aynı kategoriden en fazla 3 ürün; fiyat, özellik çubukları, GB başına fiyat, puan, stok; Çekirdek Zekâ'nın kime uygun yorumu).
  Öğrenci sanal kasayı projenin en özgün özelliği olarak görüyor: kodda özel özen göster.
  **Seçilen sanal kasa tasarımı: E (birleşik)** — dışta kasa çerçevesi (sağda 3 fan, altta güç kaynağı bölmesi),
  içte gerçek yuva yerleşimli anakart ve baskı etiketleri (CPU1 · AM5, DIMM_A1..B2, PCIE_X16, M2_1, B650, ATX_PWR),
  ATX_PWR'den güç kaynağına kesik çizgili kablo. Uygulama: DevExpress SvgImageBox; tek SVG, her yuva id'li ve tıklanabilir.
  Sağ panelde 'Yuva durumu' listesi aynı etiketleri kullanır.
  Öğrencinin onayladığı DevExpress karşılığı (tuvalde 'Sanal kasa E · DevExpress'te nasıl görünecek'):
  FluentDesignForm + AccordionControl; üstte RadioGroup (Kayıtlı/Perakende) + LookUpEdit (müşteri);
  solda GridControl/TileView (uyumlu parçalar); ortada SvgImageBox; sağda LayoutControl grupları
  (Çekirdek Zekâ önerisi + 2 SimpleButton, ProgressBarControl güç, yuva durumu etiketleri), altta toplam + büyük buton.
  **Isı yükü ve soğutma paneli (18 Ara, öğrenci beğendi; tuvalde 'Sanal kasa E · Isı yükü ve soğutma paneli')**:
  sağ panelde turuncu çerçeveli kutu. Isı yükü = işlemci TDP + ekran kartı TDP (gerçek °C GÖSTERME: sensör yok, uydurma olur).
  Seviye: <200 W Düşük, 200–400 W Orta, >400 W Yüksek; GaugeControl (lineer, 3 renk bölgesi) ile.
  Öneriler: işlemci TDP ≤ 105 W → kutu fanı yeterli, üstü → kule tipi soğutucu; Orta → 2 kasa fanı (1 ön emiş + 1 arka egzoz),
  Yüksek → 3+ fan / sıvı soğutma. Kasa SVG'sinde CPU/GPU üstünde "65 W ısı" rozetleri, fanlarda hava akışı okları.
  BLL: UyumlulukServisi'ne IsiYukuHesapla() (UyumlulukSonucu'na IsiYukuWatt, IsiSeviyesi, SogutmaOnerileri). Bu sürümde
  'Yuva durumu' listesi yer açmak için kaldırılabilir (bilgi zaten SVG rozetlerinde).
  Vakit kalırsa listesi: darboğaz (denge) göstergesi (tuvalde 'Sanal kasa · Darboğaz'; sağ panel sekmeli Güç | Isı yükü | Denge;
  Islemci/EkranKarti'ya PerformansPuani 1-100 alanı gerekir, "FPS tahmini değildir" notu).
  Önerilen puanlar: 5600 45, 13400F 55, 7600 62, 9900X 80, 14700K 82, 7800X3D 85; RX7600 48, RTX5060 55, RTX5070 70,
  RX9070XT 85, RTX5080 95. Hesap: gereken = GPU puanı × (1080p 1.1 / 1440p 0.9 / 4K 0.7); fark = (CPU − gereken)/gereken;
  ±%10 Dengeli, altı "İşlemci geride", üstü "Ekran kartı geride". Yapılamazsa Çekirdek Zekâ yorumunda dengeyi söyler.
  Sistem teklifi PDF'i öğrenci istemedi: YAPILMAYACAK (Teklif PDF butonu da yok). Satış faturası PDF'i ise duruyor.
- Diğer ekranlar "Zengin tasarımlar" sayfasındaki yerleşimi bu kimlikle kullanır.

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
- `EnsureCreated` kullanıldığı için tablo yapısı değişince eski veritabanı otomatik silinip yeniden oluşturulur:
  `VeritabaniBaslatici.SemaSurumu` SQLite `PRAGMA user_version` ile karşılaştırılır. **Entity'ye alan eklenince SemaSurumu'nu 1 artır**
  (şu an 3: Musteri.PerakendeMi + 18 örnek satış). Elle .db silmeye gerek yok.
- Perakende müşteri: `Musteri.PerakendeMi = true` olan tek kayıt ("Perakende Müşteri"); `MusteriServisi.KayitliMusteriler()`
  bu kaydı hariç tutar, `PerakendeMusteri()` onu getirir; düzenlenemez/silinemez.
- Örnek satışlar: son 21 güne yayılmış 18 satış (~351.561 ₺), tarihler `DateTime.Today`'e göre seed anında hesaplanır.
- Ayarlar: `DAL/Ayarlar/UygulamaAyarlari` → `DonanimSatis.UI/appsettings.json` (gitignore'da).
  Şablon: `appsettings.example.json`.

## Mevcut BLL yapısı

- `BaseServis<T>` (abstract, Template Method: Ekle/Guncelle → abstract `Dogrula` → Repo; DbUpdateException → ValidationException)
- `MarkaServisi`, `MusteriServisi`, `UrunServisi` (Ara, TipeGoreGetir<T>), `KullaniciServisi` (GirisYap, KullaniciEkle), `YorumServisi`
- `SatisServisi.SatisYap(musteriId, Sepet)` — transaction ile stok düşer; `Oturum.AktifKullanici` gerekir
- `Modeller/Sepet`, `SepetKalemi`; `UyumlulukServisi.Kontrol(IEnumerable<Urun>)` → `UyumlulukSonucu`
- `UygulamaBaslatici.Baslat()` (Program.cs açılışta çağırır)
- `PanelServisi.OzetGetir()` → `Modeller/PanelOzeti` (bu ay ciro, aylık hedef 500.000 ₺, kritik stok ≤ 3, kategori stokları,
  son 30 gün günlük ciro, son yorumlar, Çekirdek Zekâ selamlama/öneri metni — şimdilik kural tabanlı, sonra Gemini).

## Arayüz yapısı (DevExpress 26.1.7, paket: DevExpress.Win.Design, tema: WXI)

- Formlar kodla kuruluyor (Designer dosyası yok). `Program.cs`: tr-TR kültür, WXI teması, giriş → ana form döngüsü (Çıkış → tekrar giriş).
- `GirisForm` (XtraForm): sol lacivert marka alanı + sağda giriş; demo hesaplar ekranda yazıyor.
- `AnaForm` (FluentDesignForm + FluentDesignFormControl + FluentFormDefaultManager): sol panel = logo şeridi + AccordionControl
  (MAĞAZA / YAPAY ZEKA / YÖNETİM[sadece admin]) + kullanıcı şeridi (baş harf avatarı, rol, çıkış). İçerik FluentDesignFormContainer'da.
- Sayfalar: `Sayfalar/SayfaBase` (abstract XtraUserControl: Baslik, virtual Yenile, SayfaAcIstendi olayı), `SayfaTuru` enum,
  AnaForm.SayfaOlustur fabrika metodu, sayfalar önbellekte tutulur ve her gösterimde Yenile() çağrılır.
  Hazır: `OzetPaneliSayfasi` (Çekirdek Zekâ kartı, 4 KpiKarti, ChartControl bar trend Hafta/Ay, doughnut kategori,
  son yorumlar, GridControl sipariş listesi, ProgressBarControl aylık hedef).
  `UrunlerSayfasi` (GridControl+TileView kart galerisi, SearchControl arama, kategori CheckButton filtreleri, sağda ayrıntı +
  yorumlar, Düzenle / Sil[sadece admin, BLL'de de kontrol] / Sanal kasaya tak), `UrunForm` (türe özel alanlar entity'deki
  `[Display(Name, Order)]` etiketlerinden reflection ile üretilir; yeni üründe Activator.CreateInstance).
  `SanalKasaSayfasi` (ortada SvgImageBox; SVG `Tema/KasaSvg` ile kasanın durumuna göre her değişimde yeniden üretilir,
  yuvalar id="yuva-{YuvaTuru}" görünmez dikdörtgenlerle tıklanır; solda seçili yuvanın adayları TileView'de ✓/!/✕ durumuyla;
  sağda Çekirdek Zekâ kural tabanlı öneri + "Öneriyi tak", güç ProgressBar, ısı yükü `Tema/SeviyeCubugu`, uyumluluk listesi,
  toplam + Satışı tamamla [Kayıtlı müşteri LookUpEdit / Perakende RadioGroup]). Diğer sayfalar geçici `YakindaSayfasi`.
  `MusterilerSayfasi` (GridControl: arama satırı, toplam/sayı footer'ı; sağda müşteri kartı, aldığı ürünler,
  Çekirdek Zekâ "Öneri hazırla" → `MusteriyeOzelOneriAsync`), `MusteriForm`.
  `SatisGecmisiSayfasi` (GridControl: arama, sürükle-bırak gruplama + grup toplamı, footer toplam; sağda kalemler,
  "Faturayı önizle" / "PDF olarak kaydet"). `Raporlar/FaturaRaporu` (XtraReport kodla, tek DetailBand, DXFont,
  KDV %20 dahil fiyattan ayrıştırılır, "örnek fatura, resmi belge değil" notu; ReportPrintTool.ShowPreviewDialog, ExportToPdf).
  Sanal kasada satıştan sonra "Faturayı görmek ister misin?" sorulur. csproj'a DevExpress.Win.Reporting eklendi.
  `YorumAnaliziSayfasi` (4 KpiKarti, yorum GridControl RowAutoHeight + Memo; "Yorumları analiz et" → `YorumlariAnalizEtAsync`
  JSON {yorumlar[id,duygu,konu], artilar, eksiler, ozet}; duygu sütunu renkli, doughnut dağılım; `YorumForm` RatingControl ile;
  silme sadece admin). Analiz sonucu DB'de tutulmaz, oturum boyunca bellekte.
  `KarsilastirSayfasi` (kategori CheckButton + 3 LookUpEdit; DataTable → GridView; satırlar Fiyat/Stok/Puan + [Display]
  reflection + GB başına fiyat + tahmini güç; her satırda en iyi değer yeşil (Fiyat/TDP/GB başına/güç küçük iyi);
  "Karşılaştırmayı yorumla" → `KarsilastirAsync`; ürün başına "Kasaya tak").
  `KullanicilarSayfasi` (sadece admin menüsü; Yeni/Şifre sıfırla[XtraInputBox şifreli]/Aktif-pasif/Sil; `KullaniciForm`).
  KullaniciServisi: KullaniciEkle/SifreSifirla/AktiflikDegistir/Sil → admin kontrolü BLL'de, kendi hesabını kapatamaz/silemez.
  Tüm ekranlar tamam; `YakindaSayfasi` artık kullanılmıyor.
- BLL'de `Modeller/SanalKasa` (YuvaTuru enum + Etiket/KategoriAdi uzantıları, Tak/Cikar/Kontrol, Degerlendir(aday) → AdayDurumu,
  Adaylar, EnUygunOneri, SepeteDonustur). `UyumlulukSonucu`'na GerekenPsuWatt, IsiYukuWatt, IsiSeviyesi, SogutmaOnerileri eklendi.
  `Tema/PaylasilanKasa`: Ürünler ve Sanal Kasa aynı SanalKasa nesnesini kullanır.
- DİKKAT: Bir kontrolün LookAndFeel'ine WXI paleti (ör. "Darkness") vermek TÜM uygulamanın paletini değiştirir.
  Sol menü bu yüzden ayrı tema kullanır: `SkinStyle.Office2019Black`. SVG'lerde tam #FFFFFF kullanma (palet yeniden boyar), #FEFEFE kullan.
  TileViewItemElement'te AllowHtmlText YOK: renkli yazı için `ItemCustomize` olayında `e.Item.Elements[i].Appearance.Normal.ForeColor`.
  Control'den türeyen sınıflardaki public set'li property'lere `[Browsable(false), DesignerSerializationVisibility(Hidden)]` ekle (WFO1000 hatası).
- `Tema/`: Renkler (kategori renkleri dahil), Fontlar, Bicim (Para/Puan/BasHarfler), SvgIkonlar (SVG metni → SvgImage),
  Kart (beyaz kutu, başlık şeridi + BaslikSagi + Icerik), KpiKarti, Mesaj (XtraMessageBox; ValidationException → uyarı).

## Yapay zeka (uygulandı: 24 Ara)

- DAL: `YapayZeka/IYapayZekaIstemcisi` (HazirMi, ModelAdi, CevapAlAsync(sistemTalimati, mesajlar, jsonIste)),
  `GeminiIstemcisi` (REST v1beta generateContent, anahtar `x-goog-api-key` başlığında, `responseMimeType=application/json`,
  "thought" parçaları atlanır, Türkçe hata mesajları: geçersiz anahtar / model bulunamadı / kota). `YapayZekaMesaji(Rol, Metin)`.
- BLL: `CekirdekZekaServisi` (istemci constructor'dan verilebilir): `SohbetEtAsync(gecmis)` (talimata stok listesi eklenir),
  `KasaYorumlaAsync(SanalKasa)` (kime uygun + darboğaz + iyileştirme), `SistemOnerAsync(butce, amac)` → `SistemOnerisi`
  (JSON {urunIdleri, gerekce} → Id'ler gerçek ürüne çevrilir → UyumlulukServisi; hata/eksik/bütçe aşımı varsa hatalar modele
  geri gönderilip 1 kez daha denenir). Teknik hatalar ValidationException'a çevrilir.
- UI: `CekirdekZekaSayfasi` (sohbet balonları, hazır sorular, Enter=gönder; sağda bütçe + amaç → "Sistem öner" → "Sanal kasaya aktar").
  Sanal kasada "Çekirdek Zekâ'ya sor" butonu (kart yorum gelince 300 px'e büyür). Özet paneli selamlaması hâlâ kural tabanlı.
- Model: appsettings `Gemini:Model` (öğrenci gemini-3.5-flash kullanıyor) + `Gemini:YedekModel` (varsayılan gemini-2.5-flash).
  İstemci: thinkingConfig (gemini-3* → thinkingLevel low, 2.5-flash → thinkingBudget 0; 400 "thinking" gelirse ayarsız tekrar),
  503/500/502/504'te 2 sn + 4 sn bekleyip tekrar, sonra yedek model. Zaman aşımı 120 sn.
- Kalan YZ işleri: müşteriye özel öneri (Müşteriler), yorum duygu analizi + özet (Yorum Analizi).

## Yapay zeka özellikleri (ilk plan)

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
