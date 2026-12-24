using DevExpress.XtraEditors;
using DonanimSatis.BLL.Exceptions;
using DonanimSatis.BLL.Servisler;
using DonanimSatis.UI.Tema;

namespace DonanimSatis.UI;

/// <summary>
/// Personel giriş ekranı. Sol tarafta marka alanı, sağda kullanıcı adı ve şifre.
/// Giriş başarılıysa DialogResult.OK ile kapanır; oturum bilgisi BLL'deki Oturum sınıfında tutulur.
/// </summary>
public class GirisForm : XtraForm
{
    private readonly KullaniciServisi _kullaniciServisi = new();

    private TextEdit _kullaniciAdi;
    private TextEdit _sifre;
    private LabelControl _hata;
    private SimpleButton _girisButonu;

    public GirisForm()
    {
        Text = "YONGA · Personel girişi";
        ClientSize = new Size(820, 500);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;

        Controls.Add(GirisAlaniOlustur());
        Controls.Add(MarkaAlaniOlustur());

        AcceptButton = _girisButonu;
        Shown += (_, _) => _kullaniciAdi.Focus();
    }

    private Control MarkaAlaniOlustur()
    {
        var alan = new Panel { Dock = DockStyle.Left, Width = 340, BackColor = Renkler.Lacivert };

        var logo = new SvgImageBox { SvgImage = SvgIkonlar.Logo, SizeMode = SvgImageSizeMode.Zoom, Size = new Size(44, 44), Location = new Point(36, 40), BackColor = Renkler.Lacivert };

        var marka = new LabelControl { Text = "YONGA", Location = new Point(92, 40) };
        marka.Appearance.Font = new Font("Segoe UI Semibold", 20f);
        marka.Appearance.ForeColor = Color.White;

        var altYazi = new LabelControl { Text = "Donanım && Sistem", Location = new Point(94, 76) };
        altYazi.Appearance.Font = Fontlar.Kucuk;
        altYazi.Appearance.ForeColor = Renkler.MenuGrup;

        var amblem = new SvgImageBox
        {
            SvgImage = SvgIkonlar.CekirdekZeka("#2DD4BF", "#0B1220"),
            SizeMode = SvgImageSizeMode.Zoom,
            Size = new Size(120, 120),
            Location = new Point(110, 160),
            BackColor = Renkler.Lacivert
        };

        var tanitim = new LabelControl
        {
            Text = "Çekirdek Zekâ ile sistem toplamak artık çok kolay.\nUyumluluk, güç ve ısı hesabı tek ekranda.",
            AutoSizeMode = LabelAutoSizeMode.None,
            Size = new Size(280, 70),
            Location = new Point(30, 304)
        };
        tanitim.Appearance.Font = Fontlar.Normal;
        tanitim.Appearance.ForeColor = Renkler.MenuYazi;
        tanitim.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
        tanitim.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;

        var surum = new LabelControl { Text = "NTP Dönem Projesi · 2026", Location = new Point(36, 456) };
        surum.Appearance.Font = Fontlar.Kucuk;
        surum.Appearance.ForeColor = Renkler.MenuGrup;

        alan.Controls.AddRange(new Control[] { logo, marka, altYazi, amblem, tanitim, surum });
        return alan;
    }

    private Control GirisAlaniOlustur()
    {
        var alan = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
        const int x = 60;
        const int genislik = 360;

        var baslik = new LabelControl { Text = "Hoş geldin", Location = new Point(x, 64) };
        baslik.Appearance.Font = new Font("Segoe UI Semibold", 22f);
        baslik.Appearance.ForeColor = Renkler.Yazi;

        var aciklama = new LabelControl { Text = "Devam etmek için personel hesabınla giriş yap.", Location = new Point(x, 110) };
        aciklama.Appearance.Font = Fontlar.Normal;
        aciklama.Appearance.ForeColor = Renkler.YaziSoluk;

        var kullaniciEtiketi = AlanEtiketi("Kullanıcı adı", x, 160);
        _kullaniciAdi = new TextEdit { Location = new Point(x, 182), Size = new Size(genislik, 34) };
        _kullaniciAdi.Properties.Appearance.Font = new Font("Segoe UI", 11f);
        _kullaniciAdi.Properties.AutoHeight = false;

        var sifreEtiketi = AlanEtiketi("Şifre", x, 230);
        _sifre = new TextEdit { Location = new Point(x, 252), Size = new Size(genislik, 34) };
        _sifre.Properties.UseSystemPasswordChar = true;
        _sifre.Properties.Appearance.Font = new Font("Segoe UI", 11f);
        _sifre.Properties.AutoHeight = false;

        _hata = new LabelControl
        {
            AutoSizeMode = LabelAutoSizeMode.None,
            Size = new Size(genislik, 22),
            Location = new Point(x, 294),
            Visible = false
        };
        _hata.Appearance.Font = Fontlar.Normal;
        _hata.Appearance.ForeColor = Renkler.Kirmizi;

        _girisButonu = new SimpleButton { Text = "Giriş yap", Location = new Point(x, 322), Size = new Size(genislik, 42), Cursor = Cursors.Hand };
        _girisButonu.Appearance.Font = new Font("Segoe UI Semibold", 11f);
        _girisButonu.Appearance.BackColor = Renkler.Mavi;
        _girisButonu.Appearance.ForeColor = Color.White;
        _girisButonu.Click += (_, _) => GirisYap();

        // Hocaya demo yaparken kolaylık olsun diye örnek hesaplar ekranda yazıyor
        var demo = new LabelControl
        {
            Text = "Demo hesaplar:  admin / admin123  ·  satis / satis123",
            Location = new Point(x, 384)
        };
        demo.Appearance.Font = Fontlar.Kucuk;
        demo.Appearance.ForeColor = Renkler.YaziSoluk;

        alan.Controls.AddRange(new Control[] { baslik, aciklama, kullaniciEtiketi, _kullaniciAdi, sifreEtiketi, _sifre, _hata, _girisButonu, demo });
        return alan;
    }

    private static LabelControl AlanEtiketi(string metin, int x, int y)
    {
        var etiket = new LabelControl { Text = metin, Location = new Point(x, y) };
        etiket.Appearance.Font = Fontlar.Kalin;
        etiket.Appearance.ForeColor = Renkler.Yazi;
        return etiket;
    }

    private void GirisYap()
    {
        _hata.Visible = false;
        try
        {
            _kullaniciServisi.GirisYap(_kullaniciAdi.Text, _sifre.Text);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (ValidationException ex)
        {
            _hata.Text = ex.Message;
            _hata.Visible = true;
            _sifre.Text = "";
            _sifre.Focus();
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex, "Giriş yapılamadı");
        }
    }
}
