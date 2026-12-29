using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DonanimSatis.BLL.Servisler;
using DonanimSatis.Entities.Concrete;
using DonanimSatis.UI.Tema;
using static DonanimSatis.UI.Tema.Olcek;

namespace DonanimSatis.UI.Sayfalar;

/// <summary>Müşteri tablosunun bir satırı (müşteri + alışveriş istatistikleri).</summary>
public class MusteriSatiri
{
    public MusteriSatiri(Musteri musteri, List<Satis> satislari)
    {
        Musteri = musteri;
        Satislar = satislari;
        AdSoyad = musteri.AdSoyad;
        Telefon = Bicim.Telefon(musteri.Telefon);
        Eposta = musteri.Eposta;
        Adres = musteri.Adres;
        SatisSayisi = satislari.Count;
        ToplamHarcama = satislari.Sum(s => s.ToplamTutar);
        SonAlisveris = satislari.Count == 0 ? null : satislari.Max(s => s.OlusturmaTarihi);
    }

    public Musteri Musteri { get; }
    public List<Satis> Satislar { get; }
    public string AdSoyad { get; }
    public string Telefon { get; }
    public string Eposta { get; }
    public string Adres { get; }
    public int SatisSayisi { get; }
    public decimal ToplamHarcama { get; }
    public DateTime? SonAlisveris { get; }
}

/// <summary>
/// Müşteriler: solda arama ve toplamlı müşteri tablosu (GridControl), sağda seçili müşterinin
/// özeti, aldığı ürünler ve Çekirdek Zekâ'nın müşteriye özel önerisi.
/// </summary>
public class MusterilerSayfasi : SayfaBase
{
    private readonly MusteriServisi _musteriServisi = new();
    private readonly SatisServisi _satisServisi = new();
    private readonly YorumServisi _yorumServisi = new();
    private readonly CekirdekZekaServisi _zeka = new();

    private GridControl _tablo;
    private GridView _gorunum;

    private LabelControl _avatar;
    private LabelControl _ad;
    private LabelControl _iletisim;
    private LabelControl _istatistik;
    private LabelControl _gecmis;
    private LabelControl _oneri;
    private SimpleButton _oneriButonu;
    private SimpleButton _duzenle;
    private SimpleButton _sil;

    public override string Baslik => "Müşteriler";

    public MusterilerSayfasi()
    {
        var govde = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        govde.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        govde.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Px(400)));
        govde.Controls.Add(TabloOlustur(), 0, 0);
        govde.Controls.Add(DetayOlustur(), 1, 0);
        Controls.Add(govde);
        Controls.Add(UstSeritOlustur());
    }

    // ------------------------------------------------------------------ Kurulum

    private Control UstSeritOlustur()
    {
        var serit = new Panel { Dock = DockStyle.Top, Height = Px(54), Padding = new Padding(Px(6), Px(4), Px(6), 0) };
        var baslik = new LabelControl { Text = "Müşteriler", Location = new Point(Px(6), Px(6)) };
        baslik.Appearance.Font = Fontlar.SayfaBaslik;
        baslik.Appearance.ForeColor = Renkler.Yazi;

        var yeni = new SimpleButton { Text = "+  Yeni müşteri", Size = new Size(Px(140), Px(34)), Anchor = AnchorStyles.Top | AnchorStyles.Right, Cursor = Cursors.Hand };
        yeni.Appearance.Font = Fontlar.Kalin;
        yeni.Appearance.BackColor = Renkler.Mavi;
        yeni.Appearance.ForeColor = Color.White;
        yeni.Click += (_, _) => FormAc(null);

        serit.Controls.AddRange(new Control[] { baslik, yeni });
        serit.Resize += (_, _) => yeni.Location = new Point(serit.Width - yeni.Width - Px(6), Px(8));
        return serit;
    }

    private Control TabloOlustur()
    {
        var kart = new Kart("Müşteri listesi", "perakende satışlar hariç");

        _tablo = new GridControl { Dock = DockStyle.Fill };
        _gorunum = new GridView(_tablo);
        _tablo.MainView = _gorunum;

        _gorunum.OptionsBehavior.Editable = false;
        _gorunum.OptionsView.ShowGroupPanel = false;
        _gorunum.OptionsView.ShowIndicator = false;
        _gorunum.OptionsView.ShowFooter = true;
        _gorunum.OptionsFind.AlwaysVisible = true;       // DevExpress'in hazır arama satırı
        _gorunum.OptionsFind.ShowFindButton = false;     // yazdıkça arar, İngilizce "Find" butonu gerekmez
        _gorunum.OptionsDetail.EnableMasterViewMode = false; // satırdaki satış listesini alt tablo sanmasın (⊞ işareti)
        _gorunum.OptionsFind.FindNullPrompt = "Ad, telefon veya e-posta ara...";
        _gorunum.OptionsSelection.EnableAppearanceFocusedCell = false;
        _gorunum.RowHeight = 30;

        _gorunum.Columns.AddVisible(nameof(MusteriSatiri.AdSoyad), "Ad Soyad").Width = 160;
        _gorunum.Columns.AddVisible(nameof(MusteriSatiri.Telefon), "Telefon").Width = 120;
        _gorunum.Columns.AddVisible(nameof(MusteriSatiri.Eposta), "E-posta").Width = 190;
        var satis = _gorunum.Columns.AddVisible(nameof(MusteriSatiri.SatisSayisi), "Alışveriş");
        satis.Width = 80;
        satis.AppearanceCell.TextOptions.HAlignment = HorzAlignment.Center;
        var harcama = _gorunum.Columns.AddVisible(nameof(MusteriSatiri.ToplamHarcama), "Toplam harcama");
        harcama.Width = 130;
        harcama.DisplayFormat.FormatType = FormatType.Numeric;
        harcama.DisplayFormat.FormatString = "N0";
        harcama.Summary.Add(SummaryItemType.Sum, nameof(MusteriSatiri.ToplamHarcama), "Toplam: {0:N0} ₺");
        var son = _gorunum.Columns.AddVisible(nameof(MusteriSatiri.SonAlisveris), "Son alışveriş");
        son.Width = 110;
        son.DisplayFormat.FormatType = FormatType.DateTime;
        son.DisplayFormat.FormatString = "dd.MM.yyyy";
        _gorunum.Columns[nameof(MusteriSatiri.AdSoyad)].Summary.Add(SummaryItemType.Count, nameof(MusteriSatiri.AdSoyad), "{0} müşteri");

        _gorunum.FocusedRowChanged += (_, _) => DetayiGoster();
        _gorunum.DoubleClick += (_, _) => FormAc(Secili?.Musteri);

        kart.Icerik.Controls.Add(_tablo);
        return kart;
    }

    private Control DetayOlustur()
    {
        var kart = new Kart("Müşteri kartı");

        var ust = new Panel { Dock = DockStyle.Top, Height = Px(64), BackColor = Renkler.Kart };
        _avatar = new LabelControl { AutoSizeMode = LabelAutoSizeMode.None, Size = new Size(Px(52), Px(52)), Location = new Point(0, Px(4)) };
        _avatar.Appearance.Font = new Font("Segoe UI Semibold", 15f);
        _avatar.Appearance.BackColor = Renkler.Turkuaz;
        _avatar.Appearance.ForeColor = Renkler.Lacivert;
        _avatar.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
        _avatar.Appearance.TextOptions.VAlignment = VertAlignment.Center;
        _ad = new LabelControl { Location = new Point(Px(64), Px(8)) };
        _ad.Appearance.Font = new Font("Segoe UI Semibold", 13f);
        _ad.Appearance.ForeColor = Renkler.Yazi;
        _iletisim = new LabelControl { Location = new Point(Px(64), Px(34)) };
        _iletisim.Appearance.Font = Fontlar.Kucuk;
        _iletisim.Appearance.ForeColor = Renkler.YaziSoluk;
        ust.Controls.AddRange(new Control[] { _avatar, _ad, _iletisim });

        _istatistik = Etiket(Fontlar.Normal, 8);
        _istatistik.AllowHtmlString = true;
        _gecmis = Etiket(Fontlar.Kucuk, 10);
        _gecmis.AllowHtmlString = true;

        // Çekirdek Zekâ önerisi kutusu
        var zekaKutusu = new Panel { Dock = DockStyle.Fill, BackColor = Renkler.TurkuazAcik, Padding = new Padding(Px(12), Px(10), Px(12), Px(10)), Margin = new Padding(0, Px(10), 0, 0) };
        var zekaBaslik = new LabelControl { Text = "ÇEKİRDEK ZEKÂ · MÜŞTERİYE ÖZEL ÖNERİ", Dock = DockStyle.Top, Padding = new Padding(0, 0, 0, Px(6)) };
        zekaBaslik.Appearance.Font = Fontlar.KucukKalin;
        zekaBaslik.Appearance.ForeColor = Renkler.TurkuazKoyu;
        _oneri = new LabelControl { Dock = DockStyle.Fill, AutoSizeMode = LabelAutoSizeMode.None };
        _oneri.Appearance.Font = Fontlar.Normal;
        _oneri.Appearance.ForeColor = Renkler.Yazi;
        _oneri.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
        _oneri.Appearance.TextOptions.VAlignment = VertAlignment.Top;
        _oneriButonu = new SimpleButton { Text = "Öneri hazırla", Dock = DockStyle.Bottom, Height = Px(34), Cursor = Cursors.Hand };
        _oneriButonu.Appearance.Font = Fontlar.Kalin;
        _oneriButonu.Appearance.BackColor = Renkler.Turkuaz;
        _oneriButonu.Appearance.ForeColor = Renkler.Lacivert;
        _oneriButonu.Click += async (_, _) => await OneriHazirlaAsync();
        zekaKutusu.Controls.Add(_oneri);
        zekaKutusu.Controls.Add(zekaBaslik);
        zekaKutusu.Controls.Add(_oneriButonu);

        var butonlar = new TableLayoutPanel { Dock = DockStyle.Bottom, Height = Px(46), ColumnCount = 2, BackColor = Renkler.Kart, Padding = new Padding(0, Px(8), 0, 0) };
        butonlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        butonlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        _duzenle = new SimpleButton { Text = "Düzenle", Dock = DockStyle.Fill, Cursor = Cursors.Hand };
        _duzenle.Click += (_, _) => FormAc(Secili?.Musteri);
        _sil = new SimpleButton { Text = "Sil", Dock = DockStyle.Fill, Cursor = Cursors.Hand };
        _sil.Appearance.ForeColor = Renkler.Kirmizi;
        _sil.Click += (_, _) => Sil();
        butonlar.Controls.Add(_duzenle, 0, 0);
        butonlar.Controls.Add(_sil, 1, 0);

        kart.Icerik.Controls.Add(zekaKutusu);
        kart.Icerik.Controls.Add(_gecmis);
        kart.Icerik.Controls.Add(_istatistik);
        kart.Icerik.Controls.Add(ust);
        kart.Icerik.Controls.Add(butonlar);
        return kart;
    }

    private static LabelControl Etiket(Font font, int ustBosluk)
    {
        var etiket = new LabelControl { Dock = DockStyle.Top, AutoSizeMode = LabelAutoSizeMode.Vertical, Padding = new Padding(0, Px(ustBosluk), 0, 0) };
        etiket.Appearance.Font = font;
        etiket.Appearance.ForeColor = Renkler.Yazi;
        etiket.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
        return etiket;
    }

    // ------------------------------------------------------------------ Veri

    private MusteriSatiri Secili => _gorunum.GetFocusedRow() as MusteriSatiri;

    public override void Yenile()
    {
        try
        {
            var seciliId = Secili?.Musteri.Id;
            var satislar = _satisServisi.Listele();
            var satirlar = _musteriServisi.KayitliMusteriler()
                .Select(m => new MusteriSatiri(m, satislar.Where(s => s.MusteriId == m.Id).ToList()))
                .ToList();
            _tablo.DataSource = satirlar;

            var indeks = seciliId.HasValue ? satirlar.FindIndex(s => s.Musteri.Id == seciliId) : -1;
            if (indeks >= 0) _gorunum.FocusedRowHandle = _gorunum.GetRowHandle(indeks);
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex, "Müşteriler yüklenemedi");
        }

        DetayiGoster();
    }

    private void DetayiGoster()
    {
        var satir = Secili;
        _duzenle.Enabled = _sil.Enabled = _oneriButonu.Enabled = satir != null;
        _oneri.Text = satir == null ? "" : "Müşterinin aldığı parçalara ve yorumlarına bakarak stoktan öneri hazırlamak için butona bas.";
        _oneri.Appearance.ForeColor = Renkler.YaziSoluk;

        if (satir == null)
        {
            _avatar.Text = _ad.Text = _iletisim.Text = _istatistik.Text = _gecmis.Text = "";
            return;
        }

        _avatar.Text = Bicim.BasHarfler(satir.AdSoyad);
        _ad.Text = satir.AdSoyad;
        _iletisim.Text = string.Join("  ·  ", new[] { satir.Telefon, satir.Eposta }.Where(s => !string.IsNullOrWhiteSpace(s)));

        _istatistik.Text = $"<b>{satir.SatisSayisi}</b> alışveriş   ·   toplam <b>{Bicim.Para(satir.ToplamHarcama)}</b>" +
                           (satir.SonAlisveris.HasValue ? $"\n<color=#6B7280>Son alışveriş: {satir.SonAlisveris:dd.MM.yyyy}" +
                                                          (string.IsNullOrWhiteSpace(satir.Adres) ? "" : $"  ·  {satir.Adres}") + "</color>" : "");

        var urunler = satir.Satislar.SelectMany(s => s.Detaylar.Select(d => (s.OlusturmaTarihi, d))).OrderByDescending(x => x.OlusturmaTarihi).ToList();
        _gecmis.Text = urunler.Count == 0
            ? "<color=#6B7280>Henüz alışveriş yok.</color>"
            : "<b>ALDIĞI ÜRÜNLER</b>\n" + string.Join("\n", urunler.Take(8).Select(x =>
                  $"<color=#6B7280>{x.OlusturmaTarihi:dd.MM}</color>  {x.d.Urun}  <color=#6B7280>{Bicim.Para(x.d.BirimFiyat)}</color>")) +
              (urunler.Count > 8 ? $"\n<color=#6B7280>… ve {urunler.Count - 8} ürün daha</color>" : "");
    }

    // ------------------------------------------------------------------ İşlemler

    private async Task OneriHazirlaAsync()
    {
        var satir = Secili;
        if (satir == null) return;

        _oneriButonu.Enabled = false;
        _oneriButonu.Text = "Çekirdek Zekâ düşünüyor…";
        try
        {
            var yorumlar = _yorumServisi.Listele().Where(y => y.MusteriId == satir.Musteri.Id).ToList();
            var oneri = await _zeka.MusteriyeOzelOneriAsync(satir.Musteri, satir.Satislar, yorumlar);
            if (Secili == satir) // bu arada başka müşteri seçilmediyse göster
            {
                _oneri.Text = oneri;
                _oneri.Appearance.ForeColor = Renkler.Yazi;
            }
        }
        catch (Exception ex)
        {
            _oneri.Text = "⚠ " + ex.Message;
            _oneri.Appearance.ForeColor = Renkler.Kirmizi;
        }
        finally
        {
            _oneriButonu.Text = "Öneri hazırla";
            _oneriButonu.Enabled = Secili != null;
        }
    }

    private void FormAc(Musteri musteri)
    {
        using var form = new MusteriForm(musteri);
        form.ShowDialog(FindForm());
        Yenile();
    }

    private void Sil()
    {
        var satir = Secili;
        if (satir == null) return;
        if (!Mesaj.Onay($"{satir.AdSoyad} silinsin mi?", "Müşteriyi sil")) return;

        try
        {
            _musteriServisi.Sil(satir.Musteri.Id);
            Yenile();
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
    }
}
