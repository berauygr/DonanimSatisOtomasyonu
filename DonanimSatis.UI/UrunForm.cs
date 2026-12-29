using System.ComponentModel.DataAnnotations;
using System.Reflection;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DonanimSatis.BLL.Servisler;
using DonanimSatis.Entities.Concrete;
using DonanimSatis.UI.Tema;
using static DonanimSatis.UI.Tema.Olcek;

namespace DonanimSatis.UI;

/// <summary>
/// Ürün ekleme / düzenleme penceresi.
/// Ortak alanlar (marka, ad, fiyat, stok, açıklama) sabittir. Türe özel alanlar ise
/// yansıma (reflection) ile, entity'deki [Display] etiketli property'lerden otomatik üretilir.
/// Böylece yeni bir ürün türü eklense de bu formu değiştirmek gerekmez.
/// </summary>
public class UrunForm : XtraForm
{
    /// <summary>Kategori adı → ürün sınıfı eşlemesi (yeni ürün eklerken hangi sınıftan nesne üretileceği).</summary>
    private static readonly Dictionary<string, Type> UrunTurleri = new()
    {
        ["İşlemci"] = typeof(Islemci),
        ["Anakart"] = typeof(Anakart),
        ["RAM"] = typeof(Ram),
        ["Ekran Kartı"] = typeof(EkranKarti),
        ["Depolama"] = typeof(Depolama),
        ["Güç Kaynağı"] = typeof(GucKaynagi)
    };

    private readonly UrunServisi _urunServisi = new();
    private readonly Urun _mevcut; // null ise yeni ürün

    private ComboBoxEdit _kategori;
    private LookUpEdit _marka;
    private TextEdit _ad;
    private SpinEdit _fiyat;
    private SpinEdit _stok;
    private MemoEdit _aciklama;
    private TableLayoutPanel _ozelAlanlar;

    /// <summary>Türe özel her property için oluşturulan düzenleyici.</summary>
    private readonly Dictionary<PropertyInfo, BaseEdit> _ozelDuzenleyiciler = new();

    public UrunForm(Urun mevcut)
    {
        _mevcut = mevcut;

        Text = mevcut == null ? "Yeni ürün" : "Ürünü düzenle";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(Px(500), Px(660));

        ArayuzuOlustur();
        Doldur();
    }

    // ------------------------------------------------------------------ Kurulum

    private void ArayuzuOlustur()
    {
        var ana = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(Px(18), Px(14), Px(18), Px(8)), AutoScroll = true };
        ana.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Px(170)));
        ana.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        _kategori = new ComboBoxEdit();
        _kategori.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        _kategori.Properties.Items.AddRange(UrunTurleri.Keys.ToArray());
        _kategori.SelectedIndexChanged += (_, _) => OzelAlanlariOlustur(SeciliTur);

        _marka = new LookUpEdit();
        _marka.Properties.DisplayMember = nameof(Marka.Ad);
        _marka.Properties.ValueMember = nameof(Marka.Id);
        _marka.Properties.Columns.Add(new LookUpColumnInfo(nameof(Marka.Ad), "Marka"));
        _marka.Properties.ShowHeader = false;
        _marka.Properties.NullText = "Marka seçin";

        _ad = new TextEdit();
        _fiyat = SayiDuzenleyicisi(ondalikli: true, en: 1, enCok: 1_000_000, artis: 100);
        _stok = SayiDuzenleyicisi(ondalikli: false, en: 0, enCok: 100_000, artis: 1);
        _aciklama = new MemoEdit { Height = Px(60) };

        Satir(ana, "Kategori", _kategori);
        Satir(ana, "Marka", _marka);
        Satir(ana, "Ürün adı", _ad);
        Satir(ana, "Fiyat (₺)", _fiyat);
        Satir(ana, "Stok", _stok);
        Satir(ana, "Açıklama", _aciklama, 66);

        var ayrac = new LabelControl { Text = "TÜRE ÖZEL BİLGİLER", Padding = new Padding(0, Px(14), 0, Px(4)) };
        ayrac.Appearance.Font = Fontlar.KucukKalin;
        ayrac.Appearance.ForeColor = Renkler.TurkuazKoyu;
        ana.Controls.Add(ayrac);
        ana.SetColumnSpan(ayrac, 2);

        _ozelAlanlar = new TableLayoutPanel { ColumnCount = 2, AutoSize = true, Dock = DockStyle.Top, Margin = Padding.Empty };
        _ozelAlanlar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Px(170)));
        _ozelAlanlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        ana.Controls.Add(_ozelAlanlar);
        ana.SetColumnSpan(_ozelAlanlar, 2);

        var altSerit = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = Px(56), FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(Px(14), Px(10), Px(14), Px(10)) };
        var kaydet = new SimpleButton { Text = "Kaydet", Size = new Size(Px(110), Px(34)) };
        kaydet.Appearance.Font = Fontlar.Kalin;
        kaydet.Appearance.BackColor = Renkler.Mavi;
        kaydet.Appearance.ForeColor = Color.White;
        kaydet.Click += (_, _) => Kaydet();
        var vazgec = new SimpleButton { Text = "Vazgeç", Size = new Size(Px(100), Px(34)), DialogResult = DialogResult.Cancel };
        altSerit.Controls.Add(kaydet);
        altSerit.Controls.Add(vazgec);

        Controls.Add(ana);
        Controls.Add(altSerit);
        AcceptButton = kaydet;
        CancelButton = vazgec;
    }

    private static void Satir(TableLayoutPanel tablo, string etiket, Control duzenleyici, int yukseklik = 30)
    {
        var lbl = new LabelControl { Text = etiket, Padding = new Padding(0, Px(6), 0, 0) };
        lbl.Appearance.Font = Fontlar.Normal;
        lbl.Appearance.ForeColor = Renkler.Yazi;

        duzenleyici.Dock = DockStyle.Fill;
        duzenleyici.Margin = new Padding(0, Px(3), 0, Px(3));
        tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, Px(yukseklik + 6)));
        tablo.Controls.Add(lbl);
        tablo.Controls.Add(duzenleyici);
    }

    private static SpinEdit SayiDuzenleyicisi(bool ondalikli, decimal en, decimal enCok, decimal artis)
    {
        var spin = new SpinEdit();
        spin.Properties.IsFloatValue = ondalikli;
        spin.Properties.MinValue = en;
        spin.Properties.MaxValue = enCok;
        spin.Properties.Increment = artis;
        return spin;
    }

    private Type SeciliTur => _kategori.EditValue is string ad && UrunTurleri.TryGetValue(ad, out var tur) ? tur : null;

    /// <summary>
    /// Seçilen ürün türünün kendi property'lerini (DeclaredOnly) bulur ve her biri için
    /// türüne uygun bir düzenleyici üretir: string → metin kutusu, int/double → sayı, bool → onay kutusu, enum → açılır liste.
    /// </summary>
    private void OzelAlanlariOlustur(Type tur)
    {
        _ozelAlanlar.SuspendLayout();
        _ozelAlanlar.Controls.Clear();
        _ozelAlanlar.RowStyles.Clear();
        _ozelDuzenleyiciler.Clear();

        if (tur != null)
        {
            var ozellikler = tur.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                .Where(p => p.CanWrite && p.GetCustomAttribute<DisplayAttribute>() != null)
                .OrderBy(p => p.GetCustomAttribute<DisplayAttribute>().GetOrder() ?? 0);

            foreach (var ozellik in ozellikler)
            {
                var duzenleyici = DuzenleyiciOlustur(ozellik.PropertyType);
                _ozelDuzenleyiciler[ozellik] = duzenleyici;
                Satir(_ozelAlanlar, ozellik.GetCustomAttribute<DisplayAttribute>().GetName(), duzenleyici);
            }
        }

        _ozelAlanlar.ResumeLayout();
    }

    private static BaseEdit DuzenleyiciOlustur(Type tip)
    {
        if (tip == typeof(bool))
            return new CheckEdit { Text = "Evet" };

        if (tip == typeof(int))
            return SayiDuzenleyicisi(false, 0, 100_000, 1);

        if (tip == typeof(double) || tip == typeof(decimal))
            return SayiDuzenleyicisi(true, 0, 100_000, 0.1m);

        if (tip.IsEnum)
        {
            var liste = new ComboBoxEdit();
            liste.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            foreach (var deger in Enum.GetValues(tip))
                liste.Properties.Items.Add(deger);
            liste.SelectedIndex = 0;
            return liste;
        }

        return new TextEdit();
    }

    // ------------------------------------------------------------------ Veri

    private void Doldur()
    {
        try
        {
            _marka.Properties.DataSource = new MarkaServisi().Listele();
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex, "Markalar yüklenemedi");
        }

        if (_mevcut == null)
        {
            _kategori.SelectedIndex = 0;
            _stok.Value = 10;
            return;
        }

        // Düzenlemede ürünün türü değiştirilemez (farklı sınıf olurdu)
        _kategori.EditValue = _mevcut.KategoriAdi;
        _kategori.Enabled = false;
        OzelAlanlariOlustur(_mevcut.GetType());

        _marka.EditValue = _mevcut.MarkaId;
        _ad.Text = _mevcut.Ad;
        _fiyat.Value = _mevcut.Fiyat;
        _stok.Value = _mevcut.Stok;
        _aciklama.Text = _mevcut.Aciklama;

        foreach (var (ozellik, duzenleyici) in _ozelDuzenleyiciler)
        {
            var deger = ozellik.GetValue(_mevcut);
            switch (duzenleyici)
            {
                case CheckEdit onay: onay.Checked = (bool)deger; break;
                case SpinEdit sayi: sayi.Value = Convert.ToDecimal(deger); break;
                default: duzenleyici.EditValue = deger; break;
            }
        }
    }

    private void Kaydet()
    {
        try
        {
            if (_marka.EditValue is not int markaId)
                throw new ArgumentException("Lütfen bir marka seçin.");

            // Yeni üründe seçilen türden nesne oluşturulur (Activator), düzenlemede mevcut nesne kullanılır
            var urun = _mevcut ?? (Urun)Activator.CreateInstance(SeciliTur);

            // Bu atamalar entity'deki doğrulamaya takılırsa ArgumentException fırlar (kapsülleme)
            urun.Ad = _ad.Text;
            urun.Fiyat = _fiyat.Value;
            urun.Stok = (int)_stok.Value;
            urun.Aciklama = string.IsNullOrWhiteSpace(_aciklama.Text) ? null : _aciklama.Text.Trim();
            urun.MarkaId = markaId;
            urun.Marka = null; // ilişki Id üzerinden kurulur

            foreach (var (ozellik, duzenleyici) in _ozelDuzenleyiciler)
                ozellik.SetValue(urun, DegeriOku(duzenleyici, ozellik.PropertyType));

            if (_mevcut == null)
                _urunServisi.Ekle(urun);
            else
                _urunServisi.Guncelle(urun);

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex, "Ürün kaydedilemedi");
        }
    }

    private static object DegeriOku(BaseEdit duzenleyici, Type tip) => duzenleyici switch
    {
        CheckEdit onay => onay.Checked,
        SpinEdit sayi when tip == typeof(int) => (int)sayi.Value,
        SpinEdit sayi when tip == typeof(double) => (double)sayi.Value,
        SpinEdit sayi => sayi.Value,
        _ when tip.IsEnum => duzenleyici.EditValue,
        _ => string.IsNullOrWhiteSpace(duzenleyici.Text) ? null : duzenleyici.Text.Trim()
    };
}
