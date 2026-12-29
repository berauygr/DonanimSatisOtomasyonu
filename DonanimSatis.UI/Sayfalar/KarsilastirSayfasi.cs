using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Reflection;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DonanimSatis.BLL.Servisler;
using DonanimSatis.Entities.Concrete;
using DonanimSatis.UI.Tema;
using static DonanimSatis.UI.Tema.Olcek;

namespace DonanimSatis.UI.Sayfalar;

/// <summary>
/// Ürün karşılaştırma: aynı kategoriden en fazla üç ürün yan yana. Satırlar ortak bilgiler (fiyat, stok, puan)
/// ve türe özel özelliklerdir; türe özel satırlar entity'deki [Display] etiketlerinden reflection ile çıkarılır.
/// Her satırda en iyi değer yeşil yazılır. Çekirdek Zekâ hangisinin kime uygun olduğunu yorumlar.
/// </summary>
public class KarsilastirSayfasi : SayfaBase
{
    private static readonly string[] Kategoriler = { "İşlemci", "Anakart", "RAM", "Ekran Kartı", "Depolama", "Güç Kaynağı" };

    /// <summary>Bu satırlarda küçük değer daha iyidir (diğer sayısal satırlarda büyük değer).</summary>
    private static readonly HashSet<string> KucukIyi = new() { "Fiyat", "TDP (W)", "Önerilen güç kaynağı (W)", "GB başına fiyat" };

    private readonly UrunServisi _urunServisi = new();
    private readonly YorumServisi _yorumServisi = new();
    private readonly CekirdekZekaServisi _zeka = new();

    private List<Urun> _urunler = new();
    private List<Yorum> _yorumlar = new();
    private string _kategori = "Ekran Kartı";

    private readonly LookUpEdit[] _seciciler = new LookUpEdit[3];
    private GridControl _tablo;
    private GridView _gorunum;
    private double?[,] _sayisal = new double?[0, 0]; // en iyi değeri boyamak için satır x ürün
    private LabelControl _yorum;
    private SimpleButton _sorButonu;
    private FlowLayoutPanel _kasaButonlari;

    public override string Baslik => "Karşılaştır";

    public KarsilastirSayfasi()
    {
        var govde = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Margin = Padding.Empty };
        govde.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        govde.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Px(380)));
        govde.Controls.Add(TabloOlustur(), 0, 0);
        govde.Controls.Add(ZekaOlustur(), 1, 0);
        Controls.Add(govde);
        Controls.Add(UstSeritOlustur());
    }

    // ------------------------------------------------------------------ Kurulum

    private Control UstSeritOlustur()
    {
        var serit = new Panel { Dock = DockStyle.Top, Height = Px(140), Padding = new Padding(Px(6), Px(4), Px(6), 0) };

        var baslik = new LabelControl { Text = "Karşılaştır", Location = new Point(Px(6), Px(6)) };
        baslik.Appearance.Font = Fontlar.SayfaBaslik;
        baslik.Appearance.ForeColor = Renkler.Yazi;
        var aciklama = new LabelControl { Text = "Aynı kategoriden en fazla üç ürünü yan yana koy; her satırdaki en iyi değer yeşil görünür.", Location = new Point(Px(150), Px(17)) };
        aciklama.Appearance.ForeColor = Renkler.YaziSoluk;

        // GrowAndShrink: panel düğmeler kadar küçülsün. (Varsayılan GrowOnly'de 100 px yüksek kalıp alttaki seçicileri örtüyordu.)
        var filtreler = new FlowLayoutPanel { Location = new Point(Px(6), Px(52)), AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = false };
        foreach (var kategori in Kategoriler)
        {
            var dugme = new CheckButton
            {
                Text = kategori,
                GroupIndex = 3,
                Checked = kategori == _kategori,
                Height = Px(30),
                Width = TextRenderer.MeasureText(kategori, Fontlar.Normal).Width + Px(30),
                Margin = new Padding(0, 0, Px(6), 0),
                Cursor = Cursors.Hand
            };
            dugme.CheckedChanged += (_, _) =>
            {
                if (!dugme.Checked) return;
                _kategori = kategori;
                SecicileriDoldur(varsayilanSec: true);
            };
            filtreler.Controls.Add(dugme);
        }

        // Seçicileri otomatik yerleşim paneli yerine sabit konumlara koyuyoruz (panel seçili kutuları daraltıyordu)
        for (var i = 0; i < _seciciler.Length; i++)
        {
            var secici = new LookUpEdit { Location = new Point(Px(6 + i * 310), Px(96)), Size = new Size(Px(300), Px(30)) };
            secici.Properties.AutoHeight = false;
            secici.Properties.DisplayMember = "Ad";
            secici.Properties.ValueMember = "Id";
            secici.Properties.Columns.Add(new LookUpColumnInfo("Ad", "Ürün"));
            secici.Properties.Columns.Add(new LookUpColumnInfo("Fiyat", "Fiyat", 70));
            secici.Properties.ShowHeader = false;
            secici.Properties.NullText = $"{i + 1}. ürünü seç";
            secici.Properties.AllowNullInput = DefaultBoolean.True;
            secici.EditValueChanged += (_, _) => Karsilastir();
            _seciciler[i] = secici;
        }

        serit.Controls.AddRange(new Control[] { baslik, aciklama, filtreler });
        serit.Controls.AddRange(_seciciler);
        foreach (var secici in _seciciler)
            secici.BringToFront(); // yine de bir şey üstlerine binmesin
        return serit;
    }

    private Control TabloOlustur()
    {
        var kart = new Kart("Yan yana");

        _tablo = new GridControl { Dock = DockStyle.Fill };
        _gorunum = new GridView(_tablo);
        _tablo.MainView = _gorunum;
        _gorunum.OptionsBehavior.Editable = false;
        _gorunum.OptionsView.ShowGroupPanel = false;
        _gorunum.OptionsView.ShowIndicator = false;
        _gorunum.OptionsCustomization.AllowSort = false;
        _gorunum.OptionsCustomization.AllowFilter = false;
        _gorunum.OptionsSelection.EnableAppearanceFocusedCell = false;
        _gorunum.OptionsSelection.EnableAppearanceFocusedRow = false;
        _gorunum.RowHeight = 32;

        // Her satırda en iyi değer yeşil ve kalın
        _gorunum.RowCellStyle += (_, e) =>
        {
            if (e.Column.AbsoluteIndex == 0)
            {
                e.Appearance.ForeColor = Renkler.YaziSoluk;
                return;
            }
            var satir = _gorunum.GetDataSourceRowIndex(e.RowHandle);
            var urunIndeksi = e.Column.AbsoluteIndex - 1;
            if (EnIyiMi(satir, urunIndeksi))
            {
                e.Appearance.ForeColor = Renkler.YesilKoyu;
                e.Appearance.Font = Fontlar.Kalin;
            }
        };

        _kasaButonlari = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = Px(44), Padding = new Padding(0, Px(8), 0, 0), BackColor = Renkler.Kart };

        kart.Icerik.Controls.Add(_tablo);
        kart.Icerik.Controls.Add(_kasaButonlari);
        return kart;
    }

    private Control ZekaOlustur()
    {
        var kart = new Kart("Çekirdek Zekâ: kime uygun?");
        _sorButonu = new SimpleButton { Text = "Karşılaştırmayı yorumla", Dock = DockStyle.Top, Height = Px(38), Cursor = Cursors.Hand };
        _sorButonu.Appearance.Font = Fontlar.Kalin;
        _sorButonu.Appearance.BackColor = Renkler.Turkuaz;
        _sorButonu.Appearance.ForeColor = Renkler.Lacivert;
        _sorButonu.Click += async (_, _) => await YorumlaAsync();

        _yorum = new LabelControl { Dock = DockStyle.Fill, AutoSizeMode = LabelAutoSizeMode.None, Padding = new Padding(0, Px(12), 0, 0) };
        _yorum.Appearance.Font = Fontlar.Normal;
        _yorum.Appearance.ForeColor = Renkler.YaziSoluk;
        _yorum.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
        _yorum.Appearance.TextOptions.VAlignment = VertAlignment.Top;
        _yorum.Text = "En az iki ürün seçip butona bas; Çekirdek Zekâ her ürünün kime uygun olduğunu ve fiyat/performans önerisini yazsın.";

        kart.Icerik.Controls.Add(_yorum);
        kart.Icerik.Controls.Add(_sorButonu);
        return kart;
    }

    // ------------------------------------------------------------------ Veri

    public override void Yenile()
    {
        try
        {
            _urunler = _urunServisi.Listele();
            _yorumlar = _yorumServisi.Listele();
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex, "Ürünler yüklenemedi");
            return;
        }
        SecicileriDoldur(varsayilanSec: _seciciler.All(s => s.EditValue == null));
    }

    private void SecicileriDoldur(bool varsayilanSec)
    {
        var liste = _urunler.Where(u => u.KategoriAdi == _kategori)
                            .Select(u => new { u.Id, Ad = u.ToString(), Fiyat = Bicim.Para(u.Fiyat) })
                            .ToList();

        foreach (var secici in _seciciler)
        {
            secici.Properties.DataSource = liste;
            if (varsayilanSec) secici.EditValue = null;
        }

        // Kategori değişince ilk iki ürünü hazır seç ki ekran boş kalmasın
        if (varsayilanSec)
            for (var i = 0; i < Math.Min(2, liste.Count); i++)
                _seciciler[i].EditValue = liste[i].Id;

        Karsilastir();
    }

    private List<Urun> SeciliUrunler() =>
        _seciciler.Select(s => s.EditValue is int id ? _urunler.FirstOrDefault(u => u.Id == id) : null)
                  .Where(u => u != null)
                  .Distinct()
                  .ToList();

    /// <summary>Seçili ürünlerden "Özellik | Ürün1 | Ürün2 | Ürün3" tablosunu kurar.</summary>
    private void Karsilastir()
    {
        var urunler = SeciliUrunler();
        var tablo = new DataTable();
        tablo.Columns.Add("Özellik");
        foreach (var u in urunler) tablo.Columns.Add(u.ToString());

        var sayisal = new List<double?[]>();
        void Satir(string ad, Func<Urun, object> deger, Func<Urun, double?> sayi = null, Func<object, string> bicim = null)
        {
            var hucreler = new object[urunler.Count + 1];
            var sayilar = new double?[urunler.Count];
            hucreler[0] = ad;
            for (var i = 0; i < urunler.Count; i++)
            {
                var v = deger(urunler[i]);
                hucreler[i + 1] = bicim != null ? bicim(v) : v switch { bool b => b ? "Var" : "Yok", null => "—", _ => v.ToString() };
                sayilar[i] = sayi != null ? sayi(urunler[i]) : SayiyaCevir(v);
            }
            tablo.Rows.Add(hucreler);
            sayisal.Add(sayilar);
        }

        if (urunler.Count > 0)
        {
            Satir("Fiyat", u => u.Fiyat, u => (double)u.Fiyat, v => Bicim.Para((decimal)v));
            Satir("Stok", u => u.Stok);
            Satir("Müşteri puanı", u => OrtalamaPuan(u), u => OrtalamaPuan(u), v => v is double p && p > 0 ? $"{Bicim.Puan(p)} / 5" : "yorum yok");

            // Türe özel özellikler: [Display] etiketli property'ler (UrunForm ile aynı yöntem)
            var tur = urunler[0].GetType();
            foreach (var ozellik in tur.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                                       .Where(p => p.GetCustomAttribute<DisplayAttribute>() != null)
                                       .OrderBy(p => p.GetCustomAttribute<DisplayAttribute>().GetOrder() ?? 0))
            {
                var ad = ozellik.GetCustomAttribute<DisplayAttribute>().GetName();
                Satir(ad, u => ozellik.GetValue(u));
            }

            // Bellek ve depolamada asıl karşılaştırma ölçüsü: GB başına fiyat
            if (urunler[0] is Ram or Depolama)
                Satir("GB başına fiyat", u => GbBasinaFiyat(u), u => (double?)GbBasinaFiyat(u), v => v is decimal t ? t.ToString("N1", Bicim.Turkce) + " ₺" : "—");

            Satir("Tahmini güç", u => $"{u.GucTuketimiWatt} W", u => u.GucTuketimiWatt);
        }

        _sayisal = new double?[sayisal.Count, urunler.Count];
        for (var r = 0; r < sayisal.Count; r++)
            for (var c = 0; c < urunler.Count; c++)
                _sayisal[r, c] = sayisal[r][c];
        _kucukIyiSatirlari = tablo.Rows.Cast<DataRow>().Select(r => KucukIyi.Contains(r[0].ToString()) || r[0].ToString() == "Tahmini güç").ToArray();

        _gorunum.Columns.Clear();
        _tablo.DataSource = tablo;
        _gorunum.PopulateColumns();
        // Başlığı açıkça veriyoruz; boş bırakılınca DevExpress sütun adını büyük harften bölüyor ("GeForce" → "Ge Force")
        for (var i = 0; i < _gorunum.Columns.Count; i++)
            _gorunum.Columns[i].Caption = tablo.Columns[_gorunum.Columns[i].FieldName].ColumnName;
        if (_gorunum.Columns.Count > 0) _gorunum.Columns[0].Width = 160;
        _gorunum.BestFitColumns();

        // Seçili her ürün için "kasaya tak" butonu
        _kasaButonlari.Controls.Clear();
        foreach (var u in urunler)
        {
            var urun = u;
            var dugme = new SimpleButton { Text = $"Kasaya tak: {Kisalt(urun.ToString(), 24)}", Height = Px(30), Width = Px(270), Margin = new Padding(0, 0, Px(8), 0), Enabled = urun.StoktaVarMi, Cursor = Cursors.Hand };
            dugme.Click += (_, _) => { PaylasilanKasa.Kasa.Tak(urun); SayfaAc(SayfaTuru.SanalKasa); };
            _kasaButonlari.Controls.Add(dugme);
        }

        _sorButonu.Enabled = urunler.Count >= 2;
    }

    private bool[] _kucukIyiSatirlari = Array.Empty<bool>();

    private bool EnIyiMi(int satir, int urun)
    {
        if (satir < 0 || satir >= _sayisal.GetLength(0) || urun < 0 || urun >= _sayisal.GetLength(1) || _sayisal.GetLength(1) < 2)
            return false;

        var degerler = Enumerable.Range(0, _sayisal.GetLength(1)).Select(i => _sayisal[satir, i]).ToList();
        if (degerler.Any(d => d == null) || degerler.Distinct().Count() == 1) return false; // eşitse kimse kazanmaz

        var hedef = _kucukIyiSatirlari[satir] ? degerler.Min() : degerler.Max();
        return _sayisal[satir, urun] == hedef;
    }

    /// <summary>Hücre değeri sayıysa (int/double) karşılaştırma için double'a çevirir.</summary>
    private static double? SayiyaCevir(object deger) => deger switch
    {
        int n => n,
        double d => d,
        _ => null
    };

    private double OrtalamaPuan(Urun u)
    {
        var puanlar = _yorumlar.Where(y => y.UrunId == u.Id).Select(y => y.Puan).ToList();
        return puanlar.Count == 0 ? 0 : puanlar.Average();
    }

    private static decimal? GbBasinaFiyat(Urun u) => u switch
    {
        Ram r when r.KapasiteGB > 0 => u.Fiyat / r.KapasiteGB,
        Depolama d when d.KapasiteGB > 0 => u.Fiyat / d.KapasiteGB,
        _ => null
    };

    private static string Kisalt(string metin, int enFazla) =>
        metin.Length <= enFazla ? metin : metin[..(enFazla - 1)] + "…";

    private async Task YorumlaAsync()
    {
        var urunler = SeciliUrunler();
        _sorButonu.Enabled = false;
        _sorButonu.Text = "Çekirdek Zekâ düşünüyor…";
        try
        {
            _yorum.Text = await _zeka.KarsilastirAsync(urunler);
            _yorum.Appearance.ForeColor = Renkler.Yazi;
        }
        catch (Exception ex)
        {
            _yorum.Text = "⚠ " + ex.Message;
            _yorum.Appearance.ForeColor = Renkler.Kirmizi;
        }
        finally
        {
            _sorButonu.Text = "Karşılaştırmayı yorumla";
            _sorButonu.Enabled = SeciliUrunler().Count >= 2;
        }
    }
}
