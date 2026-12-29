using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DonanimSatis.BLL.Servisler;
using DonanimSatis.Entities.Concrete;
using DonanimSatis.UI.Tema;
using XC = DevExpress.XtraCharts;
using static DonanimSatis.UI.Tema.Olcek;

namespace DonanimSatis.UI.Sayfalar;

/// <summary>Yorum tablosunun bir satırı; Duygu ve Konu yapay zeka analizinden sonra dolar.</summary>
public class YorumSatiri
{
    public YorumSatiri(Yorum yorum, YorumEtiketi etiket)
    {
        Yorum = yorum;
        Tarih = yorum.OlusturmaTarihi;
        Urun = yorum.Urun?.ToString();
        Musteri = yorum.Musteri?.AdSoyad;
        Puan = Bicim.Yildiz(yorum.Puan);
        Metin = yorum.Metin;
        DuyguDegeri = etiket?.Duygu;
        Duygu = etiket == null ? "—" : etiket.Duygu switch
        {
            BLL.Servisler.Duygu.Olumlu => "Olumlu",
            BLL.Servisler.Duygu.Olumsuz => "Olumsuz",
            _ => "Nötr"
        };
        Konu = etiket?.Konu ?? "";
    }

    public Yorum Yorum { get; }
    public DateTime Tarih { get; }
    public string Urun { get; }
    public string Musteri { get; }
    public string Puan { get; }
    public string Metin { get; }
    public string Duygu { get; }
    public string Konu { get; }
    public Duygu? DuyguDegeri { get; }
}

/// <summary>
/// Yorum analizi: tüm müşteri yorumları (GridControl), Çekirdek Zekâ ile duygu analizi
/// (Olumlu / Nötr / Olumsuz + konu), dağılım grafiği, artılar, eksiler ve özet. Yorum ekleme / silme de buradan.
/// </summary>
public class YorumAnaliziSayfasi : SayfaBase
{
    private readonly YorumServisi _yorumServisi = new();
    private readonly CekirdekZekaServisi _zeka = new();

    private List<Yorum> _yorumlar = new();
    private YorumAnalizi _analiz; // uygulama açık kaldığı sürece saklanır

    private KpiKarti _toplamKarti;
    private KpiKarti _puanKarti;
    private KpiKarti _olumluKarti;
    private KpiKarti _konuKarti;
    private GridControl _tablo;
    private GridView _gorunum;
    private SimpleButton _analizButonu;
    private XC.ChartControl _grafik;
    private LabelControl _ozet;

    public override string Baslik => "Yorum Analizi";

    public YorumAnaliziSayfasi()
    {
        var duzen = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        duzen.RowStyles.Add(new RowStyle(SizeType.Absolute, Px(112)));
        duzen.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var kpi = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, Margin = Padding.Empty };
        for (var i = 0; i < 4; i++) kpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        _toplamKarti = new KpiKarti("Toplam yorum", Renkler.Mavi);
        _puanKarti = new KpiKarti("Ortalama puan", Renkler.Turuncu);
        _olumluKarti = new KpiKarti("Olumlu yorum oranı", Renkler.Yesil);
        _konuKarti = new KpiKarti("En çok konuşulan", Renkler.Mor);
        kpi.Controls.Add(_toplamKarti, 0, 0);
        kpi.Controls.Add(_puanKarti, 1, 0);
        kpi.Controls.Add(_olumluKarti, 2, 0);
        kpi.Controls.Add(_konuKarti, 3, 0);

        var govde = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Margin = Padding.Empty };
        govde.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        govde.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Px(400)));
        govde.Controls.Add(TabloOlustur(), 0, 0);
        govde.Controls.Add(AnalizOlustur(), 1, 0);

        duzen.Controls.Add(kpi, 0, 0);
        duzen.Controls.Add(govde, 0, 1);
        Controls.Add(duzen);
        Controls.Add(UstSeritOlustur());
    }

    private Control UstSeritOlustur()
    {
        var serit = new Panel { Dock = DockStyle.Top, Height = Px(54), Padding = new Padding(Px(6), Px(4), Px(6), 0) };
        var baslik = new LabelControl { Text = "Yorum Analizi", Location = new Point(Px(6), Px(6)) };
        baslik.Appearance.Font = Fontlar.SayfaBaslik;
        baslik.Appearance.ForeColor = Renkler.Yazi;

        var ekle = new SimpleButton { Text = "+  Yorum ekle", Size = new Size(Px(130), Px(34)), Anchor = AnchorStyles.Top | AnchorStyles.Right, Cursor = Cursors.Hand };
        ekle.Appearance.Font = Fontlar.Kalin;
        ekle.Appearance.BackColor = Renkler.Mavi;
        ekle.Appearance.ForeColor = Color.White;
        ekle.Click += (_, _) =>
        {
            using var form = new YorumForm();
            if (form.ShowDialog(FindForm()) == DialogResult.OK) Yenile();
        };

        var sil = new SimpleButton { Text = "Seçili yorumu sil", Size = new Size(Px(140), Px(34)), Anchor = AnchorStyles.Top | AnchorStyles.Right, Cursor = Cursors.Hand, Visible = Oturum.AdminMi };
        sil.Appearance.ForeColor = Renkler.Kirmizi;
        sil.Click += (_, _) => Sil();

        serit.Controls.AddRange(new Control[] { baslik, ekle, sil });
        serit.Resize += (_, _) =>
        {
            ekle.Location = new Point(serit.Width - ekle.Width - Px(6), Px(8));
            sil.Location = new Point(ekle.Left - sil.Width - Px(8), Px(8));
        };
        return serit;
    }

    private Control TabloOlustur()
    {
        var kart = new Kart("Müşteri yorumları");

        _tablo = new GridControl { Dock = DockStyle.Fill };
        _gorunum = new GridView(_tablo);
        _tablo.MainView = _gorunum;

        _gorunum.OptionsBehavior.Editable = false;
        _gorunum.OptionsView.ShowGroupPanel = false;
        _gorunum.OptionsView.ShowIndicator = false;
        _gorunum.OptionsView.RowAutoHeight = true; // uzun yorumlar birkaç satıra sığsın
        _gorunum.OptionsFind.AlwaysVisible = true;
        _gorunum.OptionsFind.ShowFindButton = false;
        _gorunum.OptionsFind.FindNullPrompt = "Ürün, müşteri veya yorum ara...";
        _gorunum.OptionsSelection.EnableAppearanceFocusedCell = false;

        var tarih = _gorunum.Columns.AddVisible(nameof(YorumSatiri.Tarih), "Tarih");
        tarih.Width = 80;
        tarih.DisplayFormat.FormatType = FormatType.DateTime;
        tarih.DisplayFormat.FormatString = "dd.MM.yyyy";
        _gorunum.Columns.AddVisible(nameof(YorumSatiri.Urun), "Ürün").Width = 170;
        _gorunum.Columns.AddVisible(nameof(YorumSatiri.Musteri), "Müşteri").Width = 110;
        var puan = _gorunum.Columns.AddVisible(nameof(YorumSatiri.Puan), "Puan");
        puan.Width = 80;
        puan.AppearanceCell.ForeColor = Renkler.Turuncu;
        var metin = _gorunum.Columns.AddVisible(nameof(YorumSatiri.Metin), "Yorum");
        metin.Width = 280;
        var cokSatirli = new DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit { WordWrap = true };
        _tablo.RepositoryItems.Add(cokSatirli);
        metin.ColumnEdit = cokSatirli;
        _gorunum.Columns.AddVisible(nameof(YorumSatiri.Duygu), "Duygu (YZ)").Width = 80;
        _gorunum.Columns.AddVisible(nameof(YorumSatiri.Konu), "Konu (YZ)").Width = 90;

        // Duygu sütunu rengi: olumlu yeşil, olumsuz kırmızı, nötr gri
        _gorunum.RowCellStyle += (_, e) =>
        {
            if (e.Column.FieldName != nameof(YorumSatiri.Duygu)) return;
            if (_gorunum.GetRow(e.RowHandle) is not YorumSatiri satir || satir.DuyguDegeri == null) return;
            e.Appearance.ForeColor = satir.DuyguDegeri switch
            {
                Duygu.Olumlu => Renkler.YesilKoyu,
                Duygu.Olumsuz => Renkler.Kirmizi,
                _ => Renkler.YaziSoluk
            };
            e.Appearance.Font = Fontlar.Kalin;
        };

        kart.Icerik.Controls.Add(_tablo);
        return kart;
    }

    private Control AnalizOlustur()
    {
        var kart = new Kart("Çekirdek Zekâ analizi");

        _analizButonu = new SimpleButton { Text = "Yorumları analiz et", Dock = DockStyle.Top, Height = Px(38), Cursor = Cursors.Hand };
        _analizButonu.Appearance.Font = Fontlar.Kalin;
        _analizButonu.Appearance.BackColor = Renkler.Turkuaz;
        _analizButonu.Appearance.ForeColor = Renkler.Lacivert;
        _analizButonu.Click += async (_, _) => await AnalizEtAsync();

        _grafik = new XC.ChartControl { Dock = DockStyle.Top, Height = Px(210), BackColor = Renkler.Kart };
        _grafik.BorderOptions.Visibility = DefaultBoolean.False;
        _grafik.Legend.Visibility = DefaultBoolean.True;
        _grafik.Legend.AlignmentHorizontal = XC.LegendAlignmentHorizontal.Center;
        _grafik.Legend.AlignmentVertical = XC.LegendAlignmentVertical.BottomOutside;
        _grafik.Legend.Direction = XC.LegendDirection.LeftToRight;
        _grafik.Legend.BackColor = Renkler.Kart;
        _grafik.Legend.Border.Visibility = DefaultBoolean.False;
        _grafik.Visible = false;

        _ozet = new LabelControl
        {
            Dock = DockStyle.Fill,
            AutoSizeMode = LabelAutoSizeMode.None,
            AllowHtmlString = true,
            Padding = new Padding(0, Px(10), 0, 0),
            Text = "<color=#6B7280>Butona basınca Çekirdek Zekâ her yorumun duygusunu (olumlu / nötr / olumsuz) ve konusunu belirler, " +
                   "tüm yorumlardan artıları, eksikleri ve kısa bir özet çıkarır.</color>"
        };
        _ozet.Appearance.Font = Fontlar.Normal;
        _ozet.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
        _ozet.Appearance.TextOptions.VAlignment = VertAlignment.Top;

        kart.Icerik.Controls.Add(_ozet);
        kart.Icerik.Controls.Add(_grafik);
        kart.Icerik.Controls.Add(_analizButonu);
        return kart;
    }

    // ------------------------------------------------------------------ Veri

    public override void Yenile()
    {
        try
        {
            _yorumlar = _yorumServisi.Listele();
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex, "Yorumlar yüklenemedi");
            return;
        }

        TabloyuDoldur();
        _toplamKarti.Ayarla(_yorumlar.Count.ToString(), $"{_yorumlar.Select(y => y.UrunId).Distinct().Count()} farklı üründe");
        var ortalama = _yorumlar.Count == 0 ? 0 : _yorumlar.Average(y => y.Puan);
        _puanKarti.Ayarla($"{Bicim.Puan(ortalama)} / 5", Bicim.Yildiz((int)Math.Round(ortalama)));
        AnalizKartlariniDoldur();
    }

    private void TabloyuDoldur()
    {
        var etiketler = _analiz?.Etiketler.ToDictionary(e => e.YorumId) ?? new Dictionary<int, YorumEtiketi>();
        _tablo.DataSource = _yorumlar.Select(y => new YorumSatiri(y, etiketler.GetValueOrDefault(y.Id))).ToList();
    }

    private void AnalizKartlariniDoldur()
    {
        if (_analiz == null || _analiz.Etiketler.Count == 0)
        {
            _olumluKarti.Ayarla("—", "analiz için butona bas");
            _konuKarti.Ayarla("—", "analiz için butona bas");
            return;
        }

        var olumlu = _analiz.Etiketler.Count(e => e.Duygu == Duygu.Olumlu);
        var oran = (int)Math.Round(100.0 * olumlu / _analiz.Etiketler.Count);
        _olumluKarti.Ayarla($"%{oran}", $"{olumlu} / {_analiz.Etiketler.Count} yorum olumlu");

        var enCok = _analiz.Etiketler.Where(e => !string.IsNullOrWhiteSpace(e.Konu))
                                     .GroupBy(e => e.Konu, StringComparer.CurrentCultureIgnoreCase)
                                     .OrderByDescending(g => g.Count())
                                     .FirstOrDefault();
        _konuKarti.Ayarla(enCok?.Key ?? "—", enCok == null ? "" : $"{enCok.Count()} yorumda geçiyor");
    }

    private async Task AnalizEtAsync()
    {
        _analizButonu.Enabled = false;
        _analizButonu.Text = "Çekirdek Zekâ okuyor…";
        try
        {
            _analiz = await _zeka.YorumlariAnalizEtAsync(_yorumlar);
            TabloyuDoldur();
            AnalizKartlariniDoldur();
            GrafigiCiz();
            _ozet.Text = OzetMetni(_analiz);
        }
        catch (Exception ex)
        {
            _ozet.Text = $"<color=#E11D48>⚠ {ex.Message}</color>";
        }
        finally
        {
            _analizButonu.Enabled = true;
            _analizButonu.Text = "Yeniden analiz et";
        }
    }

    private void GrafigiCiz()
    {
        var seri = new XC.Series("Duygu", XC.ViewType.Doughnut);
        void Ekle(string ad, Duygu duygu, Color renk)
        {
            var adet = _analiz.Etiketler.Count(e => e.Duygu == duygu);
            if (adet > 0) seri.Points.Add(new XC.SeriesPoint(ad, adet) { Color = renk });
        }
        Ekle("Olumlu", Duygu.Olumlu, Renkler.Yesil);
        Ekle("Nötr", Duygu.Notr, ColorTranslator.FromHtml("#94A3B8"));
        Ekle("Olumsuz", Duygu.Olumsuz, Renkler.Kirmizi);

        seri.LabelsVisibility = DefaultBoolean.False;
        seri.LegendTextPattern = "{A} · {V}";
        if (seri.View is XC.DoughnutSeriesView halka) halka.HoleRadiusPercent = 58;

        _grafik.Series.Clear();
        _grafik.Series.Add(seri);
        _grafik.Visible = true;
    }

    private static string OzetMetni(YorumAnalizi analiz)
    {
        string Liste(IEnumerable<string> maddeler, string isaret, string renk) =>
            string.Join("\n", maddeler.Select(m => $"<color={renk}>{isaret}</color> {m}"));

        return $"<b>Özet</b>\n{analiz.Ozet}" +
               (analiz.Artilar.Count > 0 ? $"\n\n<b>Artılar</b>\n{Liste(analiz.Artilar, "+", "#047857")}" : "") +
               (analiz.Eksiler.Count > 0 ? $"\n\n<b>Eksiler</b>\n{Liste(analiz.Eksiler, "−", "#E11D48")}" : "");
    }

    private void Sil()
    {
        if (_gorunum.GetFocusedRow() is not YorumSatiri satir) return;
        if (!Mesaj.Onay($"{satir.Musteri} kullanıcısının \"{satir.Urun}\" yorumu silinsin mi?", "Yorumu sil")) return;
        try
        {
            _yorumServisi.Sil(satir.Yorum.Id);
            Yenile();
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
    }
}
