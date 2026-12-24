using DonanimSatis.DAL.Yardimcilar;
using DonanimSatis.Entities.Concrete;
using DonanimSatis.Entities.Enums;

namespace DonanimSatis.DAL.Context;

/// <summary>
/// Boş veritabanını örnek verilerle doldurur (seed).
/// Fiyatlar ve stoklar örnek amaçlıdır.
/// </summary>
internal static class VeriTohumlayici
{
    public static void Yukle(AppDbContext ctx)
    {
        // ---------------- Markalar ----------------
        var amd = new Marka { Ad = "AMD" };
        var intel = new Marka { Ad = "Intel" };
        var asus = new Marka { Ad = "ASUS" };
        var msi = new Marka { Ad = "MSI" };
        var gigabyte = new Marka { Ad = "Gigabyte" };
        var sapphire = new Marka { Ad = "Sapphire" };
        var corsair = new Marka { Ad = "Corsair" };
        var kingston = new Marka { Ad = "Kingston" };
        var gskill = new Marka { Ad = "G.Skill" };
        var samsung = new Marka { Ad = "Samsung" };
        var wd = new Marka { Ad = "Western Digital" };
        var seagate = new Marka { Ad = "Seagate" };
        var seasonic = new Marka { Ad = "Seasonic" };
        var coolerMaster = new Marka { Ad = "Cooler Master" };

        ctx.Markalar.AddRange(amd, intel, asus, msi, gigabyte, sapphire, corsair,
            kingston, gskill, samsung, wd, seagate, seasonic, coolerMaster);

        // ---------------- İşlemciler ----------------
        var r5_5600 = new Islemci { Ad = "Ryzen 5 5600", Marka = amd, Fiyat = 3_299m, Stok = 15, Soket = "AM4", CekirdekSayisi = 6, IzlekSayisi = 12, TemelHizGHz = 3.5, TDP = 65, DahiliGrafikVar = false, Aciklama = "AM4 platformu için uygun fiyatlı oyun işlemcisi." };
        var r5_7600 = new Islemci { Ad = "Ryzen 5 7600", Marka = amd, Fiyat = 7_499m, Stok = 12, Soket = "AM5", CekirdekSayisi = 6, IzlekSayisi = 12, TemelHizGHz = 3.8, TDP = 65, DahiliGrafikVar = true, Aciklama = "AM5 platformunda fiyat/performans işlemcisi." };
        var r7_7800x3d = new Islemci { Ad = "Ryzen 7 7800X3D", Marka = amd, Fiyat = 16_999m, Stok = 6, Soket = "AM5", CekirdekSayisi = 8, IzlekSayisi = 16, TemelHizGHz = 4.2, TDP = 120, DahiliGrafikVar = true, Aciklama = "3D V-Cache sayesinde oyunlarda çok güçlü." };
        var r9_9900x = new Islemci { Ad = "Ryzen 9 9900X", Marka = amd, Fiyat = 17_999m, Stok = 4, Soket = "AM5", CekirdekSayisi = 12, IzlekSayisi = 24, TemelHizGHz = 4.4, TDP = 120, DahiliGrafikVar = true, Aciklama = "Oyun ve içerik üretimi için çok çekirdekli işlemci." };
        var i5_13400f = new Islemci { Ad = "Core i5-13400F", Marka = intel, Fiyat = 5_999m, Stok = 10, Soket = "LGA1700", CekirdekSayisi = 10, IzlekSayisi = 16, TemelHizGHz = 2.5, TDP = 65, DahiliGrafikVar = false, Aciklama = "Dahili grafik birimi yoktur, ekran kartı gerekir." };
        var i7_14700k = new Islemci { Ad = "Core i7-14700K", Marka = intel, Fiyat = 14_999m, Stok = 5, Soket = "LGA1700", CekirdekSayisi = 20, IzlekSayisi = 28, TemelHizGHz = 3.4, TDP = 125, DahiliGrafikVar = true, Aciklama = "Hız aşırtmaya uygun üst seviye işlemci." };

        // ---------------- Anakartlar ----------------
        var b550m = new Anakart { Ad = "B550M DS3H", Marka = gigabyte, Fiyat = 3_499m, Stok = 8, Soket = "AM4", Yonga = "B550", BellekTipi = BellekTipi.DDR4, FormFaktor = "mATX", RamSlotSayisi = 4 };
        var b650GamingPlus = new Anakart { Ad = "B650 Gaming Plus WiFi", Marka = msi, Fiyat = 6_999m, Stok = 7, Soket = "AM5", Yonga = "B650", BellekTipi = BellekTipi.DDR5, FormFaktor = "ATX", RamSlotSayisi = 4 };
        var tufB650 = new Anakart { Ad = "TUF Gaming B650-Plus WiFi", Marka = asus, Fiyat = 7_999m, Stok = 5, Soket = "AM5", Yonga = "B650", BellekTipi = BellekTipi.DDR5, FormFaktor = "ATX", RamSlotSayisi = 4 };
        var b760m = new Anakart { Ad = "PRO B760M-A DDR4", Marka = msi, Fiyat = 4_299m, Stok = 9, Soket = "LGA1700", Yonga = "B760", BellekTipi = BellekTipi.DDR4, FormFaktor = "mATX", RamSlotSayisi = 4 };
        var z790 = new Anakart { Ad = "ROG Strix Z790-E Gaming WiFi", Marka = asus, Fiyat = 16_999m, Stok = 2, Soket = "LGA1700", Yonga = "Z790", BellekTipi = BellekTipi.DDR5, FormFaktor = "ATX", RamSlotSayisi = 4 };

        // ---------------- RAM ----------------
        var ddr4_16 = new Ram { Ad = "FURY Beast 16GB (2x8) DDR4 3200", Marka = kingston, Fiyat = 1_499m, Stok = 20, BellekTipi = BellekTipi.DDR4, KapasiteGB = 16, HizMHz = 3200, ModulSayisi = 2 };
        var ddr4_32 = new Ram { Ad = "Vengeance LPX 32GB (2x16) DDR4 3600", Marka = corsair, Fiyat = 2_799m, Stok = 14, BellekTipi = BellekTipi.DDR4, KapasiteGB = 32, HizMHz = 3600, ModulSayisi = 2 };
        var ddr5_32 = new Ram { Ad = "FURY Beast 32GB (2x16) DDR5 5600", Marka = kingston, Fiyat = 3_799m, Stok = 15, BellekTipi = BellekTipi.DDR5, KapasiteGB = 32, HizMHz = 5600, ModulSayisi = 2 };
        var ddr5_32_6000 = new Ram { Ad = "Trident Z5 RGB 32GB (2x16) DDR5 6000", Marka = gskill, Fiyat = 4_599m, Stok = 8, BellekTipi = BellekTipi.DDR5, KapasiteGB = 32, HizMHz = 6000, ModulSayisi = 2 };
        var ddr5_64 = new Ram { Ad = "Vengeance 64GB (2x32) DDR5 6000", Marka = corsair, Fiyat = 8_499m, Stok = 3, BellekTipi = BellekTipi.DDR5, KapasiteGB = 64, HizMHz = 6000, ModulSayisi = 2 };

        // ---------------- Ekran Kartları ----------------
        var rx7600 = new EkranKarti { Ad = "Pulse Radeon RX 7600 8GB", Marka = sapphire, Fiyat = 9_999m, Stok = 6, VramGB = 8, TDP = 165, OnerilenPsuWatt = 550, Aciklama = "1080p oyun için bütçe dostu kart." };
        var rtx5060 = new EkranKarti { Ad = "Dual GeForce RTX 5060 8GB", Marka = asus, Fiyat = 14_999m, Stok = 8, VramGB = 8, TDP = 145, OnerilenPsuWatt = 550, Aciklama = "1080p'de yüksek ayarlar, DLSS desteği." };
        var rtx5070 = new EkranKarti { Ad = "GeForce RTX 5070 Ventus 2X 12GB", Marka = msi, Fiyat = 29_999m, Stok = 5, VramGB = 12, TDP = 250, OnerilenPsuWatt = 650, Aciklama = "1440p oyun için güçlü seçenek." };
        var rx9070xt = new EkranKarti { Ad = "Nitro+ Radeon RX 9070 XT 16GB", Marka = sapphire, Fiyat = 33_999m, Stok = 3, VramGB = 16, TDP = 304, OnerilenPsuWatt = 750, Aciklama = "1440p ve 4K için bol VRAM'li kart." };
        var rtx5080 = new EkranKarti { Ad = "GeForce RTX 5080 Windforce 16GB", Marka = gigabyte, Fiyat = 54_999m, Stok = 0, VramGB = 16, TDP = 360, OnerilenPsuWatt = 850, Aciklama = "4K oyun için üst seviye kart. (Stokta yok)" };

        // ---------------- Depolama ----------------
        var ssd990 = new Depolama { Ad = "990 PRO 1TB NVMe", Marka = samsung, Fiyat = 4_499m, Stok = 10, Tip = DepolamaTipi.NVMe_SSD, KapasiteGB = 1000, OkumaHiziMBs = 7450 };
        var sn580 = new Depolama { Ad = "Blue SN580 1TB NVMe", Marka = wd, Fiyat = 2_699m, Stok = 18, Tip = DepolamaTipi.NVMe_SSD, KapasiteGB = 1000, OkumaHiziMBs = 4150 };
        var evo870 = new Depolama { Ad = "870 EVO 500GB SATA", Marka = samsung, Fiyat = 1_999m, Stok = 7, Tip = DepolamaTipi.SATA_SSD, KapasiteGB = 500, OkumaHiziMBs = 560 };
        var barracuda = new Depolama { Ad = "BarraCuda 2TB HDD", Marka = seagate, Fiyat = 2_199m, Stok = 9, Tip = DepolamaTipi.HDD, KapasiteGB = 2000, OkumaHiziMBs = 190 };

        // ---------------- Güç Kaynakları ----------------
        var cv550 = new GucKaynagi { Ad = "CV550 550W", Marka = corsair, Fiyat = 2_199m, Stok = 10, Watt = 550, Sertifika = "80+ Bronze", Moduler = false };
        var mwe650 = new GucKaynagi { Ad = "MWE Gold 650 V2", Marka = coolerMaster, Fiyat = 3_299m, Stok = 8, Watt = 650, Sertifika = "80+ Gold", Moduler = true };
        var focus750 = new GucKaynagi { Ad = "Focus GX-750", Marka = seasonic, Fiyat = 4_499m, Stok = 6, Watt = 750, Sertifika = "80+ Gold", Moduler = true };
        var rm850e = new GucKaynagi { Ad = "RM850e 850W", Marka = corsair, Fiyat = 5_499m, Stok = 5, Watt = 850, Sertifika = "80+ Gold", Moduler = true };
        var vertex1000 = new GucKaynagi { Ad = "Vertex GX-1000", Marka = seasonic, Fiyat = 7_999m, Stok = 2, Watt = 1000, Sertifika = "80+ Gold", Moduler = true };

        ctx.Urunler.AddRange(
            r5_5600, r5_7600, r7_7800x3d, r9_9900x, i5_13400f, i7_14700k,
            b550m, b650GamingPlus, tufB650, b760m, z790,
            ddr4_16, ddr4_32, ddr5_32, ddr5_32_6000, ddr5_64,
            rx7600, rtx5060, rtx5070, rx9070xt, rtx5080,
            ssd990, sn580, evo870, barracuda,
            cv550, mwe650, focus750, rm850e, vertex1000);

        // ---------------- Müşteriler ----------------
        var ahmet = new Musteri { Ad = "Ahmet", Soyad = "Yılmaz", Telefon = "05321234567", Eposta = "ahmet.yilmaz@example.com", Adres = "Kadıköy, İstanbul" };
        var elif = new Musteri { Ad = "Elif", Soyad = "Kaya", Telefon = "05339876543", Eposta = "elif.kaya@example.com", Adres = "Çankaya, Ankara" };
        var mehmet = new Musteri { Ad = "Mehmet", Soyad = "Demir", Telefon = "05445556677", Eposta = "mehmet.demir@example.com", Adres = "Bornova, İzmir" };
        var zeynep = new Musteri { Ad = "Zeynep", Soyad = "Çelik", Telefon = "05051112233", Eposta = "zeynep.celik@example.com", Adres = "Nilüfer, Bursa" };
        var can = new Musteri { Ad = "Can", Soyad = "Arslan", Telefon = "05427778899", Eposta = "can.arslan@example.com", Adres = "Muratpaşa, Antalya" };

        // Kayıt bırakmak istemeyen müşterilerin satışları bu özel kayda yazılır
        var perakende = new Musteri { Ad = "Perakende", Soyad = "Müşteri", PerakendeMi = true };

        ctx.Musteriler.AddRange(ahmet, elif, mehmet, zeynep, can, perakende);

        // ---------------- Kullanıcılar ----------------
        var admin = new Kullanici { KullaniciAdi = "admin", SifreHash = SifreHasher.Hashle("admin123"), AdSoyad = "Sistem Yöneticisi", Rol = KullaniciRol.Admin };
        var satisci = new Kullanici { KullaniciAdi = "satis", SifreHash = SifreHasher.Hashle("satis123"), AdSoyad = "Satış Personeli", Rol = KullaniciRol.SatisPersoneli };

        ctx.Kullanicilar.AddRange(admin, satisci);

        // ---------------- Müşteri yorumları ----------------
        ctx.Yorumlar.AddRange(
            new Yorum { Urun = r7_7800x3d, Musteri = ahmet, Puan = 5, Metin = "Oyunlarda inanılmaz performans, sıcaklıklar da makul seviyede." },
            new Yorum { Urun = r7_7800x3d, Musteri = elif, Puan = 4, Metin = "Çok hızlı ama fiyatı biraz yüksek." },
            new Yorum { Urun = rtx5070, Musteri = mehmet, Puan = 5, Metin = "1440p'de tüm oyunlar akıcı, kart sessiz çalışıyor." },
            new Yorum { Urun = rtx5070, Musteri = zeynep, Puan = 3, Metin = "Performansı iyi ama 12 GB VRAM ileride yetmeyebilir." },
            new Yorum { Urun = rtx5060, Musteri = can, Puan = 4, Metin = "1080p için fiyat/performans ürünü, tavsiye ederim." },
            new Yorum { Urun = ssd990, Musteri = elif, Puan = 5, Metin = "Bilgisayar saniyeler içinde açılıyor, oyunlar çok hızlı yükleniyor." },
            new Yorum { Urun = cv550, Musteri = mehmet, Puan = 2, Metin = "Biraz sesli çalışıyor, sadece giriş seviyesi sistemler için yeterli." },
            new Yorum { Urun = b650GamingPlus, Musteri = ahmet, Puan = 4, Metin = "BIOS güncellemesi gerekti ama sonrasında sorunsuz çalışıyor." });

        // ---------------- Örnek satışlar (son 3 hafta) ----------------
        // Özet panelindeki grafiklerin boş görünmemesi için. Tarihler bugüne göre hesaplanır.
        // Stoklar yukarıda satışlardan SONRAKİ hâliyle girildiği için burada stok düşülmez.
        Satis YeniSatis(int gunOnce, int saat, Musteri musteri, Kullanici kullanici, string aciklama, params Urun[] urunler)
        {
            var satis = new Satis
            {
                Musteri = musteri,
                Kullanici = kullanici,
                OlusturmaTarihi = DateTime.Today.AddDays(-gunOnce).AddHours(saat),
                Aciklama = aciklama
            };
            foreach (var urun in urunler)
                satis.Detaylar.Add(new SatisDetay { Urun = urun, Adet = 1, BirimFiyat = urun.Fiyat });
            satis.ToplamiHesapla();
            return satis;
        }

        ctx.Satislar.AddRange(
            YeniSatis(20, 11, mehmet, satisci, "1080p oyun sistemi", i5_13400f, b760m, ddr4_16, rx7600, sn580, cv550),
            YeniSatis(19, 15, perakende, satisci, null, evo870),
            YeniSatis(17, 13, zeynep, admin, null, rtx5060),
            YeniSatis(16, 17, perakende, satisci, null, ddr4_32),
            YeniSatis(15, 10, can, satisci, "4K oyun sistemi", r7_7800x3d, tufB650, ddr5_32_6000, rtx5080, ssd990, rm850e),
            YeniSatis(13, 14, perakende, satisci, null, barracuda),
            YeniSatis(12, 16, elif, admin, "Yükseltme", ddr5_64),
            YeniSatis(11, 12, ahmet, satisci, null, mwe650),
            YeniSatis(10, 18, perakende, satisci, null, sn580),
            YeniSatis(9, 11, zeynep, satisci, "İçerik üretimi sistemi", r9_9900x, b650GamingPlus, ddr5_64, rx9070xt, ssd990, focus750),
            YeniSatis(7, 15, perakende, admin, null, r5_5600, b550m),
            YeniSatis(6, 13, mehmet, satisci, null, rtx5070),
            YeniSatis(5, 16, can, satisci, null, z790, i7_14700k),
            YeniSatis(4, 12, perakende, satisci, null, ddr5_32),
            YeniSatis(3, 14, ahmet, admin, "AM5 yükseltme paketi", r5_7600, b650GamingPlus, ddr5_32),
            YeniSatis(2, 17, perakende, satisci, null, evo870, sn580),
            YeniSatis(1, 11, elif, satisci, null, ssd990),
            YeniSatis(0, 10, perakende, satisci, null, rtx5060, cv550));

        ctx.SaveChanges();
    }
}
