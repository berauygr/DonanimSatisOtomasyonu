using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DonanimSatis.BLL.Servisler;
using DonanimSatis.Entities.Concrete;
using DonanimSatis.UI.Tema;
using static DonanimSatis.UI.Tema.Olcek;

namespace DonanimSatis.UI;

/// <summary>Yeni müşteri yorumu ekleme penceresi (ürün, müşteri, yıldız puanı, metin).</summary>
public class YorumForm : XtraForm
{
    private readonly YorumServisi _yorumServisi = new();

    private readonly LookUpEdit _urun = new();
    private readonly LookUpEdit _musteri = new();
    private readonly RatingControl _puan = new();
    private readonly MemoEdit _metin = new();

    public YorumForm()
    {
        Text = "Yorum ekle";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(Px(500), Px(360));

        _urun.Properties.DisplayMember = "Ad";
        _urun.Properties.ValueMember = "Id";
        _urun.Properties.Columns.Add(new LookUpColumnInfo("Kategori", "Kategori", 80));
        _urun.Properties.Columns.Add(new LookUpColumnInfo("Ad", "Ürün", 240));
        _urun.Properties.NullText = "Ürün seçin";
        _urun.Properties.DropDownRows = 12;

        _musteri.Properties.DisplayMember = nameof(Musteri.AdSoyad);
        _musteri.Properties.ValueMember = nameof(Musteri.Id);
        _musteri.Properties.Columns.Add(new LookUpColumnInfo(nameof(Musteri.AdSoyad), "Müşteri"));
        _musteri.Properties.ShowHeader = false;
        _musteri.Properties.NullText = "Müşteri seçin";

        _puan.Properties.ItemCount = 5;
        _puan.Rating = 5;

        var tablo = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(Px(18), Px(16), Px(18), Px(8)) };
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Px(100)));
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        Satir(tablo, "Ürün", _urun, 30);
        Satir(tablo, "Müşteri", _musteri, 30);
        Satir(tablo, "Puan", _puan, 34);
        Satir(tablo, "Yorum", _metin, 120);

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
        CancelButton = vazgec;

        try
        {
            // Açılır listede kategori de görünsün diye ürünleri küçük bir anonim tipe çeviriyoruz
            _urun.Properties.DataSource = new UrunServisi().Listele()
                .Select(u => new { u.Id, Ad = u.ToString(), Kategori = u.KategoriAdi })
                .ToList();
            _musteri.Properties.DataSource = new MusteriServisi().KayitliMusteriler();
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex, "Listeler yüklenemedi");
        }
    }

    private static void Satir(TableLayoutPanel tablo, string etiket, Control duzenleyici, int yukseklik)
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
            if (_urun.EditValue is not int urunId) throw new ArgumentException("Lütfen bir ürün seçin.");
            if (_musteri.EditValue is not int musteriId) throw new ArgumentException("Lütfen bir müşteri seçin.");

            var yorum = new Yorum
            {
                UrunId = urunId,
                MusteriId = musteriId,
                Puan = Math.Max(1, (int)Math.Round(_puan.Rating)),
                Metin = _metin.Text
            };
            _yorumServisi.Ekle(yorum);

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex, "Yorum kaydedilemedi");
        }
    }
}
