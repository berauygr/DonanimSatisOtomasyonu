using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DonanimSatis.BLL.Servisler;
using DonanimSatis.Entities.Concrete;
using DonanimSatis.UI.Raporlar;
using DonanimSatis.UI.Tema;
using static DonanimSatis.UI.Tema.Olcek;

namespace DonanimSatis.UI.Sayfalar;

/// <summary>Satış tablosunun bir satırı.</summary>
public class SatisSatiri
{
    public SatisSatiri(Satis satis)
    {
        Satis = satis;
        FaturaNo = FaturaRaporu.FaturaNo(satis);
        Tarih = satis.OlusturmaTarihi;
        Musteri = satis.Musteri?.PerakendeMi == true ? "Perakende" : satis.Musteri?.AdSoyad;
        Personel = satis.Kullanici?.AdSoyad;
        ParcaSayisi = satis.Detaylar.Sum(d => d.Adet);
        Toplam = satis.ToplamTutar;
        Aciklama = satis.Aciklama;
    }

    public Satis Satis { get; }
    public string FaturaNo { get; }
    public DateTime Tarih { get; }
    public string Musteri { get; }
    public string Personel { get; }
    public int ParcaSayisi { get; }
    public decimal Toplam { get; }
    public string Aciklama { get; }
}

/// <summary>
/// Satış geçmişi: arama, tarihe göre gruplama ve toplamlı satış tablosu (GridControl),
/// sağda seçili satışın kalemleri, fatura önizleme ve PDF kaydetme (XtraReports).
/// </summary>
public class SatisGecmisiSayfasi : SayfaBase
{
    private readonly SatisServisi _satisServisi = new();

    private GridControl _tablo;
    private GridView _gorunum;
    private LabelControl _baslik;
    private LabelControl _bilgi;
    private LabelControl _kalemler;
    private LabelControl _toplam;
    private SimpleButton _onizle;
    private SimpleButton _pdf;

    public override string Baslik => "Satış Geçmişi";

    public SatisGecmisiSayfasi()
    {
        var govde = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        govde.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        govde.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Px(380)));
        govde.Controls.Add(TabloOlustur(), 0, 0);
        govde.Controls.Add(DetayOlustur(), 1, 0);
        Controls.Add(govde);

        var baslik = new LabelControl { Text = "Satış Geçmişi", Dock = DockStyle.Top, Padding = new Padding(Px(6), Px(6), 0, Px(10)) };
        baslik.Appearance.Font = Fontlar.SayfaBaslik;
        baslik.Appearance.ForeColor = Renkler.Yazi;
        Controls.Add(baslik);
    }

    private Control TabloOlustur()
    {
        var kart = new Kart("Satışlar", "sütun başlığını gruplamak için yukarı sürükleyebilirsin");

        _tablo = new GridControl { Dock = DockStyle.Fill };
        _gorunum = new GridView(_tablo);
        _tablo.MainView = _gorunum;

        _gorunum.OptionsBehavior.Editable = false;
        _gorunum.OptionsView.ShowIndicator = false;
        _gorunum.OptionsView.ShowFooter = true;
        _gorunum.OptionsView.ShowGroupPanel = true;  // sürükle-bırak ile gruplama (ör. personele göre)
        _gorunum.GroupPanelText = "Gruplamak için bir sütun başlığını buraya sürükleyin";
        _gorunum.OptionsFind.AlwaysVisible = true;
        _gorunum.OptionsFind.ShowFindButton = false;
        _gorunum.OptionsDetail.EnableMasterViewMode = false;
        _gorunum.OptionsFind.FindNullPrompt = "Müşteri, personel veya fatura no ara...";
        _gorunum.OptionsSelection.EnableAppearanceFocusedCell = false;
        _gorunum.RowHeight = 30;

        _gorunum.Columns.AddVisible(nameof(SatisSatiri.FaturaNo), "Fatura no").Width = 120;
        var tarih = _gorunum.Columns.AddVisible(nameof(SatisSatiri.Tarih), "Tarih");
        tarih.Width = 120;
        tarih.DisplayFormat.FormatType = FormatType.DateTime;
        tarih.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
        tarih.SortOrder = ColumnSortOrder.Descending;
        _gorunum.Columns.AddVisible(nameof(SatisSatiri.Musteri), "Müşteri").Width = 140;
        _gorunum.Columns.AddVisible(nameof(SatisSatiri.Personel), "Satışı yapan").Width = 130;
        var parca = _gorunum.Columns.AddVisible(nameof(SatisSatiri.ParcaSayisi), "Parça");
        parca.Width = 60;
        parca.AppearanceCell.TextOptions.HAlignment = HorzAlignment.Center;
        var toplam = _gorunum.Columns.AddVisible(nameof(SatisSatiri.Toplam), "Toplam");
        toplam.Width = 110;
        toplam.DisplayFormat.FormatType = FormatType.Numeric;
        toplam.DisplayFormat.FormatString = "N0";
        toplam.Summary.Add(SummaryItemType.Sum, nameof(SatisSatiri.Toplam), "{0:N0} ₺");
        _gorunum.Columns.AddVisible(nameof(SatisSatiri.Aciklama), "Açıklama").Width = 160;
        _gorunum.Columns[nameof(SatisSatiri.FaturaNo)].Summary.Add(SummaryItemType.Count, nameof(SatisSatiri.FaturaNo), "{0} satış");

        // Gruplanınca her grubun toplamı da görünsün
        _gorunum.GroupSummary.Add(SummaryItemType.Sum, nameof(SatisSatiri.Toplam), toplam, "{0:N0} ₺");

        _gorunum.FocusedRowChanged += (_, _) => DetayiGoster();
        _gorunum.DoubleClick += (_, _) => Onizle();

        kart.Icerik.Controls.Add(_tablo);
        return kart;
    }

    private Control DetayOlustur()
    {
        var kart = new Kart("Satış ayrıntısı");

        _baslik = new LabelControl { Dock = DockStyle.Top, AutoSizeMode = LabelAutoSizeMode.Vertical };
        _baslik.Appearance.Font = new Font("Segoe UI Semibold", 13f);
        _baslik.Appearance.ForeColor = Renkler.Yazi;

        _bilgi = new LabelControl { Dock = DockStyle.Top, AutoSizeMode = LabelAutoSizeMode.Vertical, AllowHtmlString = true, Padding = new Padding(0, Px(4), 0, Px(10)) };
        _bilgi.Appearance.Font = Fontlar.Normal;
        _bilgi.Appearance.TextOptions.WordWrap = WordWrap.Wrap;

        _kalemler = new LabelControl { Dock = DockStyle.Top, AutoSizeMode = LabelAutoSizeMode.Vertical, AllowHtmlString = true };
        _kalemler.Appearance.Font = Fontlar.Normal;
        _kalemler.Appearance.TextOptions.WordWrap = WordWrap.Wrap;

        _toplam = new LabelControl { Dock = DockStyle.Top, AutoSizeMode = LabelAutoSizeMode.Vertical, AllowHtmlString = true, Padding = new Padding(0, Px(12), 0, 0) };
        _toplam.Appearance.Font = new Font("Segoe UI Semibold", 13f);
        _toplam.Appearance.TextOptions.HAlignment = HorzAlignment.Far;

        var butonlar = new TableLayoutPanel { Dock = DockStyle.Bottom, Height = Px(46), ColumnCount = 2, BackColor = Renkler.Kart, Padding = new Padding(0, Px(8), 0, 0) };
        butonlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        butonlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        _onizle = new SimpleButton { Text = "Faturayı önizle", Dock = DockStyle.Fill, Cursor = Cursors.Hand };
        _onizle.Click += (_, _) => Onizle();
        _pdf = new SimpleButton { Text = "PDF olarak kaydet", Dock = DockStyle.Fill, Cursor = Cursors.Hand };
        _pdf.Appearance.Font = Fontlar.Kalin;
        _pdf.Appearance.BackColor = Renkler.Lacivert;
        _pdf.Appearance.ForeColor = Color.White;
        _pdf.Click += (_, _) => PdfKaydet();
        butonlar.Controls.Add(_onizle, 0, 0);
        butonlar.Controls.Add(_pdf, 1, 0);

        kart.Icerik.Controls.Add(_toplam);
        kart.Icerik.Controls.Add(_kalemler);
        kart.Icerik.Controls.Add(_bilgi);
        kart.Icerik.Controls.Add(_baslik);
        kart.Icerik.Controls.Add(butonlar);
        return kart;
    }

    private Satis Secili => (_gorunum.GetFocusedRow() as SatisSatiri)?.Satis;

    public override void Yenile()
    {
        try
        {
            _tablo.DataSource = _satisServisi.Listele().Select(s => new SatisSatiri(s)).ToList();
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex, "Satışlar yüklenemedi");
        }
        DetayiGoster();
    }

    private void DetayiGoster()
    {
        var satis = Secili;
        _onizle.Enabled = _pdf.Enabled = satis != null;
        if (satis == null)
        {
            _baslik.Text = "Bir satış seçin";
            _bilgi.Text = _kalemler.Text = _toplam.Text = "";
            return;
        }

        var musteri = satis.Musteri?.PerakendeMi == true ? "Perakende müşteri" : satis.Musteri?.AdSoyad;
        _baslik.Text = FaturaRaporu.FaturaNo(satis);
        _bilgi.Text = $"<color=#6B7280>{satis.OlusturmaTarihi:dd.MM.yyyy HH:mm}</color>\n" +
                      $"Müşteri: <b>{musteri}</b>\nSatışı yapan: {satis.Kullanici?.AdSoyad}" +
                      (string.IsNullOrWhiteSpace(satis.Aciklama) ? "" : $"\n<color=#6B7280>{satis.Aciklama}</color>");
        _kalemler.Text = string.Join("\n\n", satis.Detaylar.Select(d =>
            $"<color=#6B7280>{d.Urun?.KategoriAdi}</color>\n<b>{d.Urun}</b>\n{d.Adet} × {Bicim.Para(d.BirimFiyat)}"));
        _toplam.Text = $"Toplam: {Bicim.Para(satis.ToplamTutar)}";
    }

    private void Onizle()
    {
        var satis = Secili;
        if (satis == null) return;
        try { FaturaRaporu.Onizle(satis); }
        catch (Exception ex) { Mesaj.Hata(ex, "Fatura açılamadı"); }
    }

    private void PdfKaydet()
    {
        var satis = Secili;
        if (satis == null) return;
        try { FaturaRaporu.PdfKaydet(satis, FindForm()); }
        catch (Exception ex) { Mesaj.Hata(ex, "PDF oluşturulamadı"); }
    }
}
