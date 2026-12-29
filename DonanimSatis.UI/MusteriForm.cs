using DevExpress.XtraEditors;
using DonanimSatis.BLL.Servisler;
using DonanimSatis.Entities.Concrete;
using DonanimSatis.UI.Tema;
using static DonanimSatis.UI.Tema.Olcek;

namespace DonanimSatis.UI;

/// <summary>Müşteri ekleme / düzenleme penceresi.</summary>
public class MusteriForm : XtraForm
{
    private readonly MusteriServisi _musteriServisi = new();
    private readonly Musteri _mevcut;

    private readonly TextEdit _ad = new();
    private readonly TextEdit _soyad = new();
    private readonly TextEdit _telefon = new();
    private readonly TextEdit _eposta = new();
    private readonly MemoEdit _adres = new();

    public MusteriForm(Musteri mevcut)
    {
        _mevcut = mevcut;
        Text = mevcut == null ? "Yeni müşteri" : "Müşteriyi düzenle";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(Px(460), Px(380));

        var tablo = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(Px(18), Px(16), Px(18), Px(8)) };
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Px(110)));
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        Satir(tablo, "Ad", _ad);
        Satir(tablo, "Soyad", _soyad);
        Satir(tablo, "Telefon", _telefon);
        Satir(tablo, "E-posta", _eposta);
        Satir(tablo, "Adres", _adres, 70);
        _telefon.Properties.NullValuePrompt = "05xx xxx xx xx";

        var alt = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = Px(56), FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(Px(14), Px(10), Px(14), Px(10)) };
        var kaydet = new SimpleButton { Text = "Kaydet", Size = new Size(Px(110), Px(34)) };
        kaydet.Appearance.Font = Fontlar.Kalin;
        kaydet.Appearance.BackColor = Renkler.Mavi;
        kaydet.Appearance.ForeColor = Color.White;
        kaydet.Click += (_, _) => Kaydet();
        var vazgec = new SimpleButton { Text = "Vazgeç", Size = new Size(Px(100), Px(34)), DialogResult = DialogResult.Cancel };
        alt.Controls.Add(kaydet);
        alt.Controls.Add(vazgec);

        Controls.Add(tablo);
        Controls.Add(alt);
        AcceptButton = kaydet;
        CancelButton = vazgec;

        if (mevcut != null)
        {
            _ad.Text = mevcut.Ad;
            _soyad.Text = mevcut.Soyad;
            _telefon.Text = Bicim.Telefon(mevcut.Telefon);
            _eposta.Text = mevcut.Eposta;
            _adres.Text = mevcut.Adres;
        }
    }

    private static void Satir(TableLayoutPanel tablo, string etiket, Control duzenleyici, int yukseklik = 30)
    {
        var lbl = new LabelControl { Text = etiket, Padding = new Padding(0, Px(6), 0, 0) };
        lbl.Appearance.Font = Fontlar.Normal;
        duzenleyici.Dock = DockStyle.Fill;
        duzenleyici.Margin = new Padding(0, Px(3), 0, Px(3));
        tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, Px(yukseklik + 6)));
        tablo.Controls.Add(lbl);
        tablo.Controls.Add(duzenleyici);
    }

    private void Kaydet()
    {
        try
        {
            // Entity'deki doğrulama (boş ad, geçersiz e-posta) ArgumentException fırlatır;
            // telefon biçimi ve e-posta tekrarını ise MusteriServisi kontrol eder.
            var musteri = _mevcut ?? new Musteri();
            musteri.Ad = _ad.Text;
            musteri.Soyad = _soyad.Text;
            musteri.Telefon = string.IsNullOrWhiteSpace(_telefon.Text) ? null : _telefon.Text;
            musteri.Eposta = string.IsNullOrWhiteSpace(_eposta.Text) ? null : _eposta.Text;
            musteri.Adres = string.IsNullOrWhiteSpace(_adres.Text) ? null : _adres.Text.Trim();

            if (_mevcut == null)
                _musteriServisi.Ekle(musteri);
            else
                _musteriServisi.Guncelle(musteri);

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex, "Müşteri kaydedilemedi");
        }
    }
}
