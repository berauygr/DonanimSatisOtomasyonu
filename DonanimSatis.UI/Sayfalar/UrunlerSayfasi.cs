using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Tile;
using DonanimSatis.BLL.Servisler;
using DonanimSatis.Entities.Concrete;
using DonanimSatis.UI.Tema;
using static DonanimSatis.UI.Tema.Olcek;

namespace DonanimSatis.UI.Sayfalar;

/// <summary>Ürün kartında gösterilecek bilgiler (TileView bu sınıfın property'lerine bağlanır).</summary>
public class UrunKartiSatiri
{
    public UrunKartiSatiri(Urun urun, double ortalamaPuan, int yorumSayisi)
    {
        Urun = urun;
        Resim = KategoriCizimi.Getir(urun.KategoriAdi);
        Kategori = urun.KategoriAdi;
        Baslik = Kisalt(urun.ToString(), 34); // tek satıra sığsın
        Ozet = UrunMetinleri.KisaOzet(urun);
        Fiyat = Bicim.Para(urun.Fiyat);
        Stok = UrunMetinleri.StokMetni(urun.Stok);
        StokRengi = UrunMetinleri.StokRengi(urun.Stok);
        Puan = yorumSayisi == 0 ? "" : $"★ {Bicim.Puan(ortalamaPuan)} ({yorumSayisi})";
    }

    private static string Kisalt(string metin, int enFazla) =>
        metin.Length <= enFazla ? metin : metin[..(enFazla - 1)] + "…";

    public Urun Urun { get; }
    public Image Resim { get; }
    public string Kategori { get; }
    public string Baslik { get; }
    public string Ozet { get; }
    public string Fiyat { get; }
    public string Stok { get; }
    public Color StokRengi { get; }
    public string Puan { get; }
}

/// <summary>
/// Ürün galerisi: DevExpress GridControl + TileView ile kart görünümü, kategori filtreleri,
/// arama (SearchControl) ve sağda seçili ürünün ayrıntısı. Ekleme/düzenleme UrunForm'da yapılır.
/// </summary>
public class UrunlerSayfasi : SayfaBase
{
    private static readonly string[] Kategoriler = { "İşlemci", "Anakart", "RAM", "Ekran Kartı", "Depolama", "Güç Kaynağı" };

    private readonly UrunServisi _urunServisi = new();
    private readonly YorumServisi _yorumServisi = new();

    private List<UrunKartiSatiri> _tumKartlar = new();
    private string _seciliKategori; // null = tümü

    private LabelControl _sayac;
    private GridControl _galeri;
    private TileView _kartlar;

    // Ayrıntı paneli
    private PictureBox _detayResim;
    private LabelControl _detayKategori;
    private LabelControl _detayAd;
    private LabelControl _detayFiyat;
    private LabelControl _detayStok;
    private LabelControl _detayOzellik;
    private LabelControl _detayAciklama;
    private LabelControl _detayYorumlar;
    private SimpleButton _kasayaEkle;
    private SimpleButton _duzenle;
    private SimpleButton _sil;

    public override string Baslik => "Ürünler";

    public UrunlerSayfasi()
    {
        var govde = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        govde.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        govde.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Px(340)));
        govde.Controls.Add(GaleriOlustur(), 0, 0);
        govde.Controls.Add(DetayOlustur(), 1, 0);

        Controls.Add(govde);
        Controls.Add(UstSeritOlustur());
    }

    // ------------------------------------------------------------------ Kurulum

    private Control UstSeritOlustur()
    {
        var serit = new Panel { Dock = DockStyle.Top, Height = Px(96), Padding = new Padding(Px(6), Px(4), Px(6), 0) };

        var baslik = new LabelControl { Text = "Ürünler", Location = new Point(Px(6), Px(6)) };
        baslik.Appearance.Font = Fontlar.SayfaBaslik;
        baslik.Appearance.ForeColor = Renkler.Yazi;

        _sayac = new LabelControl { Location = new Point(Px(110), Px(16)) };
        _sayac.Appearance.Font = Fontlar.Normal;
        _sayac.Appearance.ForeColor = Renkler.YaziSoluk;

        var yeniUrun = new SimpleButton { Text = "+  Yeni ürün", Size = new Size(Px(120), Px(34)), Anchor = AnchorStyles.Top | AnchorStyles.Right, Cursor = Cursors.Hand };
        yeniUrun.Appearance.Font = Fontlar.Kalin;
        yeniUrun.Appearance.BackColor = Renkler.Mavi;
        yeniUrun.Appearance.ForeColor = Color.White;
        yeniUrun.Click += (_, _) => UrunFormuAc(null);

        var arama = new SearchControl { Size = new Size(Px(280), Px(34)), Anchor = AnchorStyles.Top | AnchorStyles.Right };
        arama.Properties.NullValuePrompt = "Ürün, marka veya özellik ara...";
        arama.Properties.AutoHeight = false;

        // Kategori filtre düğmeleri (aynı GroupIndex: aynı anda biri seçili)
        var filtreler = new FlowLayoutPanel { Location = new Point(Px(6), Px(52)), AutoSize = true, WrapContents = false };
        filtreler.Controls.Add(FiltreDugmesi("Tümü", null, true));
        foreach (var kategori in Kategoriler)
            filtreler.Controls.Add(FiltreDugmesi(kategori, kategori, false));

        serit.Controls.AddRange(new Control[] { baslik, _sayac, yeniUrun, arama, filtreler });
        serit.Resize += (_, _) =>
        {
            yeniUrun.Location = new Point(serit.Width - yeniUrun.Width - Px(6), Px(6));
            arama.Location = new Point(yeniUrun.Left - arama.Width - Px(10), Px(6));
        };

        // Arama kutusu galeriye bağlanır; filtrelemeyi DevExpress kendisi yapar
        arama.Client = _galeri;
        return serit;
    }

    private CheckButton FiltreDugmesi(string metin, string kategori, bool secili)
    {
        var dugme = new CheckButton
        {
            Text = metin,
            GroupIndex = 2,
            Checked = secili,
            Height = Px(30),
            Width = TextRenderer.MeasureText(metin, Fontlar.Normal).Width + Px(30),
            Margin = new Padding(0, 0, Px(6), 0),
            Cursor = Cursors.Hand
        };
        dugme.CheckedChanged += (_, _) =>
        {
            if (!dugme.Checked) return;
            _seciliKategori = kategori;
            GaleriyiDoldur();
        };
        return dugme;
    }

    private Control GaleriOlustur()
    {
        _galeri = new GridControl { Dock = DockStyle.Fill, Margin = new Padding(Px(6)) };
        _kartlar = new TileView(_galeri);
        _galeri.MainView = _kartlar;

        _kartlar.OptionsTiles.Orientation = Orientation.Vertical;
        _kartlar.OptionsTiles.ItemSize = new Size(Px(292), Px(150));
        _kartlar.OptionsTiles.IndentBetweenItems = Px(12);
        _kartlar.OptionsTiles.Padding = new Padding(Px(10));
        _kartlar.OptionsTiles.ItemPadding = new Padding(14, 12, 14, 10);
        _kartlar.Appearance.EmptySpace.BackColor = Renkler.ArkaPlan;
        _kartlar.Appearance.ItemNormal.BackColor = Color.White;
        _kartlar.Appearance.ItemNormal.BorderColor = Renkler.Kenar;
        _kartlar.Appearance.ItemFocused.BackColor = Renkler.TurkuazAcik;
        _kartlar.Appearance.ItemFocused.BorderColor = Renkler.TurkuazKoyu;

        // Kartın üzerindeki öğeler (konumlar kartın iç alanına göre)
        var resim = TileOgesi(nameof(UrunKartiSatiri.Resim));
        resim.ImageAlignment = TileItemContentAlignment.Manual;
        resim.ImageLocation = new Point(0, 0);
        resim.ImageSize = new Size(Px(64), Px(44));
        resim.ImageScaleMode = TileItemImageScaleMode.ZoomInside;

        TileOgesi(nameof(UrunKartiSatiri.Kategori), new Point(Px(76), Px(2)), Fontlar.KucukKalin, Renkler.YaziSoluk);
        var stokIndeksi = _kartlar.TileTemplate.Count; // eklenecek öğenin sırası
        TileOgesi(nameof(UrunKartiSatiri.Stok), new Point(Px(76), Px(22)), Fontlar.KucukKalin, Renkler.Yazi);
        TileOgesi(nameof(UrunKartiSatiri.Baslik), new Point(0, Px(54)), Fontlar.Kalin, Renkler.Yazi);
        TileOgesi(nameof(UrunKartiSatiri.Ozet), new Point(0, Px(76)), Fontlar.Kucuk, Renkler.YaziSoluk);
        TileOgesi(nameof(UrunKartiSatiri.Fiyat), new Point(0, Px(100)), new Font("Segoe UI Semibold", 12f), Renkler.Yazi);
        TileOgesi(nameof(UrunKartiSatiri.Puan), new Point(Px(140), Px(104)), Fontlar.Kucuk, Renkler.TuruncuKoyu);

        // Her kartın stok yazısını kendi rengine boya (tükendi kırmızı, azaldı turuncu, var yeşil)
        _kartlar.ItemCustomize += (_, e) =>
        {
            if (_kartlar.GetRow(e.RowHandle) is UrunKartiSatiri satir)
                e.Item.Elements[stokIndeksi].Appearance.Normal.ForeColor = satir.StokRengi;
        };

        _kartlar.FocusedRowChanged += (_, _) => DetayiGoster();
        _kartlar.ItemDoubleClick += (_, _) => UrunFormuAc(SeciliUrun);

        return _galeri;
    }

    private TileViewItemElement TileOgesi(string alan, Point? konum = null, Font font = null, Color? renk = null)
    {
        var kolon = _kartlar.Columns.AddVisible(alan);
        var oge = new TileViewItemElement { Column = kolon };
        if (konum.HasValue)
        {
            oge.TextAlignment = TileItemContentAlignment.Manual;
            oge.TextLocation = konum.Value;
        }
        if (font != null) oge.Appearance.Normal.Font = font;
        if (renk.HasValue) oge.Appearance.Normal.ForeColor = renk.Value;
        _kartlar.TileTemplate.Add(oge);
        return oge;
    }

    private Control DetayOlustur()
    {
        var kart = new Kart("Ürün ayrıntısı");

        _detayResim = new PictureBox { Dock = DockStyle.Top, Height = Px(104), SizeMode = PictureBoxSizeMode.CenterImage, BackColor = Renkler.Kart };

        _detayKategori = DetayEtiketi(Fontlar.KucukKalin, Renkler.YaziSoluk, 8);
        _detayAd = DetayEtiketi(new Font("Segoe UI Semibold", 13f), Renkler.Yazi, 2);
        _detayFiyat = DetayEtiketi(Fontlar.BuyukSayi, Renkler.Yazi, 6);
        _detayStok = DetayEtiketi(Fontlar.Normal, Renkler.Yazi, 2);
        _detayStok.AllowHtmlString = true;
        _detayOzellik = DetayEtiketi(Fontlar.Normal, Renkler.Yazi, 12);
        _detayAciklama = DetayEtiketi(Fontlar.Normal, Renkler.YaziSoluk, 8);
        _detayYorumlar = DetayEtiketi(Fontlar.Kucuk, Renkler.YaziSoluk, 12);
        _detayYorumlar.AllowHtmlString = true;

        var butonlar = new TableLayoutPanel { Dock = DockStyle.Bottom, Height = Px(84), ColumnCount = 2, RowCount = 2, BackColor = Renkler.Kart };
        butonlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        butonlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        butonlar.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        butonlar.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

        _kasayaEkle = new SimpleButton { Text = "Sanal kasaya tak", Dock = DockStyle.Fill, Cursor = Cursors.Hand };
        _kasayaEkle.Appearance.Font = Fontlar.Kalin;
        _kasayaEkle.Appearance.BackColor = Renkler.Lacivert;
        _kasayaEkle.Appearance.ForeColor = Color.White;
        _kasayaEkle.Click += (_, _) => KasayaTak();

        _duzenle = new SimpleButton { Text = "Düzenle", Dock = DockStyle.Fill, Cursor = Cursors.Hand };
        _duzenle.Click += (_, _) => UrunFormuAc(SeciliUrun);

        _sil = new SimpleButton { Text = "Sil", Dock = DockStyle.Fill, Cursor = Cursors.Hand, Visible = Oturum.AdminMi };
        _sil.Appearance.ForeColor = Renkler.Kirmizi;
        _sil.Click += (_, _) => UrunuSil();

        butonlar.Controls.Add(_kasayaEkle, 0, 0);
        butonlar.SetColumnSpan(_kasayaEkle, 2);
        butonlar.Controls.Add(_duzenle, 0, 1);
        butonlar.Controls.Add(_sil, 1, 1);
        if (!Oturum.AdminMi) butonlar.SetColumnSpan(_duzenle, 2);

        // Dock=Top olanlar ters sırayla eklenir
        kart.Icerik.Controls.Add(_detayYorumlar);
        kart.Icerik.Controls.Add(_detayAciklama);
        kart.Icerik.Controls.Add(_detayOzellik);
        kart.Icerik.Controls.Add(_detayStok);
        kart.Icerik.Controls.Add(_detayFiyat);
        kart.Icerik.Controls.Add(_detayAd);
        kart.Icerik.Controls.Add(_detayKategori);
        kart.Icerik.Controls.Add(_detayResim);
        kart.Icerik.Controls.Add(butonlar);
        return kart;
    }

    private static LabelControl DetayEtiketi(Font font, Color renk, int ustBosluk)
    {
        var etiket = new LabelControl { Dock = DockStyle.Top, AutoSizeMode = LabelAutoSizeMode.Vertical, Padding = new Padding(0, Px(ustBosluk), 0, 0) };
        etiket.Appearance.Font = font;
        etiket.Appearance.ForeColor = renk;
        etiket.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
        return etiket;
    }

    // ------------------------------------------------------------------ Veri

    private Urun SeciliUrun => (_kartlar.GetFocusedRow() as UrunKartiSatiri)?.Urun;

    public override void Yenile()
    {
        try
        {
            var yorumlar = _yorumServisi.Listele();
            _tumKartlar = _urunServisi.Listele()
                .Select(u =>
                {
                    var urununYorumlari = yorumlar.Where(y => y.UrunId == u.Id).ToList();
                    var ortalama = urununYorumlari.Count == 0 ? 0 : urununYorumlari.Average(y => y.Puan);
                    return new UrunKartiSatiri(u, ortalama, urununYorumlari.Count);
                })
                .ToList();
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex, "Ürünler yüklenemedi");
            return;
        }

        GaleriyiDoldur();
    }

    private void GaleriyiDoldur()
    {
        var seciliId = SeciliUrun?.Id;
        var liste = _seciliKategori == null ? _tumKartlar : _tumKartlar.Where(k => k.Kategori == _seciliKategori).ToList();

        _galeri.DataSource = liste;
        _sayac.Text = $"{liste.Count} ürün";

        // Yenilemeden önce seçili olan ürün varsa tekrar seç
        if (seciliId.HasValue)
        {
            var indeks = liste.FindIndex(k => k.Urun.Id == seciliId.Value);
            if (indeks >= 0) _kartlar.FocusedRowHandle = _kartlar.GetRowHandle(indeks);
        }

        DetayiGoster();
    }

    private void DetayiGoster()
    {
        var urun = SeciliUrun;
        var seciliVar = urun != null;
        _kasayaEkle.Enabled = _duzenle.Enabled = _sil.Enabled = seciliVar;

        if (!seciliVar)
        {
            _detayResim.Image = null;
            _detayKategori.Text = "";
            _detayAd.Text = "Bir ürün seçin";
            _detayFiyat.Text = _detayStok.Text = _detayOzellik.Text = _detayAciklama.Text = _detayYorumlar.Text = "";
            return;
        }

        _detayResim.Image = KategoriCizimi.Getir(urun.KategoriAdi, 128, 88);
        _detayKategori.Text = urun.KategoriAdi.ToUpper(Bicim.Turkce);
        _detayKategori.Appearance.ForeColor = Renkler.KategoriRengi(urun.KategoriAdi);
        _detayAd.Text = urun.ToString();
        _detayFiyat.Text = Bicim.Para(urun.Fiyat);
        _detayStok.Text = UrunMetinleri.StokHtml(urun.Stok);
        _detayOzellik.Text = urun.OzellikOzeti();
        _detayAciklama.Text = urun.Aciklama ?? "";
        _kasayaEkle.Enabled = urun.StoktaVarMi;

        try
        {
            var yorumlar = _yorumServisi.UrunYorumlari(urun.Id);
            _detayYorumlar.Text = yorumlar.Count == 0
                ? "Henüz yorum yok."
                : $"<b>Müşteri yorumları</b>  <color=#F59E0B>★</color> {Bicim.Puan(yorumlar.Average(y => y.Puan))} ({yorumlar.Count})\n\n" +
                  string.Join("\n\n", yorumlar.Take(2).Select(y => $"<color=#F59E0B>{Bicim.Yildiz(y.Puan)}</color>  {y.Metin}"));
        }
        catch (Exception ex)
        {
            _detayYorumlar.Text = "Yorumlar yüklenemedi: " + ex.Message;
        }
    }

    // ------------------------------------------------------------------ İşlemler

    private void UrunFormuAc(Urun urun)
    {
        using var form = new UrunForm(urun);
        form.ShowDialog(FindForm());
        Yenile(); // vazgeçilse bile listeyi veritabanından tazele
    }

    private void UrunuSil()
    {
        var urun = SeciliUrun;
        if (urun == null) return;
        if (!Mesaj.Onay($"\"{urun}\" silinsin mi?\nBu işlem geri alınamaz.", "Ürünü sil")) return;

        try
        {
            _urunServisi.Sil(urun.Id);
            Yenile();
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
    }

    private void KasayaTak()
    {
        var urun = SeciliUrun;
        if (urun == null) return;
        PaylasilanKasa.Kasa.Tak(urun);
        SayfaAc(SayfaTuru.SanalKasa);
    }
}
