using System.Diagnostics;
using DevExpress.Drawing;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using DonanimSatis.Entities.Concrete;
using DonanimSatis.UI.Tema;

namespace DonanimSatis.UI.Raporlar;

/// <summary>
/// Satış faturası (DevExpress XtraReports). Rapor Designer yerine kodla kurulur:
/// başlık, müşteri bilgisi, ürün tablosu, KDV dökümü ve not tek bir Detail bandında yer alır.
/// Önizleme penceresinden yazdırılabilir veya PDF olarak kaydedilebilir.
/// </summary>
public static class FaturaRaporu
{
    private const float SayfaGenisligi = 650f; // rapor birimi: inçin yüzde biri
    private const decimal KdvOrani = 0.20m;    // fiyatlar KDV dahil

    private static readonly Color Lacivert = Renkler.Lacivert;
    private static readonly Color Turkuaz = Renkler.TurkuazKoyu;
    private static readonly Color Soluk = Renkler.YaziSoluk;
    private static readonly Color Cizgi = Renkler.Kenar;

    public static string FaturaNo(Satis satis) => $"YNG-{satis.OlusturmaTarihi:yyyy}-{satis.Id:D5}";

    /// <summary>Satıştan rapor nesnesini oluşturur.</summary>
    public static XtraReport Olustur(Satis satis)
    {
        var rapor = new XtraReport
        {
            DisplayName = $"Fatura {FaturaNo(satis)}",
            Font = Yazi(9f)
        };

        var govde = new DetailBand();
        float y = 0;

        // ---- Başlık: mağaza + FATURA ----
        govde.Controls.Add(Etiket("YONGA", 0, y, 300, 30, Yazi(20f, true), Lacivert));
        govde.Controls.Add(Etiket("FATURA", 350, y, 300, 30, Yazi(20f, true), Turkuaz, TextAlignment.TopRight));
        y += 32;
        govde.Controls.Add(Etiket("Bilgisayar Donanım Mağazası", 0, y, 300, 18, Yazi(8.5f), Soluk));
        govde.Controls.Add(Etiket($"Fatura no: {FaturaNo(satis)}", 350, y, 300, 18, Yazi(9f), Lacivert, TextAlignment.TopRight));
        y += 18;
        govde.Controls.Add(Etiket($"Tarih: {satis.OlusturmaTarihi:dd.MM.yyyy HH:mm}", 350, y, 300, 18, Yazi(9f), Lacivert, TextAlignment.TopRight));
        y += 26;
        govde.Controls.Add(new XRLine { LocationF = new PointF(0, y), SizeF = new SizeF(SayfaGenisligi, 4), ForeColor = Renkler.Turkuaz, LineWidth = 2 });
        y += 14;

        // ---- Müşteri ve satış bilgisi ----
        var musteri = satis.Musteri;
        var perakende = musteri?.PerakendeMi == true;
        govde.Controls.Add(Etiket("MÜŞTERİ", 0, y, 300, 16, Yazi(7.5f, true), Soluk));
        govde.Controls.Add(Etiket("SATIŞ BİLGİSİ", 350, y, 300, 16, Yazi(7.5f, true), Soluk));
        y += 16;
        govde.Controls.Add(Etiket(perakende ? "Perakende müşteri" : musteri?.AdSoyad ?? "-", 0, y, 330, 20, Yazi(11f, true), Lacivert));
        govde.Controls.Add(Etiket($"Satışı yapan: {satis.Kullanici?.AdSoyad ?? "-"}", 350, y, 300, 20, Yazi(9f), Lacivert));
        y += 20;
        if (!perakende && musteri != null)
        {
            govde.Controls.Add(Etiket(Bicim.Telefon(musteri.Telefon), 0, y, 330, 16, Yazi(9f), Soluk));
            y += 16;
            if (!string.IsNullOrWhiteSpace(musteri.Adres))
            {
                govde.Controls.Add(Etiket(musteri.Adres, 0, y, 330, 16, Yazi(9f), Soluk));
                y += 16;
            }
        }
        if (!string.IsNullOrWhiteSpace(satis.Aciklama))
        {
            govde.Controls.Add(Etiket($"Not: {satis.Aciklama}", 0, y, SayfaGenisligi, 16, Yazi(9f), Soluk));
            y += 16;
        }
        y += 14;

        // ---- Ürün tablosu ----
        var tablo = UrunTablosu(satis, y);
        govde.Controls.Add(tablo);
        y += tablo.HeightF + 14;

        // ---- Toplamlar (fiyatlar KDV dahil; matrah ve KDV ayrıştırılır) ----
        var genelToplam = satis.ToplamTutar;
        var matrah = Math.Round(genelToplam / (1 + KdvOrani), 2);
        var kdv = genelToplam - matrah;

        y = ToplamSatiri(govde, y, "Ara toplam (KDV hariç)", Para2(matrah), false);
        y = ToplamSatiri(govde, y, $"KDV (%{KdvOrani * 100:0})", Para2(kdv), false);
        y += 4;
        govde.Controls.Add(new XRLine { LocationF = new PointF(400, y), SizeF = new SizeF(250, 2), ForeColor = Cizgi });
        y += 6;
        y = ToplamSatiri(govde, y, "Genel toplam", Para2(genelToplam), true);
        y += 30;

        // ---- Alt not ----
        govde.Controls.Add(Etiket("Bizi tercih ettiğiniz için teşekkür ederiz. Tüm ürünlerimiz 2 yıl garantilidir.", 0, y, SayfaGenisligi, 18, Yazi(9f), Lacivert));
        y += 20;
        govde.Controls.Add(Etiket("Bu belge NTP dönem projesi kapsamında üretilmiş örnek bir faturadır, resmi belge yerine geçmez.", 0, y, SayfaGenisligi, 16, Yazi(7.5f), Soluk));
        y += 18;

        govde.HeightF = y;
        rapor.Bands.Add(govde);
        return rapor;
    }

    private static XRTable UrunTablosu(Satis satis, float y)
    {
        const float satirYuksekligi = 24f;
        var genislikler = new[] { 90f, 300f, 50f, 100f, 110f };

        var tablo = new XRTable { LocationF = new PointF(0, y), WidthF = SayfaGenisligi };
        tablo.BeginInit();

        tablo.Rows.Add(TabloSatiri(new[] { "Kategori", "Ürün", "Adet", "Birim fiyat", "Tutar" }, genislikler, satirYuksekligi, baslik: true));
        foreach (var detay in satis.Detaylar)
        {
            tablo.Rows.Add(TabloSatiri(new[]
            {
                detay.Urun?.KategoriAdi ?? "",
                detay.Urun?.ToString() ?? $"Ürün #{detay.UrunId}",
                detay.Adet.ToString(),
                Para2(detay.BirimFiyat),
                Para2(detay.AraToplam)
            }, genislikler, satirYuksekligi, baslik: false));
        }

        tablo.HeightF = satirYuksekligi * tablo.Rows.Count;
        tablo.EndInit();
        return tablo;
    }

    private static XRTableRow TabloSatiri(string[] degerler, float[] genislikler, float yukseklik, bool baslik)
    {
        var satir = new XRTableRow { HeightF = yukseklik };
        for (var i = 0; i < degerler.Length; i++)
        {
            var sagaYasli = i >= 2; // adet ve tutarlar sağa yaslı
            satir.Cells.Add(new XRTableCell
            {
                Text = degerler[i],
                WidthF = genislikler[i],
                Font = Yazi(baslik ? 8.5f : 9f, baslik),
                ForeColor = baslik ? Color.White : Lacivert,
                BackColor = baslik ? Lacivert : Color.Transparent,
                Borders = baslik ? BorderSide.None : BorderSide.Bottom,
                BorderColor = Cizgi,
                Padding = new PaddingInfo(6, 6, 0, 0),
                TextAlignment = sagaYasli ? TextAlignment.MiddleRight : TextAlignment.MiddleLeft
            });
        }
        return satir;
    }

    private static float ToplamSatiri(DetailBand govde, float y, string baslik, string deger, bool vurgulu)
    {
        var yukseklik = vurgulu ? 26f : 20f;
        govde.Controls.Add(Etiket(baslik, 400, y, 130, yukseklik, Yazi(vurgulu ? 11f : 9f, vurgulu), vurgulu ? Lacivert : Soluk));
        govde.Controls.Add(Etiket(deger, 530, y, 120, yukseklik, Yazi(vurgulu ? 12f : 9f, vurgulu), Lacivert, TextAlignment.TopRight));
        return y + yukseklik;
    }

    private static XRLabel Etiket(string metin, float x, float y, float genislik, float yukseklik, DXFont font, Color renk,
                                  TextAlignment hiza = TextAlignment.TopLeft) => new()
    {
        Text = metin,
        LocationF = new PointF(x, y),
        SizeF = new SizeF(genislik, yukseklik),
        Font = font,
        ForeColor = renk,
        TextAlignment = hiza,
        Padding = new PaddingInfo(0, 0, 0, 0)
    };

    private static DXFont Yazi(float boyut, bool kalin = false) =>
        new("Segoe UI", boyut, kalin ? DXFontStyle.Bold : DXFontStyle.Regular);

    private static string Para2(decimal tutar) => tutar.ToString("N2", Bicim.Turkce) + " ₺";

    // ------------------------------------------------------------------ Gösterme / kaydetme

    /// <summary>DevExpress'in hazır önizleme penceresini açar (yazdır, PDF'e aktar, yakınlaştır...).</summary>
    public static void Onizle(Satis satis)
    {
        using var rapor = Olustur(satis);
        using var arac = new ReportPrintTool(rapor);
        arac.ShowPreviewDialog();
    }

    /// <summary>Kaydetme penceresiyle PDF dosyası oluşturur ve kaydedilen dosyayı açar.</summary>
    public static void PdfKaydet(Satis satis, IWin32Window sahip)
    {
        using var pencere = new SaveFileDialog
        {
            Title = "Faturayı PDF olarak kaydet",
            Filter = "PDF dosyası (*.pdf)|*.pdf",
            FileName = $"Fatura {FaturaNo(satis)}.pdf"
        };
        if (pencere.ShowDialog(sahip) != DialogResult.OK) return;

        using (var rapor = Olustur(satis))
            rapor.ExportToPdf(pencere.FileName);

        // Kaydedilen PDF varsayılan PDF okuyucuyla açılır
        Process.Start(new ProcessStartInfo(pencere.FileName) { UseShellExecute = true });
    }
}
