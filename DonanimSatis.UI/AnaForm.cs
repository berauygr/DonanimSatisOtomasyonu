using System.ComponentModel;
using DevExpress.Utils.Svg;
using DevExpress.XtraBars.FluentDesignSystem;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraEditors;
using DonanimSatis.BLL.Servisler;
using DonanimSatis.UI.Sayfalar;
using DonanimSatis.UI.Tema;
using static DonanimSatis.UI.Tema.Olcek;

namespace DonanimSatis.UI;

/// <summary>
/// Uygulamanın ana penceresi (DevExpress FluentDesignForm).
/// Solda koyu menü (AccordionControl), sağda seçilen sayfa gösterilir.
/// Sayfalar ilk açıldıklarında oluşturulur ve sonra tekrar kullanılır.
/// </summary>
public class AnaForm : FluentDesignForm
{
    private readonly IContainer _bilesenler = new Container();
    private readonly Dictionary<SayfaTuru, SayfaBase> _acikSayfalar = new();
    private readonly Dictionary<SayfaTuru, AccordionControlElement> _menuOgeleri = new();

    private FluentDesignFormControl _baslikCubugu;
    private FluentFormDefaultManager _cubukYoneticisi;
    private FluentDesignFormContainer _icerik;
    private AccordionControl _menu;

    /// <summary>Kullanıcı "Çıkış" dediyse true olur; Program giriş ekranını yeniden açar.</summary>
    public bool OturumKapatildi { get; private set; }

    public AnaForm()
    {
        ArayuzuOlustur();
        Load += (_, _) => SayfaAc(SayfaTuru.OzetPaneli);
    }

    // ------------------------------------------------------------------ Kurulum

    private void ArayuzuOlustur()
    {
        SuspendLayout();

        Text = "YONGA · Donanım Satış Otomasyonu";
        // Ölçeklenen boyut küçük ekranda ekranı aşmasın
        var ekran = Screen.PrimaryScreen.WorkingArea;
        ClientSize = new Size(Math.Min(Px(1280), ekran.Width), Math.Min(Px(800), ekran.Height));
        MinimumSize = new Size(Math.Min(Px(1100), ekran.Width), Math.Min(Px(700), ekran.Height));
        StartPosition = FormStartPosition.CenterScreen;

        _cubukYoneticisi = new FluentFormDefaultManager(_bilesenler);
        _baslikCubugu = new FluentDesignFormControl();
        _icerik = new FluentDesignFormContainer { Dock = DockStyle.Fill };

        ((ISupportInitialize)_cubukYoneticisi).BeginInit();
        ((ISupportInitialize)_baslikCubugu).BeginInit();

        _cubukYoneticisi.Form = this;
        _baslikCubugu.FluentDesignForm = this;
        _baslikCubugu.Manager = _cubukYoneticisi;

        var solPanel = SolPanelOlustur();

        // Dock sırası: en son eklenen önce yerleşir (başlık çubuğu → sol menü → içerik)
        Controls.Add(_icerik);
        Controls.Add(solPanel);
        Controls.Add(_baslikCubugu);
        FluentDesignFormControl = _baslikCubugu;

        ((ISupportInitialize)_baslikCubugu).EndInit();
        ((ISupportInitialize)_cubukYoneticisi).EndInit();

        ResumeLayout(false);
        PerformLayout();
    }

    private Control SolPanelOlustur()
    {
        var sol = new Panel { Dock = DockStyle.Left, Width = Px(240), BackColor = Renkler.Lacivert };

        _menu = new AccordionControl
        {
            Dock = DockStyle.Fill,
            AllowItemSelection = true,
            ScrollBarMode = DevExpress.XtraBars.Navigation.ScrollBarMode.Touch // kaydırma çubuğu yer kaplamasın (sağdaki beyaz şerit)
        };
        // Menüye ayrı, koyu bir tema: seçili öğe koyu zeminde açık renkli görünür.
        // (WXI'nin koyu paletini kullanmıyoruz; palet tüm uygulamaya yayılıyordu.)
        _menu.LookAndFeel.UseDefaultLookAndFeel = false;
        _menu.LookAndFeel.SetSkinStyle(DevExpress.LookAndFeel.SkinStyle.Office2019Black);
        _menu.Appearance.AccordionControl.BackColor = Renkler.Lacivert;
        _menu.Appearance.Group.Normal.ForeColor = Renkler.MenuGrup;
        _menu.Appearance.Group.Normal.Font = Fontlar.KucukKalin;
        _menu.Appearance.Item.Normal.ForeColor = Renkler.MenuYazi;
        _menu.Appearance.Item.Normal.Font = Fontlar.Menu;
        _menu.Appearance.Item.Hovered.ForeColor = Color.White;
        _menu.Appearance.Item.Hovered.Font = Fontlar.Menu;
        _menu.Appearance.Item.Pressed.ForeColor = Color.White;
        _menu.Appearance.Item.Pressed.Font = new Font("Segoe UI Semibold", 10.75f);
        _menu.Appearance.Item.Hovered.BackColor = Renkler.LacivertAcik;
        _menu.Appearance.Item.Pressed.BackColor = Renkler.LacivertAcik;

        MenuyuDoldur();
        _menu.ElementClick += (_, e) =>
        {
            if (e.Element.Tag is SayfaTuru tur)
                SayfaAc(tur);
        };

        sol.Controls.Add(_menu);
        sol.Controls.Add(MarkaSeridiOlustur());
        sol.Controls.Add(KullaniciSeridiOlustur());
        return sol;
    }

    private void MenuyuDoldur()
    {
        var magaza = MenuGrubu("MAĞAZA");
        MenuOgesi(magaza, SayfaTuru.OzetPaneli, "Özet Paneli", SvgIkonlar.Panel());
        MenuOgesi(magaza, SayfaTuru.Urunler, "Ürünler", SvgIkonlar.Cip());
        MenuOgesi(magaza, SayfaTuru.Karsilastir, "Karşılaştır", SvgIkonlar.Karsilastir());
        MenuOgesi(magaza, SayfaTuru.SanalKasa, "Sanal Kasa", SvgIkonlar.Kasa());
        MenuOgesi(magaza, SayfaTuru.Musteriler, "Müşteriler", SvgIkonlar.Musteri());
        MenuOgesi(magaza, SayfaTuru.SatisGecmisi, "Satış Geçmişi", SvgIkonlar.Fis());

        var yapayZeka = MenuGrubu("YAPAY ZEKA");
        MenuOgesi(yapayZeka, SayfaTuru.CekirdekZeka, "Çekirdek Zekâ", SvgIkonlar.CekirdekZeka());
        MenuOgesi(yapayZeka, SayfaTuru.YorumAnalizi, "Yorum Analizi", SvgIkonlar.Yorum());

        // Rol yetkisi: yönetim bölümünü sadece admin görür
        if (Oturum.AdminMi)
        {
            var yonetim = MenuGrubu("YÖNETİM");
            MenuOgesi(yonetim, SayfaTuru.Kullanicilar, "Kullanıcılar", SvgIkonlar.Kullanicilar());
        }

        // Öğeler eklendikten sonra tüm grupları açık göster
        foreach (AccordionControlElement grup in _menu.Elements)
            grup.Expanded = true;
    }

    private AccordionControlElement MenuGrubu(string baslik)
    {
        var grup = new AccordionControlElement { Text = baslik, Style = ElementStyle.Group, Expanded = true };
        _menu.Elements.Add(grup);
        return grup;
    }

    private void MenuOgesi(AccordionControlElement grup, SayfaTuru tur, string metin, SvgImage ikon)
    {
        var oge = new AccordionControlElement { Text = metin, Style = ElementStyle.Item, Tag = tur };
        oge.ImageOptions.SvgImage = ikon;
        oge.ImageOptions.SvgImageSize = new Size(20, 20);
        grup.Elements.Add(oge);
        _menuOgeleri[tur] = oge;
    }

    private Control MarkaSeridiOlustur()
    {
        var serit = new Panel { Dock = DockStyle.Top, Height = Px(68), BackColor = Renkler.Lacivert };

        var logo = new SvgImageBox { SvgImage = SvgIkonlar.Logo, SizeMode = SvgImageSizeMode.Zoom, Size = new Size(Px(32), Px(32)), Location = new Point(Px(16), Px(18)), BackColor = Renkler.Lacivert };

        var marka = new LabelControl { Text = "YONGA", Location = new Point(Px(56), Px(14)) };
        marka.Appearance.Font = new Font("Segoe UI Semibold", 14f);
        marka.Appearance.ForeColor = Color.White;

        var altYazi = new LabelControl { Text = "Donanım && Sistem", Location = new Point(Px(57), Px(40)) };
        altYazi.Appearance.Font = Fontlar.Kucuk;
        altYazi.Appearance.ForeColor = Renkler.MenuGrup;

        serit.Controls.AddRange(new Control[] { logo, marka, altYazi });
        return serit;
    }

    private Control KullaniciSeridiOlustur()
    {
        var kullanici = Oturum.AktifKullanici;
        var serit = new Panel { Dock = DockStyle.Bottom, Height = Px(64), BackColor = Renkler.Lacivert };
        serit.Paint += (_, e) =>
        {
            using var kalem = new Pen(Renkler.LacivertCizgi);
            e.Graphics.DrawLine(kalem, 0, 0, serit.Width, 0);
        };

        var avatar = new LabelControl
        {
            Text = Bicim.BasHarfler(kullanici?.AdSoyad),
            AutoSizeMode = LabelAutoSizeMode.None,
            Size = new Size(Px(34), Px(34)),
            Location = new Point(Px(14), Px(15))
        };
        avatar.Appearance.Font = Fontlar.Kalin;
        avatar.Appearance.BackColor = Oturum.AdminMi ? Renkler.Turkuaz : Renkler.Yesil;
        avatar.Appearance.ForeColor = Renkler.Lacivert;
        avatar.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
        avatar.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;

        var ad = new LabelControl { Text = kullanici?.AdSoyad ?? "", Location = new Point(Px(58), Px(14)) };
        ad.Appearance.Font = Fontlar.Kalin;
        ad.Appearance.ForeColor = Color.White;

        var rol = new LabelControl { Text = Oturum.AdminMi ? "Yönetici" : "Satış personeli", Location = new Point(Px(58), Px(34)) };
        rol.Appearance.Font = Fontlar.Kucuk;
        rol.Appearance.ForeColor = Renkler.MenuGrup;

        var cikis = new SimpleButton
        {
            Size = new Size(Px(34), Px(34)),
            Location = new Point(Px(194), Px(15)),
            Cursor = Cursors.Hand,
            PaintStyle = DevExpress.XtraEditors.Controls.PaintStyles.Light,
            ToolTip = "Oturumu kapat"
        };
        cikis.ImageOptions.SvgImage = SvgIkonlar.Cikis();
        cikis.ImageOptions.SvgImageSize = new Size(18, 18);
        cikis.Click += (_, _) => OturumuKapat();

        serit.Controls.AddRange(new Control[] { avatar, ad, rol, cikis });
        return serit;
    }

    // ------------------------------------------------------------------ Gezinme

    /// <summary>İstenen sayfayı gösterir; ilk kez açılıyorsa oluşturur.</summary>
    public void SayfaAc(SayfaTuru tur)
    {
        if (!_acikSayfalar.TryGetValue(tur, out var sayfa))
        {
            sayfa = SayfaOlustur(tur);
            sayfa.SayfaAcIstendi += (_, hedef) => SayfaAc(hedef);
            _acikSayfalar[tur] = sayfa;
            _icerik.Controls.Add(sayfa);
        }

        foreach (var diger in _acikSayfalar.Values)
            diger.Visible = diger == sayfa;

        sayfa.Yenile();
        Text = $"YONGA · {sayfa.Baslik}";

        if (_menuOgeleri.TryGetValue(tur, out var oge))
            _menu.SelectedElement = oge;
    }

    /// <summary>Fabrika metodu: her sayfa türü için ilgili sayfa nesnesini üretir.</summary>
    private static SayfaBase SayfaOlustur(SayfaTuru tur) => tur switch
    {
        SayfaTuru.OzetPaneli => new OzetPaneliSayfasi(),
        SayfaTuru.Urunler => new UrunlerSayfasi(),
        SayfaTuru.Karsilastir => new KarsilastirSayfasi(),
        SayfaTuru.SanalKasa => new SanalKasaSayfasi(),
        SayfaTuru.Musteriler => new MusterilerSayfasi(),
        SayfaTuru.SatisGecmisi => new SatisGecmisiSayfasi(),
        SayfaTuru.CekirdekZeka => new CekirdekZekaSayfasi(),
        SayfaTuru.YorumAnalizi => new YorumAnaliziSayfasi(),
        SayfaTuru.Kullanicilar => new KullanicilarSayfasi(),
        _ => throw new ArgumentOutOfRangeException(nameof(tur))
    };

    private void OturumuKapat()
    {
        if (!Mesaj.Onay("Oturumu kapatmak istiyor musun?", "Çıkış"))
            return;

        Oturum.Kapat();
        OturumKapatildi = true;
        Close();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _bilesenler.Dispose();
        base.Dispose(disposing);
    }
}
