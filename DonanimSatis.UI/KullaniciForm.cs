using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DonanimSatis.BLL.Servisler;
using DonanimSatis.Entities.Concrete;
using DonanimSatis.Entities.Enums;
using DonanimSatis.UI.Tema;

namespace DonanimSatis.UI;

/// <summary>Yeni personel hesabı açma penceresi (sadece yönetici).</summary>
public class KullaniciForm : XtraForm
{
    private readonly KullaniciServisi _kullaniciServisi = new();

    private readonly TextEdit _kullaniciAdi = new();
    private readonly TextEdit _adSoyad = new();
    private readonly RadioGroup _rol = new();
    private readonly TextEdit _sifre = new();
    private readonly TextEdit _sifreTekrar = new();

    public KullaniciForm()
    {
        Text = "Yeni kullanıcı";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(460, 340);

        _rol.Properties.Items.Add(new RadioGroupItem(KullaniciRol.SatisPersoneli, "Satış personeli"));
        _rol.Properties.Items.Add(new RadioGroupItem(KullaniciRol.Admin, "Yönetici"));
        _rol.Properties.Columns = 2;
        _rol.EditValue = KullaniciRol.SatisPersoneli;
        _sifre.Properties.UseSystemPasswordChar = true;
        _sifreTekrar.Properties.UseSystemPasswordChar = true;

        var tablo = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(18, 16, 18, 8) };
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        Satir(tablo, "Kullanıcı adı", _kullaniciAdi);
        Satir(tablo, "Ad soyad", _adSoyad);
        Satir(tablo, "Rol", _rol, 34);
        Satir(tablo, "Şifre", _sifre);
        Satir(tablo, "Şifre (tekrar)", _sifreTekrar);

        var alt = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 56, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(14, 10, 14, 10) };
        var kaydet = new SimpleButton { Text = "Kaydet", Size = new Size(110, 34) };
        kaydet.Appearance.Font = Fontlar.Kalin;
        kaydet.Appearance.BackColor = Renkler.Mavi;
        kaydet.Appearance.ForeColor = Color.White;
        kaydet.Click += (_, _) => Kaydet();
        var vazgec = new SimpleButton { Text = "Vazgeç", Size = new Size(100, 34), DialogResult = DialogResult.Cancel };
        alt.Controls.Add(kaydet);
        alt.Controls.Add(vazgec);

        Controls.Add(tablo);
        Controls.Add(alt);
        AcceptButton = kaydet;
        CancelButton = vazgec;
    }

    private static void Satir(TableLayoutPanel tablo, string etiket, Control duzenleyici, int yukseklik = 30)
    {
        var lbl = new LabelControl { Text = etiket, Padding = new Padding(0, 6, 0, 0) };
        lbl.Appearance.Font = Fontlar.Normal;
        duzenleyici.Dock = DockStyle.Fill;
        duzenleyici.Margin = new Padding(0, 3, 0, 3);
        tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, yukseklik + 6));
        tablo.Controls.Add(lbl);
        tablo.Controls.Add(duzenleyici);
    }

    private void Kaydet()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(_adSoyad.Text))
                throw new ArgumentException("Ad soyad boş olamaz.");
            if (_sifre.Text != _sifreTekrar.Text)
                throw new ArgumentException("Şifreler birbirini tutmuyor.");

            var kullanici = new Kullanici
            {
                KullaniciAdi = _kullaniciAdi.Text,
                AdSoyad = _adSoyad.Text.Trim(),
                Rol = _rol.EditValue is KullaniciRol rol ? rol : KullaniciRol.SatisPersoneli,
                Aktif = true
            };

            // Şifre KullaniciServisi'nde SHA256 ile hash'lenir; düz hâli hiçbir yerde saklanmaz
            _kullaniciServisi.KullaniciEkle(kullanici, _sifre.Text);

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex, "Kullanıcı eklenemedi");
        }
    }
}
