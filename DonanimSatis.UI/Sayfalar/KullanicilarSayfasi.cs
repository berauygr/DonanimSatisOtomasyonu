using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DonanimSatis.BLL.Servisler;
using DonanimSatis.Entities.Concrete;
using DonanimSatis.Entities.Enums;
using DonanimSatis.UI.Tema;
using static DonanimSatis.UI.Tema.Olcek;

namespace DonanimSatis.UI.Sayfalar;

/// <summary>Kullanıcı tablosunun bir satırı.</summary>
public class KullaniciSatiri
{
    public KullaniciSatiri(Kullanici kullanici, int satisSayisi)
    {
        Kullanici = kullanici;
        KullaniciAdi = kullanici.KullaniciAdi;
        AdSoyad = kullanici.AdSoyad;
        Rol = kullanici.Rol == KullaniciRol.Admin ? "Yönetici" : "Satış personeli";
        Durum = kullanici.Aktif ? "Aktif" : "Pasif";
        SatisSayisi = satisSayisi;
    }

    public Kullanici Kullanici { get; }
    public string KullaniciAdi { get; }
    public string AdSoyad { get; }
    public string Rol { get; }
    public string Durum { get; }
    public int SatisSayisi { get; }
}

/// <summary>
/// Personel hesapları (sadece yönetici görür). Yeni hesap, şifre sıfırlama, aktif/pasif yapma ve silme.
/// Yetki kontrolü ayrıca KullaniciServisi'nde de yapılır; menü gizlense bile kural iş katmanında korunur.
/// </summary>
public class KullanicilarSayfasi : SayfaBase
{
    private readonly KullaniciServisi _kullaniciServisi = new();
    private readonly SatisServisi _satisServisi = new();

    private GridControl _tablo;
    private GridView _gorunum;

    public override string Baslik => "Kullanıcılar";

    public KullanicilarSayfasi()
    {
        var kart = new Kart("Personel hesapları", "şifreler SHA256 ile saklanır");

        _tablo = new GridControl { Dock = DockStyle.Fill };
        _gorunum = new GridView(_tablo);
        _tablo.MainView = _gorunum;
        _gorunum.OptionsBehavior.Editable = false;
        _gorunum.OptionsView.ShowGroupPanel = false;
        _gorunum.OptionsView.ShowIndicator = false;
        _gorunum.OptionsSelection.EnableAppearanceFocusedCell = false;
        _gorunum.RowHeight = 32;

        _gorunum.Columns.AddVisible(nameof(KullaniciSatiri.KullaniciAdi), "Kullanıcı adı").Width = 140;
        _gorunum.Columns.AddVisible(nameof(KullaniciSatiri.AdSoyad), "Ad soyad").Width = 200;
        _gorunum.Columns.AddVisible(nameof(KullaniciSatiri.Rol), "Rol").Width = 130;
        _gorunum.Columns.AddVisible(nameof(KullaniciSatiri.Durum), "Durum").Width = 90;
        var satis = _gorunum.Columns.AddVisible(nameof(KullaniciSatiri.SatisSayisi), "Yaptığı satış");
        satis.Width = 100;
        satis.AppearanceCell.TextOptions.HAlignment = HorzAlignment.Center;

        _gorunum.RowCellStyle += (_, e) =>
        {
            if (e.Column.FieldName == nameof(KullaniciSatiri.Durum) && e.CellValue is string durum)
            {
                e.Appearance.ForeColor = durum == "Aktif" ? Renkler.YesilKoyu : Renkler.Kirmizi;
                e.Appearance.Font = Fontlar.Kalin;
            }
        };

        var butonlar = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = Px(50), Padding = new Padding(0, Px(10), 0, 0), BackColor = Renkler.Kart };
        butonlar.Controls.Add(Buton("+  Yeni kullanıcı", true, YeniKullanici));
        butonlar.Controls.Add(Buton("Şifre sıfırla", false, SifreSifirla));
        butonlar.Controls.Add(Buton("Aktif / pasif yap", false, AktiflikDegistir));
        var sil = Buton("Sil", false, Sil);
        sil.Appearance.ForeColor = Renkler.Kirmizi;
        butonlar.Controls.Add(sil);

        kart.Icerik.Controls.Add(_tablo);
        kart.Icerik.Controls.Add(butonlar);
        Controls.Add(kart);

        var baslik = new LabelControl { Text = "Kullanıcılar", Dock = DockStyle.Top, Padding = new Padding(Px(6), Px(6), 0, Px(10)) };
        baslik.Appearance.Font = Fontlar.SayfaBaslik;
        baslik.Appearance.ForeColor = Renkler.Yazi;
        Controls.Add(baslik);
    }

    private static SimpleButton Buton(string metin, bool birincil, Action islem)
    {
        var buton = new SimpleButton { Text = metin, Height = Px(34), Width = Px(150), Margin = new Padding(0, 0, Px(8), 0), Cursor = Cursors.Hand };
        if (birincil)
        {
            buton.Appearance.Font = Fontlar.Kalin;
            buton.Appearance.BackColor = Renkler.Mavi;
            buton.Appearance.ForeColor = Color.White;
        }
        buton.Click += (_, _) => islem();
        return buton;
    }

    private Kullanici Secili => (_gorunum.GetFocusedRow() as KullaniciSatiri)?.Kullanici;

    public override void Yenile()
    {
        try
        {
            var satislar = _satisServisi.Listele();
            _tablo.DataSource = _kullaniciServisi.Listele()
                .Select(k => new KullaniciSatiri(k, satislar.Count(s => s.KullaniciId == k.Id)))
                .ToList();
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex, "Kullanıcılar yüklenemedi");
        }
    }

    private void YeniKullanici()
    {
        using var form = new KullaniciForm();
        if (form.ShowDialog(FindForm()) == DialogResult.OK) Yenile();
    }

    private void SifreSifirla()
    {
        var kullanici = Secili;
        if (kullanici == null) return;

        // DevExpress'in hazır giriş kutusu; şifre yıldızlı görünsün diye özel düzenleyici veriyoruz
        var duzenleyici = new TextEdit();
        duzenleyici.Properties.UseSystemPasswordChar = true;
        var args = new XtraInputBoxArgs
        {
            Caption = "Şifre sıfırla",
            Prompt = $"{kullanici.AdSoyad} için yeni şifre (en az 6 karakter):",
            Editor = duzenleyici,
            DefaultResponse = ""
        };
        if (XtraInputBox.Show(args) is not string yeniSifre) return;

        try
        {
            _kullaniciServisi.SifreSifirla(kullanici.Id, yeniSifre);
            Mesaj.Bilgi("Şifre güncellendi.");
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
    }

    private void AktiflikDegistir()
    {
        var kullanici = Secili;
        if (kullanici == null) return;
        try
        {
            _kullaniciServisi.AktiflikDegistir(kullanici.Id);
            Yenile();
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
    }

    private void Sil()
    {
        var kullanici = Secili;
        if (kullanici == null) return;
        if (!Mesaj.Onay($"{kullanici.AdSoyad} hesabı silinsin mi?\n(Satış yapmış personel silinemez; onun yerine pasif yapın.)", "Kullanıcıyı sil")) return;
        try
        {
            _kullaniciServisi.Sil(kullanici.Id);
            Yenile();
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
    }
}
