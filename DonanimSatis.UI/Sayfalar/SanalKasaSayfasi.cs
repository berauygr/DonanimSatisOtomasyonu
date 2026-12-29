using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Tile;
using DonanimSatis.BLL.Exceptions;
using DonanimSatis.BLL.Modeller;
using DonanimSatis.BLL.Servisler;
using DonanimSatis.Entities.Concrete;
using DonanimSatis.UI.Tema;
using static DonanimSatis.UI.Tema.Olcek;

namespace DonanimSatis.UI.Sayfalar;

/// <summary>Soldaki "uyumlu parçalar" listesinin bir satırı.</summary>
public class AdaySatiri
{
    public AdaySatiri(AdayDegerlendirmesi degerlendirme)
    {
        Degerlendirme = degerlendirme;
        Resim = KategoriCizimi.Getir(degerlendirme.Urun.KategoriAdi, 48, 33);
        Ad = Kisalt(degerlendirme.Urun.ToString(), 27); // kartın genişliğine tek satır sığsın
        Fiyat = Bicim.Para(degerlendirme.Urun.Fiyat);
        Durum = DurumMetni(degerlendirme);
        DurumRengi = degerlendirme.Durum switch
        {
            AdayDurumu.Uyumlu => Renkler.YesilKoyu,
            AdayDurumu.Uyari => Renkler.TuruncuKoyu,
            AdayDurumu.Uyumsuz => Renkler.Kirmizi,
            _ => Renkler.YaziSoluk
        };
    }

    public AdayDegerlendirmesi Degerlendirme { get; }
    public Urun Urun => Degerlendirme.Urun;
    public Image Resim { get; }
    public string Ad { get; }
    public string Fiyat { get; }
    public string Durum { get; }
    public Color DurumRengi { get; }

    /// <summary>Uzun kural mesajının kartta görünen kısa hâli. Tam mesaj listenin altında yazar.</summary>
    private static string DurumMetni(AdayDegerlendirmesi d) => d.Durum switch
    {
        AdayDurumu.Uyumlu => "✓ Uyumlu",
        AdayDurumu.StoktaYok => "Stokta yok",
        AdayDurumu.Uyari when d.Urun is EkranKarti e => $"! {e.OnerilenPsuWatt} W güç kaynağı önerilir",
        AdayDurumu.Uyari => "! Uyarı var",
        _ when d.Mesaj.Contains("soket", StringComparison.OrdinalIgnoreCase) => "✕ Soket uyumsuz",
        _ when d.Mesaj.Contains("destekliyor") || d.Mesaj.Contains("DDR4/DDR5") => "✕ Bellek tipi uyumsuz",
        _ when d.Mesaj.Contains("Güç kaynağı yetersiz") => "✕ Güç yetersiz",
        _ when d.Mesaj.Contains("modül") => "✕ RAM yuvası yetmez",
        _ => "✕ Uyumsuz"
    };

    private static string Kisalt(string metin, int enFazla) =>
        metin.Length <= enFazla ? metin : metin[..(enFazla - 1)] + "…";
}

/// <summary>
/// Sanal kasa: ortada tıklanabilir kasa çizimi (DevExpress SvgImageBox), solda seçili yuvaya uygun parçalar
/// (TileView), sağda Çekirdek Zekâ önerisi, güç tüketimi, ısı yükü, uyumluluk durumu ve satış.
/// Kurallar BLL'deki SanalKasa ve UyumlulukServisi'nde; bu sınıf sadece gösterir ve yönlendirir.
/// </summary>
public class SanalKasaSayfasi : SayfaBase
{
    private readonly SanalKasa _kasa = PaylasilanKasa.Kasa;
    private readonly UrunServisi _urunServisi = new();
    private readonly MusteriServisi _musteriServisi = new();
    private readonly SatisServisi _satisServisi = new();
    private readonly CekirdekZekaServisi _zeka = new();

    private List<Urun> _urunler = new();
    private YuvaTuru _seciliYuva = YuvaTuru.Islemci;
    private Urun _oneri; // Çekirdek Zekâ'nın "takayım mı?" dediği ürün

    // Üst şerit
    private RadioGroup _musteriTuru;
    private LookUpEdit _musteri;

    // Sol: adaylar
    private Kart _adayKarti;
    private GridControl _adayTablosu;
    private TileView _adaylar;
    private LabelControl _adayAciklama;

    // Orta: çizim
    private SvgImageBox _cizim;

    // Sağ panel
    private Kart _zekaKarti;
    private SimpleButton _zekayaSor;
    private LabelControl _zekaMesaji;
    private SimpleButton _oneriyiTak;
    private ProgressBarControl _gucCubugu;
    private string _gucBasligi = "";
    private LabelControl _gucMetni;
    private LabelControl _isiDegeri;
    private SeviyeCubugu _isiCubugu;
    private LabelControl _isiAyrinti;
    private LabelControl _durum;
    private LabelControl _toplam;
    private SimpleButton _satisButonu;

    public override string Baslik => "Sanal Kasa";

    public SanalKasaSayfasi()
    {
        var govde = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1 };
        govde.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Px(280)));
        govde.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        govde.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Px(350)));
        govde.Controls.Add(AdayPaneliOlustur(), 0, 0);
        govde.Controls.Add(CizimOlustur(), 1, 0);
        govde.Controls.Add(SagPanelOlustur(), 2, 0);

        Controls.Add(govde);
        Controls.Add(UstSeritOlustur());
    }

    // ------------------------------------------------------------------ Kurulum

    private Control UstSeritOlustur()
    {
        var serit = new Panel { Dock = DockStyle.Top, Height = Px(54), Padding = new Padding(Px(6), Px(4), Px(6), 0) };

        var baslik = new LabelControl { Text = "Sanal Kasa", Location = new Point(Px(6), Px(6)) };
        baslik.Appearance.Font = Fontlar.SayfaBaslik;
        baslik.Appearance.ForeColor = Renkler.Yazi;

        var ipucu = new LabelControl { Text = "Bir yuvaya tıkla, soldan parçayı seç.", Location = new Point(Px(150), Px(17)) };
        ipucu.Appearance.Font = Fontlar.Normal;
        ipucu.Appearance.ForeColor = Renkler.YaziSoluk;

        _musteriTuru = new RadioGroup { Size = new Size(Px(250), Px(34)), Anchor = AnchorStyles.Top | AnchorStyles.Right };
        _musteriTuru.Properties.Items.Add(new RadioGroupItem(0, "Kayıtlı müşteri"));
        _musteriTuru.Properties.Items.Add(new RadioGroupItem(1, "Perakende"));
        _musteriTuru.Properties.Columns = 2;
        _musteriTuru.EditValue = 0;
        _musteriTuru.SelectedIndexChanged += (_, _) => _musteri.Enabled = PerakendeMi == false;

        _musteri = new LookUpEdit { Size = new Size(Px(260), Px(32)), Anchor = AnchorStyles.Top | AnchorStyles.Right };
        _musteri.Properties.DisplayMember = nameof(Musteri.AdSoyad);
        _musteri.Properties.ValueMember = nameof(Musteri.Id);
        _musteri.Properties.Columns.Add(new LookUpColumnInfo(nameof(Musteri.AdSoyad), "Müşteri"));
        _musteri.Properties.Columns.Add(new LookUpColumnInfo(nameof(Musteri.Telefon), "Telefon"));
        _musteri.Properties.NullText = "Müşteri seçin...";
        _musteri.Properties.AutoHeight = false;

        serit.Controls.AddRange(new Control[] { baslik, ipucu, _musteriTuru, _musteri });
        serit.Resize += (_, _) =>
        {
            _musteri.Location = new Point(serit.Width - _musteri.Width - Px(6), Px(10));
            _musteriTuru.Location = new Point(_musteri.Left - _musteriTuru.Width - Px(10), Px(9));
        };
        return serit;
    }

    private bool PerakendeMi => _musteriTuru.EditValue is int secim && secim == 1;

    private Control AdayPaneliOlustur()
    {
        _adayKarti = new Kart("Parçalar");

        var bosalt = new HyperlinkLabelControl { Text = "Yuvayı boşalt", Padding = new Padding(0, Px(6), Px(4), 0), Cursor = Cursors.Hand };
        bosalt.HyperlinkClick += (_, _) => { _kasa.Cikar(_seciliYuva); Ciz(); };
        _adayKarti.BaslikSagi.Controls.Add(bosalt);

        _adayTablosu = new GridControl { Dock = DockStyle.Fill };
        _adaylar = new TileView(_adayTablosu);
        _adayTablosu.MainView = _adaylar;

        _adaylar.OptionsTiles.Orientation = Orientation.Vertical;
        _adaylar.OptionsTiles.ItemSize = new Size(Px(226), Px(92));
        _adaylar.OptionsTiles.IndentBetweenItems = Px(8);
        _adaylar.OptionsTiles.Padding = new Padding(Px(2));
        _adaylar.OptionsTiles.ItemPadding = new Padding(10, 8, 10, 8);
        _adaylar.Appearance.EmptySpace.BackColor = Renkler.Kart;
        _adaylar.Appearance.ItemNormal.BackColor = Color.White;
        _adaylar.Appearance.ItemNormal.BorderColor = Renkler.Kenar;
        _adaylar.Appearance.ItemFocused.BackColor = ColorTranslator.FromHtml("#EFF6FF");
        _adaylar.Appearance.ItemFocused.BorderColor = Renkler.Mavi;

        var resim = new TileViewItemElement { Column = _adaylar.Columns.AddVisible(nameof(AdaySatiri.Resim)) };
        resim.ImageAlignment = TileItemContentAlignment.Manual;
        resim.ImageLocation = new Point(0, Px(4));
        resim.ImageSize = new Size(Px(48), Px(33));
        resim.ImageScaleMode = TileItemImageScaleMode.ZoomInside;
        _adaylar.TileTemplate.Add(resim);

        AdayOgesi(nameof(AdaySatiri.Fiyat), new Point(Px(58), Px(2)), Fontlar.Kalin, Renkler.Yazi);
        AdayOgesi(nameof(AdaySatiri.Ad), new Point(0, Px(46)), Fontlar.Normal, Renkler.Yazi);
        var durumIndeksi = _adaylar.TileTemplate.Count; // eklenecek öğenin sırası
        AdayOgesi(nameof(AdaySatiri.Durum), new Point(Px(58), Px(22)), Fontlar.KucukKalin, Renkler.Yazi);

        // Her kartın durum yazısını kendi rengine boya (✓ yeşil, ! turuncu, ✕ kırmızı)
        _adaylar.ItemCustomize += (_, e) =>
        {
            if (_adaylar.GetRow(e.RowHandle) is AdaySatiri satir)
                e.Item.Elements[durumIndeksi].Appearance.Normal.ForeColor = satir.DurumRengi;
        };

        _adaylar.ItemClick += (_, e) => AdayiTak(_adaylar.GetRow(e.Item.RowHandle) as AdaySatiri);
        _adaylar.FocusedRowChanged += (_, _) =>
            _adayAciklama.Text = (_adaylar.GetFocusedRow() as AdaySatiri)?.Degerlendirme.Mesaj ?? "";

        _adayAciklama = new LabelControl { Dock = DockStyle.Bottom, AutoSizeMode = LabelAutoSizeMode.Vertical, Padding = new Padding(0, Px(8), 0, 0) };
        _adayAciklama.Appearance.Font = Fontlar.Kucuk;
        _adayAciklama.Appearance.ForeColor = Renkler.YaziSoluk;
        _adayAciklama.Appearance.TextOptions.WordWrap = WordWrap.Wrap;

        _adayKarti.Icerik.Controls.Add(_adayTablosu);
        _adayKarti.Icerik.Controls.Add(_adayAciklama);
        return _adayKarti;
    }

    private TileViewItemElement AdayOgesi(string alan, Point konum, Font font, Color renk)
    {
        var oge = new TileViewItemElement
        {
            Column = _adaylar.Columns.AddVisible(alan),
            TextAlignment = TileItemContentAlignment.Manual,
            TextLocation = konum
        };
        oge.Appearance.Normal.Font = font;
        oge.Appearance.Normal.ForeColor = renk;
        _adaylar.TileTemplate.Add(oge);
        return oge;
    }

    private Control CizimOlustur()
    {
        var zemin = new Panel { Dock = DockStyle.Fill, BackColor = ColorTranslator.FromHtml("#1E293B"), Margin = new Padding(Px(6)), Padding = new Padding(Px(8)) };

        _cizim = new SvgImageBox
        {
            Dock = DockStyle.Fill,
            SizeMode = SvgImageSizeMode.Zoom,
            BackColor = ColorTranslator.FromHtml("#1E293B"),
            Cursor = Cursors.Hand
        };

        // Tıklanan öğenin id'si "yuva-Islemci" gibi: hangi yuvaya tıklandığını buradan anlarız
        _cizim.ItemClick += (_, e) =>
        {
            var id = e.Item?.Id;
            if (id == null || !id.StartsWith(KasaSvg.YuvaOnEki)) return;
            if (Enum.TryParse(id[KasaSvg.YuvaOnEki.Length..], out YuvaTuru yuva))
            {
                _seciliYuva = yuva;
                Ciz();
            }
        };

        zemin.Controls.Add(_cizim);
        return zemin;
    }

    private Control SagPanelOlustur()
    {
        var sag = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty };

        // Çekirdek Zekâ
        var zeka = _zekaKarti = new Kart("Çekirdek Zekâ") { Dock = DockStyle.Top, Height = Px(168) };
        _zekaMesaji = new LabelControl { Dock = DockStyle.Fill, AutoSizeMode = LabelAutoSizeMode.None, AllowHtmlString = true };
        _zekaMesaji.Appearance.Font = Fontlar.Normal;
        _zekaMesaji.Appearance.ForeColor = Renkler.Yazi;
        _zekaMesaji.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
        _zekaMesaji.Appearance.TextOptions.VAlignment = VertAlignment.Top;

        var zekaButonlari = new TableLayoutPanel { Dock = DockStyle.Bottom, Height = Px(36), ColumnCount = 2, BackColor = Renkler.Kart };
        zekaButonlari.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
        zekaButonlari.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
        _oneriyiTak = new SimpleButton { Text = "Öneriyi tak", Dock = DockStyle.Fill, Cursor = Cursors.Hand };
        _oneriyiTak.Appearance.BackColor = Renkler.Mavi;
        _oneriyiTak.Appearance.ForeColor = Color.White;
        _oneriyiTak.Click += (_, _) => { if (_oneri != null) { _kasa.Tak(_oneri); Ciz(); } };
        _zekayaSor = new SimpleButton { Text = "Çekirdek Zekâ'ya sor", Dock = DockStyle.Fill, Cursor = Cursors.Hand };
        _zekayaSor.Appearance.Font = Fontlar.Kalin;
        _zekayaSor.Appearance.BackColor = Renkler.Turkuaz;
        _zekayaSor.Appearance.ForeColor = Renkler.Lacivert;
        _zekayaSor.Click += async (_, _) => await ZekayaSorAsync();
        zekaButonlari.Controls.Add(_oneriyiTak, 0, 0);
        zekaButonlari.Controls.Add(_zekayaSor, 1, 0);

        var kasayiBosalt = new HyperlinkLabelControl { Text = "Kasayı boşalt", Padding = new Padding(0, Px(6), Px(6), 0), Cursor = Cursors.Hand };
        kasayiBosalt.HyperlinkClick += (_, _) => { _kasa.Temizle(); _seciliYuva = YuvaTuru.Islemci; Ciz(); };
        zeka.BaslikSagi.Controls.Add(kasayiBosalt);

        zeka.Icerik.Controls.Add(_zekaMesaji);
        zeka.Icerik.Controls.Add(zekaButonlari);

        var amblem = new SvgImageBox { SvgImage = SvgIkonlar.CekirdekZeka("#0F766E"), SizeMode = SvgImageSizeMode.Zoom, Size = new Size(Px(22), Px(22)), BackColor = Renkler.Kart, Margin = new Padding(0, Px(2), Px(4), 0) };
        zeka.BaslikSagi.Controls.Add(amblem);

        // Güç tüketimi
        var gucKarti = new Kart("Güç tüketimi") { Dock = DockStyle.Top, Height = Px(104) };
        _gucCubugu = new ProgressBarControl { Dock = DockStyle.Top, Height = Px(20) };
        _gucCubugu.Properties.ShowTitle = true;
        _gucCubugu.CustomDisplayText += (_, e) => e.DisplayText = _gucBasligi;
        _gucMetni = new LabelControl { Dock = DockStyle.Top, AutoSizeMode = LabelAutoSizeMode.Vertical, Padding = new Padding(0, Px(6), 0, 0) };
        _gucMetni.Appearance.Font = Fontlar.Kucuk;
        _gucMetni.Appearance.ForeColor = Renkler.YaziSoluk;
        _gucMetni.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
        gucKarti.Icerik.Controls.Add(_gucMetni);
        gucKarti.Icerik.Controls.Add(_gucCubugu);

        // Isı yükü ve soğutma
        var isiKarti = new Kart("Isı yükü ve soğutma", "TDP'ye göre") { Dock = DockStyle.Top, Height = Px(216) };
        _isiDegeri = new LabelControl { Dock = DockStyle.Top, AutoSizeMode = LabelAutoSizeMode.Vertical, AllowHtmlString = true };
        _isiDegeri.Appearance.Font = new Font("Segoe UI Semibold", 15f);
        _isiDegeri.Appearance.ForeColor = Renkler.Yazi;
        _isiCubugu = new SeviyeCubugu
        {
            Dock = DockStyle.Top,
            AltSinir = UyumlulukServisi.DusukIsiSiniri,
            UstSinir = UyumlulukServisi.YuksekIsiSiniri,
            Maksimum = 600
        };
        _isiAyrinti = new LabelControl { Dock = DockStyle.Top, AutoSizeMode = LabelAutoSizeMode.Vertical, AllowHtmlString = true, Padding = new Padding(0, Px(4), 0, 0) };
        _isiAyrinti.Appearance.Font = Fontlar.Kucuk;
        _isiAyrinti.Appearance.ForeColor = Renkler.Yazi;
        _isiAyrinti.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
        isiKarti.Icerik.Controls.Add(_isiAyrinti);
        isiKarti.Icerik.Controls.Add(_isiCubugu);
        isiKarti.Icerik.Controls.Add(_isiDegeri);

        // Uyumluluk durumu
        var durumKarti = new Kart("Uyumluluk durumu") { Dock = DockStyle.Fill };
        _durum = new LabelControl { Dock = DockStyle.Fill, AutoSizeMode = LabelAutoSizeMode.None, AllowHtmlString = true };
        _durum.Appearance.Font = Fontlar.Kucuk;
        _durum.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
        _durum.Appearance.TextOptions.VAlignment = VertAlignment.Top;
        durumKarti.Icerik.Controls.Add(_durum);

        // Toplam ve satış
        var alt = new Panel { Dock = DockStyle.Bottom, Height = Px(92), Padding = new Padding(Px(6), Px(6), Px(6), Px(6)) };
        var toplamEtiketi = new LabelControl { Text = "Kasa toplamı", Location = new Point(Px(8), Px(10)) };
        toplamEtiketi.Appearance.ForeColor = Renkler.YaziSoluk;
        _toplam = new LabelControl { Anchor = AnchorStyles.Top | AnchorStyles.Right, AutoSizeMode = LabelAutoSizeMode.None, Size = new Size(Px(200), Px(30)) };
        _toplam.Appearance.Font = new Font("Segoe UI Semibold", 17f);
        _toplam.Appearance.TextOptions.HAlignment = HorzAlignment.Far;
        _satisButonu = new SimpleButton { Text = "Satışı tamamla", Dock = DockStyle.Bottom, Height = Px(40), Cursor = Cursors.Hand };
        _satisButonu.Appearance.Font = new Font("Segoe UI Semibold", 11f);
        _satisButonu.Appearance.BackColor = Renkler.Lacivert;
        _satisButonu.Appearance.ForeColor = Color.White;
        _satisButonu.Click += (_, _) => SatisYap();
        alt.Controls.AddRange(new Control[] { toplamEtiketi, _toplam, _satisButonu });
        alt.Resize += (_, _) => _toplam.Location = new Point(alt.Width - _toplam.Width - Px(8), Px(2));

        sag.Controls.Add(durumKarti);
        sag.Controls.Add(alt);
        sag.Controls.Add(isiKarti);
        sag.Controls.Add(gucKarti);
        sag.Controls.Add(zeka);
        return sag;
    }

    // ------------------------------------------------------------------ Veri ve çizim

    public override void Yenile()
    {
        try
        {
            _urunler = _urunServisi.Listele();

            var seciliMusteri = _musteri.EditValue;
            _musteri.Properties.DataSource = _musteriServisi.KayitliMusteriler();
            _musteri.EditValue = seciliMusteri;
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex, "Sanal kasa yüklenemedi");
            return;
        }

        // Ürünler sayfasından parça takıldıysa o yuvayı seçili göster
        if (_kasa[_seciliYuva] != null)
        {
            var bos = SanalKasa.TumYuvalar.Where(y => _kasa[y] == null).Cast<YuvaTuru?>().FirstOrDefault();
            if (bos.HasValue) _seciliYuva = bos.Value;
        }

        Ciz();
    }

    /// <summary>Kasanın her değişiminden sonra çağrılır: çizim, aday listesi ve sağ panel güncellenir.</summary>
    private void Ciz()
    {
        var sonuc = _kasa.Kontrol();

        try
        {
            _cizim.SvgImage = SvgIkonlar.MetindenOlustur(KasaSvg.Olustur(_kasa, sonuc, _seciliYuva));
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex, "Kasa çizilemedi");
        }

        AdaylariDoldur();
        SagPaneliDoldur(sonuc);
    }

    private void AdaylariDoldur()
    {
        _adayKarti.AltBaslik = _seciliYuva.KategoriAdi();
        var satirlar = _kasa.Adaylar(_seciliYuva, _urunler).Select(a => new AdaySatiri(a)).ToList();
        _adayTablosu.DataSource = satirlar;

        // Takılı parça listede seçili görünsün
        var takili = _kasa[_seciliYuva];
        var indeks = takili == null ? -1 : satirlar.FindIndex(s => s.Urun.Id == takili.Id);
        _adaylar.FocusedRowHandle = indeks >= 0 ? _adaylar.GetRowHandle(indeks) : GridControl.InvalidRowHandle;
        _adayAciklama.Text = takili == null ? "Takmak için bir karta tıkla." : $"Takılı: {takili}";
    }

    private void AdayiTak(AdaySatiri satir)
    {
        if (satir == null) return;

        if (satir.Degerlendirme.Durum == AdayDurumu.StoktaYok)
        {
            Mesaj.Bilgi($"{satir.Urun} stokta yok, kasaya takılamaz.", "Stok");
            return;
        }

        _kasa.Tak(satir.Urun);

        // Sıradaki boş yuvaya geç ki sistem toplamak akıcı olsun
        var siradaki = SanalKasa.TumYuvalar.Where(y => _kasa[y] == null).Cast<YuvaTuru?>().FirstOrDefault();
        if (siradaki.HasValue && satir.Degerlendirme.Durum != AdayDurumu.Uyumsuz)
            _seciliYuva = siradaki.Value;

        Ciz();
    }

    private void SagPaneliDoldur(UyumlulukSonucu sonuc)
    {
        ZekaMesajiniHazirla(sonuc);

        // Güç
        var guc = _kasa[YuvaTuru.GucKaynagi] as GucKaynagi;
        _gucCubugu.Properties.Maximum = Math.Max(guc?.Watt ?? 1000, sonuc.ToplamGucWatt);
        _gucCubugu.Position = sonuc.ToplamGucWatt;
        _gucBasligi = guc == null ? $"{sonuc.ToplamGucWatt} W" : $"{sonuc.ToplamGucWatt} W / {guc.Watt} W";
        _gucCubugu.Refresh();
        _gucMetni.Text = guc == null
            ? $"Güç kaynağı seçilmedi. Bu sistem için en az {sonuc.GerekenPsuWatt} W önerilir (%30 pay ile)."
            : $"Önerilen en düşük güç kaynağı: {sonuc.GerekenPsuWatt} W (%30 pay ile).";

        // Isı
        var (seviyeAdi, seviyeRengi) = sonuc.IsiSeviyesi switch
        {
            IsiSeviyesi.Dusuk => ("Düşük", "#047857"),
            IsiSeviyesi.Orta => ("Orta", "#C2410C"),
            IsiSeviyesi.Yuksek => ("Yüksek", "#E11D48"),
            _ => ("—", "#6B7280")
        };
        _isiDegeri.Text = sonuc.IsiYukuWatt == 0
            ? "<color=#6B7280>İşlemci veya ekran kartı yok</color>"
            : $"{sonuc.IsiYukuWatt} W  <size=-4><color={seviyeRengi}><b>{seviyeAdi} seviye</b></color></size>";
        _isiCubugu.Deger = sonuc.IsiYukuWatt;

        var islemci = _kasa[YuvaTuru.Islemci] as Islemci;
        var ekranKarti = _kasa[YuvaTuru.EkranKarti] as EkranKarti;
        var kaynak = string.Join(" + ", new[]
        {
            islemci != null ? $"İşlemci {islemci.TDP} W" : null,
            ekranKarti != null ? $"Ekran kartı {ekranKarti.TDP} W" : null
        }.Where(s => s != null));
        _isiAyrinti.Text = (kaynak.Length > 0 ? $"<color=#6B7280>{kaynak}</color>\n" : "") +
                           string.Join("\n", sonuc.SogutmaOnerileri.Select(o => $"<color=#047857>✓</color> {o}"));

        // Durum listesi
        var satirlar = new List<string>();
        satirlar.AddRange(sonuc.Hatalar.Select(h => $"<color=#E11D48>✕ {h}</color>"));
        satirlar.AddRange(sonuc.Uyarilar.Select(u => $"<color=#B45309>! {u}</color>"));
        foreach (var yuva in SanalKasa.TumYuvalar)
        {
            var parca = _kasa[yuva];
            satirlar.Add(parca == null
                ? $"<color=#6B7280>○ {yuva.Etiket()} · boş</color>"
                : $"<color=#047857>✓</color> {yuva.Etiket()} · {parca}");
        }
        _durum.Text = string.Join("\n", satirlar);

        // Toplam
        _toplam.Text = Bicim.Para(_kasa.ToplamTutar);
        _satisButonu.Enabled = !_kasa.BosMu;
    }

    /// <summary>
    /// Kural tabanlı öneri. (Yapay zeka servisi eklendiğinde bu metin Gemini'den gelecek;
    /// önerilen ürün yine bu kurallarla doğrulanacak.)
    /// </summary>
    private void ZekaMesajiniHazirla(UyumlulukSonucu sonuc)
    {
        _zekaKarti.Height = Px(168); // yapay zeka yorumu için büyütülmüşse eski hâline dön
        _zekayaSor.Enabled = !_kasa.BosMu;
        _oneri = null;
        string mesaj;

        if (sonuc.Hatalar.Count > 0)
        {
            mesaj = $"<color=#E11D48><b>Dikkat:</b></color> {sonuc.Hatalar[0]}";
        }
        else if (BosYuvalar().Count > 0)
        {
            var bos = BosYuvalar()[0];
            _oneri = _kasa.EnUygunOneri(bos, _urunler);
            mesaj = _kasa.BosMu
                ? "Kasa boş. Bir yuvaya tıkla ya da benim önerimle başlayalım."
                : $"<b>{bos.Etiket()}</b> yuvası boş.";
            if (_oneri != null)
                mesaj += $" En uygun fiyatlı uyumlu seçenek: <b>{_oneri}</b> ({Bicim.Para(_oneri.Fiyat)}).";
        }
        else if (GucKaynagiOnerisi(sonuc) is { } yeniGuc)
        {
            _oneri = yeniGuc;
            mesaj = $"{sonuc.Uyarilar.First(u => u.Contains("güç kaynağı öneriyor"))} " +
                    $"<b>{yeniGuc}</b> ({yeniGuc.Watt} W, {Bicim.Para(yeniGuc.Fiyat)}) takalım mı?";
        }
        else if (sonuc.Uyarilar.Count > 0)
        {
            mesaj = $"<color=#B45309><b>Uyarı:</b></color> {sonuc.Uyarilar[0]}";

            // Dahili grafiği olmayan işlemci + ekran kartı yok: uygun bir ekran kartı öner
            if (_kasa[YuvaTuru.EkranKarti] == null && _kasa[YuvaTuru.Islemci] is Islemci { DahiliGrafikVar: false })
            {
                _oneri = _kasa.EnUygunOneri(YuvaTuru.EkranKarti, _urunler);
                if (_oneri != null)
                    mesaj += $" Uygun seçenek: <b>{_oneri}</b> ({Bicim.Para(_oneri.Fiyat)}).";
            }
        }
        else
        {
            var ekKart = _kasa[YuvaTuru.EkranKarti] == null ? " Ekran kartı takmazsan işlemcinin dahili grafiği kullanılır." : "";
            mesaj = $"<color=#047857><b>Harika!</b></color> Tüm parçalar uyumlu, sistem satışa hazır.{ekKart}";
        }

        _zekaMesaji.Text = mesaj;
        _oneriyiTak.Enabled = _oneri != null;
    }

    /// <summary>Tam sistem için doldurulması gereken boş yuvalar (ekran kartı isteğe bağlı olduğu için hariç).</summary>
    private List<YuvaTuru> BosYuvalar() =>
        SanalKasa.TumYuvalar.Where(y => _kasa[y] == null && y != YuvaTuru.EkranKarti).ToList();

    /// <summary>Ekran kartı daha güçlü bir güç kaynağı istiyorsa, bu isteği karşılayan en ucuz güç kaynağı.</summary>
    private GucKaynagi GucKaynagiOnerisi(UyumlulukSonucu sonuc)
    {
        if (!sonuc.Uyarilar.Any(u => u.Contains("güç kaynağı öneriyor"))) return null;

        var gereken = Math.Max(sonuc.GerekenPsuWatt, (_kasa[YuvaTuru.EkranKarti] as EkranKarti)?.OnerilenPsuWatt ?? 0);
        return _urunler.OfType<GucKaynagi>()
                       .Where(g => g.Watt >= gereken && g.StoktaVarMi)
                       .OrderBy(g => g.Fiyat)
                       .FirstOrDefault();
    }

    /// <summary>Kasadaki sistemi Gemini'ye yorumlatır (kime uygun, darboğaz var mı, ne iyileştirilebilir).</summary>
    private async Task ZekayaSorAsync()
    {
        _zekayaSor.Enabled = false;
        _zekayaSor.Text = "Düşünüyor…";
        try
        {
            var yorum = await _zeka.KasaYorumlaAsync(_kasa);
            _zekaKarti.Height = Px(300);
            _zekaMesaji.Text = yorum.Replace("<", "‹").Replace(">", "›"); // HTML etiketi sanılmasın
        }
        catch (Exception ex)
        {
            _zekaMesaji.Text = $"<color=#E11D48>⚠ {ex.Message}</color>";
        }
        finally
        {
            _zekayaSor.Text = "Çekirdek Zekâ'ya sor";
            _zekayaSor.Enabled = !_kasa.BosMu;
        }
    }

    // ------------------------------------------------------------------ Satış

    private void SatisYap()
    {
        try
        {
            var sonuc = _kasa.Kontrol();
            if (!sonuc.UyumluMu)
                throw new ValidationException("Uyumsuz parçalar varken satış yapılamaz:\n\n" + string.Join("\n", sonuc.Hatalar));

            Musteri musteri;
            if (PerakendeMi)
                musteri = _musteriServisi.PerakendeMusteri();
            else if (_musteri.GetSelectedDataRow() is Musteri secili)
                musteri = secili;
            else
                throw new ValidationException("Lütfen bir müşteri seçin veya \"Perakende\" seçeneğini işaretleyin.");

            var soru = $"{musteri.AdSoyad} için {_kasa.DoluYuvaSayisi} parçalık satış yapılsın mı?\n\nToplam: {Bicim.Para(_kasa.ToplamTutar)}";
            if (sonuc.EksikParcalar.Count > 0)
                soru += $"\n\nNot: sistemde eksik parça var ({string.Join(", ", sonuc.EksikParcalar)}).";
            if (!Mesaj.Onay(soru, "Satışı onayla")) return;

            var aciklama = sonuc.EksikParcalar.Count == 0 ? "Sanal kasada toplanan sistem" : "Sanal kasa";
            var satis = _satisServisi.SatisYap(musteri.Id, _kasa.SepeteDonustur(), aciklama);

            var faturaGoster = Mesaj.Onay($"Satış tamamlandı ({Raporlar.FaturaRaporu.FaturaNo(satis)}).\nToplam: {Bicim.Para(satis.ToplamTutar)}\nStoklar güncellendi.\n\nFaturayı görmek ister misin?", "Satış tamamlandı");
            if (faturaGoster)
                Raporlar.FaturaRaporu.Onizle(_satisServisi.DetayliGetir(satis.Id));

            _kasa.Temizle();
            _seciliYuva = YuvaTuru.Islemci;
            Yenile();
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex, "Satış yapılamadı");
        }
    }
}
