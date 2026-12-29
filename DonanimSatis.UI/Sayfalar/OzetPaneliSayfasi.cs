using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DonanimSatis.BLL.Modeller;
using DonanimSatis.BLL.Servisler;
using DonanimSatis.UI.Tema;
using XC = DevExpress.XtraCharts;
using static DonanimSatis.UI.Tema.Olcek;

namespace DonanimSatis.UI.Sayfalar;

/// <summary>
/// Açılış ekranı: Çekirdek Zekâ karşılama kartı, dört sayı kutusu, satış trendi,
/// kategori dağılımı, son yorumlar, sipariş (kritik stok) listesi ve aylık hedef.
/// Tüm sayılar BLL'deki PanelServisi'nden gelir; bu sınıf sadece gösterir.
/// </summary>
public class OzetPaneliSayfasi : SayfaBase
{
    private readonly PanelServisi _panelServisi = new();
    private PanelOzeti _ozet;

    // Çekirdek Zekâ kartı
    private LabelControl _selamlama;
    private LabelControl _oneri;

    // Sayı kutuları
    private KpiKarti _ciroKarti;
    private KpiKarti _stokKarti;
    private KpiKarti _kritikKarti;
    private KpiKarti _puanKarti;

    // Grafikler ve listeler
    private XC.ChartControl _trendGrafigi;
    private XC.ChartControl _kategoriGrafigi;
    private CheckButton _haftaButonu;
    private Panel _yorumListesi;
    private GridControl _siparisTablosu;
    private GridView _siparisGorunumu;

    // Aylık hedef
    private LabelControl _hedefYuzde;
    private ProgressBarControl _hedefCubugu;
    private LabelControl _hedefTutar;
    private LabelControl _hedefNot;

    public override string Baslik => "Özet Paneli";

    public OzetPaneliSayfasi()
    {
        var duzen = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
        duzen.RowStyles.Add(new RowStyle(SizeType.Absolute, Px(124)));
        duzen.RowStyles.Add(new RowStyle(SizeType.Absolute, Px(112)));
        duzen.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        duzen.Controls.Add(CekirdekZekaKartiOlustur(), 0, 0);
        duzen.Controls.Add(SayiKutulariOlustur(), 0, 1);
        duzen.Controls.Add(GovdeOlustur(), 0, 2);

        Controls.Add(duzen);
    }

    // ------------------------------------------------------------------ Kurulum

    private Control CekirdekZekaKartiOlustur()
    {
        var kart = new Panel { Dock = DockStyle.Fill, BackColor = Renkler.Lacivert, Margin = new Padding(Px(6)), Padding = new Padding(Px(18), Px(14), Px(18), Px(14)) };

        var amblem = new SvgImageBox
        {
            SvgImage = SvgIkonlar.CekirdekZeka("#2DD4BF", "#0B1220"),
            SizeMode = SvgImageSizeMode.Zoom,
            Dock = DockStyle.Left,
            Width = Px(72),
            BackColor = Renkler.Lacivert
        };

        var butonlar = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            AutoSize = true,
            WrapContents = false,
            Padding = new Padding(0, Px(26), 0, 0),
            BackColor = Renkler.Lacivert
        };
        butonlar.Controls.Add(BannerButonu("+  Yeni satış", SayfaTuru.SanalKasa, true));
        butonlar.Controls.Add(BannerButonu("Sanal kasada sistem topla", SayfaTuru.SanalKasa, false));
        butonlar.Controls.Add(BannerButonu("Ürün karşılaştır", SayfaTuru.Karsilastir, false));

        var metinler = new Panel { Dock = DockStyle.Fill, Padding = new Padding(Px(16), Px(4), Px(12), 0), BackColor = Renkler.Lacivert };

        var etiket = new LabelControl { Text = "ÇEKİRDEK ZEKÂ DİYOR Kİ", Dock = DockStyle.Top, AutoSizeMode = LabelAutoSizeMode.Vertical };
        etiket.Appearance.Font = Fontlar.KucukKalin;
        etiket.Appearance.ForeColor = Renkler.Turkuaz;

        _selamlama = new LabelControl { Dock = DockStyle.Top, AutoSizeMode = LabelAutoSizeMode.Vertical, Padding = new Padding(0, Px(4), 0, Px(2)) };
        _selamlama.Appearance.Font = new Font("Segoe UI Semibold", 14f);
        _selamlama.Appearance.ForeColor = Color.White;

        _oneri = new LabelControl { Dock = DockStyle.Top, AutoSizeMode = LabelAutoSizeMode.Vertical };
        _oneri.Appearance.Font = Fontlar.Normal;
        _oneri.Appearance.ForeColor = Renkler.MenuYazi;
        _oneri.Appearance.TextOptions.WordWrap = WordWrap.Wrap;

        // Dock=Top kontroller ters sırayla eklenir (sonra eklenen en üstte durur)
        metinler.Controls.Add(_oneri);
        metinler.Controls.Add(_selamlama);
        metinler.Controls.Add(etiket);

        kart.Controls.Add(metinler);
        kart.Controls.Add(butonlar);
        kart.Controls.Add(amblem);
        return kart;
    }

    private SimpleButton BannerButonu(string metin, SayfaTuru hedef, bool birincil)
    {
        var buton = new SimpleButton
        {
            Text = metin,
            Height = Px(36),
            Width = TextRenderer.MeasureText(metin, Fontlar.Kalin).Width + Px(36),
            Margin = new Padding(Px(8), 0, 0, 0),
            Cursor = Cursors.Hand
        };
        buton.Appearance.Font = Fontlar.Kalin;
        buton.Appearance.BackColor = birincil ? Renkler.Turkuaz : Renkler.LacivertAcik;
        buton.Appearance.ForeColor = birincil ? Renkler.Lacivert : Color.White;
        buton.Click += (_, _) => SayfaAc(hedef);
        return buton;
    }

    private Control SayiKutulariOlustur()
    {
        var satir = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1, Margin = Padding.Empty };
        for (var i = 0; i < 4; i++)
            satir.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));

        _ciroKarti = new KpiKarti("Bu ay ciro", Renkler.Turkuaz);
        _stokKarti = new KpiKarti("Stoktaki parça", Renkler.Mavi);
        _kritikKarti = new KpiKarti("Kritik stok", Renkler.Kirmizi);
        _puanKarti = new KpiKarti("Müşteri memnuniyeti", Renkler.Turuncu);

        satir.Controls.Add(_ciroKarti, 0, 0);
        satir.Controls.Add(_stokKarti, 1, 0);
        satir.Controls.Add(_kritikKarti, 2, 0);
        satir.Controls.Add(_puanKarti, 3, 0);
        return satir;
    }

    private Control GovdeOlustur()
    {
        var govde = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 2, Margin = Padding.Empty };
        govde.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36));
        govde.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));
        govde.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
        govde.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
        govde.RowStyles.Add(new RowStyle(SizeType.Percent, 45));

        var trend = TrendKartiOlustur();
        govde.Controls.Add(trend, 0, 0);
        govde.SetColumnSpan(trend, 2);
        govde.Controls.Add(KategoriKartiOlustur(), 2, 0);
        govde.Controls.Add(YorumKartiOlustur(), 0, 1);
        govde.Controls.Add(SiparisKartiOlustur(), 1, 1);
        govde.Controls.Add(HedefKartiOlustur(), 2, 1);
        return govde;
    }

    private Kart TrendKartiOlustur()
    {
        var kart = new Kart("Satış trendi", "günlük ciro");

        _haftaButonu = new CheckButton { Text = "Hafta", GroupIndex = 1, Checked = true, Size = new Size(Px(64), Px(26)) };
        var ayButonu = new CheckButton { Text = "Ay", GroupIndex = 1, Size = new Size(Px(64), Px(26)) };
        _haftaButonu.CheckedChanged += (_, _) => TrendiCiz();
        kart.BaslikSagi.Controls.Add(_haftaButonu);
        kart.BaslikSagi.Controls.Add(ayButonu);

        _trendGrafigi = YeniGrafik();
        _trendGrafigi.Legend.Visibility = DefaultBoolean.False;
        kart.Icerik.Controls.Add(_trendGrafigi);
        return kart;
    }

    private Kart KategoriKartiOlustur()
    {
        var kart = new Kart("Kategoriler", "stoktaki adet");

        _kategoriGrafigi = YeniGrafik();
        _kategoriGrafigi.Legend.Visibility = DefaultBoolean.True;
        // Açıklama grafiğin dışında, altta dursun (üstüne binmesin)
        _kategoriGrafigi.Legend.AlignmentHorizontal = XC.LegendAlignmentHorizontal.Center;
        _kategoriGrafigi.Legend.AlignmentVertical = XC.LegendAlignmentVertical.BottomOutside;
        _kategoriGrafigi.Legend.Direction = XC.LegendDirection.LeftToRight;
        _kategoriGrafigi.Legend.BackColor = Renkler.Kart;
        _kategoriGrafigi.Legend.Border.Visibility = DefaultBoolean.False;
        kart.Icerik.Controls.Add(_kategoriGrafigi);
        return kart;
    }

    private Kart YorumKartiOlustur()
    {
        var kart = new Kart("Son yorumlar");

        var analizeGit = new HyperlinkLabelControl { Text = "Analize git", Padding = new Padding(0, Px(6), Px(6), 0), Cursor = Cursors.Hand };
        analizeGit.HyperlinkClick += (_, _) => SayfaAc(SayfaTuru.YorumAnalizi);
        kart.BaslikSagi.Controls.Add(analizeGit);

        _yorumListesi = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Renkler.Kart };
        kart.Icerik.Controls.Add(_yorumListesi);
        return kart;
    }

    private Kart SiparisKartiOlustur()
    {
        var kart = new Kart("Sipariş listesi", "kritik stok");

        _siparisTablosu = new GridControl { Dock = DockStyle.Fill };
        _siparisGorunumu = new GridView(_siparisTablosu);
        _siparisTablosu.MainView = _siparisGorunumu;

        _siparisGorunumu.OptionsView.ShowGroupPanel = false;
        _siparisGorunumu.OptionsView.ShowIndicator = false;
        _siparisGorunumu.OptionsView.ShowVerticalLines = DefaultBoolean.False;
        _siparisGorunumu.OptionsBehavior.Editable = false;
        _siparisGorunumu.OptionsSelection.EnableAppearanceFocusedCell = false;
        _siparisGorunumu.OptionsSelection.EnableAppearanceFocusedRow = false;
        _siparisGorunumu.OptionsCustomization.AllowFilter = false;
        _siparisGorunumu.FocusRectStyle = DrawFocusRectStyle.None;

        _siparisGorunumu.Columns.AddVisible(nameof(KritikStok.Urun), "Ürün");
        var kategori = _siparisGorunumu.Columns.AddVisible(nameof(KritikStok.Kategori), "Kategori");
        kategori.Width = 80;
        var stok = _siparisGorunumu.Columns.AddVisible(nameof(KritikStok.Stok), "Stok");
        stok.Width = 44;
        stok.AppearanceCell.TextOptions.HAlignment = HorzAlignment.Center;
        stok.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Center;

        // Tükenen ürün kırmızı, azalan ürün turuncu yazılır
        _siparisGorunumu.RowCellStyle += (_, e) =>
        {
            if (e.Column.FieldName != nameof(KritikStok.Stok) || e.CellValue is not int adet) return;
            e.Appearance.ForeColor = adet == 0 ? Renkler.Kirmizi : Renkler.TuruncuKoyu;
            e.Appearance.Font = Fontlar.Kalin;
        };

        kart.Icerik.Controls.Add(_siparisTablosu);
        return kart;
    }

    private Kart HedefKartiOlustur()
    {
        var kart = new Kart("Aylık hedef");

        _hedefYuzde = new LabelControl { Dock = DockStyle.Top, AutoSizeMode = LabelAutoSizeMode.Vertical };
        _hedefYuzde.Appearance.Font = Fontlar.Dev;
        _hedefYuzde.Appearance.ForeColor = Renkler.TurkuazKoyu;

        _hedefCubugu = new ProgressBarControl { Dock = DockStyle.Top, Height = Px(16) };
        _hedefCubugu.Properties.Maximum = 100;
        _hedefCubugu.Properties.ShowTitle = false;
        _hedefCubugu.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
        _hedefCubugu.Properties.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
        _hedefCubugu.Properties.ProgressViewStyle = DevExpress.XtraEditors.Controls.ProgressViewStyle.Solid; // kesik kesik değil, düz
        _hedefCubugu.Properties.StartColor = Renkler.Turkuaz;
        _hedefCubugu.Properties.EndColor = Renkler.TurkuazKoyu;

        _hedefTutar = new LabelControl { Dock = DockStyle.Top, AutoSizeMode = LabelAutoSizeMode.Vertical, Padding = new Padding(0, Px(8), 0, Px(6)) };
        _hedefTutar.Appearance.Font = Fontlar.Kalin;
        _hedefTutar.Appearance.ForeColor = Renkler.Yazi;

        _hedefNot = new LabelControl { Dock = DockStyle.Top, AutoSizeMode = LabelAutoSizeMode.Vertical };
        _hedefNot.Appearance.Font = Fontlar.Kucuk;
        _hedefNot.Appearance.ForeColor = Renkler.YaziSoluk;
        _hedefNot.Appearance.TextOptions.WordWrap = WordWrap.Wrap;

        kart.Icerik.Controls.Add(_hedefNot);
        kart.Icerik.Controls.Add(_hedefTutar);
        kart.Icerik.Controls.Add(_hedefCubugu);
        kart.Icerik.Controls.Add(_hedefYuzde);
        return kart;
    }

    private static XC.ChartControl YeniGrafik()
    {
        var grafik = new XC.ChartControl { Dock = DockStyle.Fill, BackColor = Renkler.Kart };
        grafik.BorderOptions.Visibility = DefaultBoolean.False;
        grafik.ToolTipEnabled = DefaultBoolean.True;
        return grafik;
    }

    // ------------------------------------------------------------------ Veri

    public override void Yenile()
    {
        try
        {
            _ozet = _panelServisi.OzetGetir();
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex, "Özet paneli yüklenemedi");
            return;
        }

        _selamlama.Text = _ozet.Selamlama;
        _oneri.Text = "Çekirdek Zekâ: " + _ozet.Oneri;

        _ciroKarti.Ayarla(Bicim.Para(_ozet.BuAyCiro), $"{_ozet.BuAySatisSayisi} satış · bugün {Bicim.Para(_ozet.BugunCiro)}");
        _stokKarti.Ayarla(Bicim.Sayi(_ozet.StoktakiParca), $"{_ozet.KategoriStoklari.Count} kategoride");

        var tukenen = _ozet.KritikStoklar.Count(k => k.Stok == 0);
        _kritikKarti.Ayarla($"{_ozet.KritikStoklar.Count} ürün",
            tukenen > 0 ? $"{tukenen} ürün tükendi" : $"stok ≤ {PanelServisi.KritikStokEsigi}",
            tukenen > 0 ? Renkler.Kirmizi : null);

        _puanKarti.Ayarla($"{Bicim.Puan(_ozet.OrtalamaPuan)} / 5", $"{_ozet.YorumSayisi} yorumdan");

        TrendiCiz();
        KategorileriCiz();
        YorumlariDoldur();

        _siparisTablosu.DataSource = _ozet.KritikStoklar;

        _hedefYuzde.Text = $"%{_ozet.HedefYuzdesi}";
        _hedefCubugu.Position = _ozet.HedefYuzdesi;
        _hedefTutar.Text = $"{Bicim.Para(_ozet.BuAyCiro)} / {Bicim.Para(_ozet.AylikHedef)}";
        _hedefNot.Text = _ozet.GunlukGereken > 0
            ? $"Hedefe ulaşmak için ay sonuna kadar günde ortalama {Bicim.Para(_ozet.GunlukGereken)} satış yeterli."
            : "Bu ayın hedefine ulaşıldı. Tebrikler!";
    }

    private void TrendiCiz()
    {
        if (_ozet == null) return;

        var gunSayisi = _haftaButonu.Checked ? 7 : 30;
        var seri = new XC.Series("Ciro", XC.ViewType.Bar) { ArgumentScaleType = XC.ScaleType.Qualitative };
        foreach (var gun in _ozet.GunlukCirolar.TakeLast(gunSayisi))
            seri.Points.Add(new XC.SeriesPoint(gun.Gun.ToString("dd.MM"), (double)gun.Tutar));

        seri.LabelsVisibility = DefaultBoolean.False;
        seri.ToolTipPointPattern = "{A}: {V:N0} ₺";
        if (seri.View is XC.BarSeriesView cubuk)
        {
            cubuk.Color = Renkler.Turkuaz;
            cubuk.BarWidth = 0.6;
            cubuk.FillStyle.FillMode = XC.FillMode.Solid;
        }

        _trendGrafigi.Series.Clear();
        _trendGrafigi.Series.Add(seri);

        if (_trendGrafigi.Diagram is XC.XYDiagram diyagram)
        {
            diyagram.DefaultPane.BackColor = Renkler.Kart;
            diyagram.AxisY.Label.TextPattern = "{V:N0}";
            diyagram.AxisY.GridLines.Color = Renkler.Kenar;
            diyagram.AxisX.Label.TextColor = Renkler.YaziSoluk;
            diyagram.AxisY.Label.TextColor = Renkler.YaziSoluk;
        }
    }

    private void KategorileriCiz()
    {
        var seri = new XC.Series("Stok", XC.ViewType.Doughnut);
        foreach (var kategori in _ozet.KategoriStoklari)
        {
            var nokta = new XC.SeriesPoint(kategori.Kategori, kategori.Adet) { Color = Renkler.KategoriRengi(kategori.Kategori) };
            seri.Points.Add(nokta);
        }

        seri.LabelsVisibility = DefaultBoolean.False;
        seri.LegendTextPattern = "{A} · {V}";
        seri.ToolTipPointPattern = "{A}: {V} adet";
        if (seri.View is XC.DoughnutSeriesView halka)
            halka.HoleRadiusPercent = 58;

        _kategoriGrafigi.Series.Clear();
        _kategoriGrafigi.Series.Add(seri);
    }

    private void YorumlariDoldur()
    {
        _yorumListesi.SuspendLayout();
        _yorumListesi.Controls.Clear();

        // Dock=Top ile eklenenler ters sırada görünür; en yeniyi en üste almak için tersten ekliyoruz
        foreach (var yorum in Enumerable.Reverse(_ozet.SonYorumlar))
        {
            var satir = new Panel { Dock = DockStyle.Top, Height = Px(62), BackColor = Renkler.Kart, Padding = new Padding(0, Px(4), 0, Px(4)) };

            var baslik = new LabelControl
            {
                Text = $"<b>{yorum.Urun?.ToString().Trim()}</b>   <color=#F59E0B>{Bicim.Yildiz(yorum.Puan)}</color>",
                AllowHtmlString = true,
                Dock = DockStyle.Top,
                AutoSizeMode = LabelAutoSizeMode.Vertical
            };
            baslik.Appearance.Font = Fontlar.Normal;
            baslik.Appearance.ForeColor = Renkler.Yazi;

            var metin = new LabelControl
            {
                Text = $"{yorum.Metin}  — {yorum.Musteri?.AdSoyad}",
                Dock = DockStyle.Top,
                AutoSizeMode = LabelAutoSizeMode.Vertical
            };
            metin.Appearance.Font = Fontlar.Kucuk;
            metin.Appearance.ForeColor = Renkler.YaziSoluk;
            metin.Appearance.TextOptions.WordWrap = WordWrap.Wrap;

            satir.Controls.Add(metin);
            satir.Controls.Add(baslik);
            _yorumListesi.Controls.Add(satir);
        }

        _yorumListesi.ResumeLayout();
    }
}
