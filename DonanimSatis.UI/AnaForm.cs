using DonanimSatis.BLL.Exceptions;
using DonanimSatis.BLL.Servisler;
using DonanimSatis.Entities.Concrete;

namespace DonanimSatis.UI;

/// <summary>
/// GEÇİCİ test formu: veri ve iş katmanının çalıştığını gösterir.
/// Cuma günü DevExpress RibbonForm ile değiştirilecek.
/// </summary>
public class AnaForm : Form
{
    private readonly UrunServisi _urunServisi = new();
    private readonly MusteriServisi _musteriServisi = new();
    private readonly SatisServisi _satisServisi = new();
    private readonly UyumlulukServisi _uyumlulukServisi = new();

    private readonly Label _lblDurum;
    private readonly DataGridView _grid;

    public AnaForm()
    {
        Text = "Donanım Satış Otomasyonu - Katman Testi";
        Width = 1200;
        Height = 700;
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 9.5f);

        _lblDurum = new Label { Dock = DockStyle.Top, Height = 40, Padding = new Padding(10, 10, 0, 0) };

        var btnUyumluluk = new Button
        {
            Text = "Örnek uyumluluk testi",
            Dock = DockStyle.Bottom,
            Height = 40
        };
        btnUyumluluk.Click += BtnUyumluluk_Click;

        _grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect
        };

        Controls.Add(_grid);
        Controls.Add(btnUyumluluk);
        Controls.Add(_lblDurum);

        Load += (_, _) => VerileriYukle();
    }

    private void VerileriYukle()
    {
        try
        {
            var urunler = _urunServisi.Listele();

            // Çok biçimlilik: her ürün kendi KategoriAdi ve OzellikOzeti() sonucunu üretir
            _grid.DataSource = urunler.Select(u => new
            {
                Kategori = u.KategoriAdi,
                Marka = u.Marka?.Ad,
                u.Ad,
                Fiyat = u.Fiyat.ToString("N0") + " ₺",
                u.Stok,
                Ozellikler = u.OzellikOzeti()
            }).ToList();

            _lblDurum.Text = $"Veritabanı hazır: {urunler.Count} ürün, " +
                             $"{_musteriServisi.Listele().Count} müşteri, " +
                             $"{_satisServisi.Listele().Count} satış.";
        }
        catch (Exception ex)
        {
            MessageBox.Show("Veriler yüklenemedi:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>
    /// Bilerek uyumsuz bir sistem kurar: AM5 işlemci + LGA1700 DDR4 anakart + DDR5 RAM + 550 W PSU + RTX 5070.
    /// </summary>
    private void BtnUyumluluk_Click(object sender, EventArgs e)
    {
        try
        {
            var urunler = _urunServisi.Listele();
            Urun Bul(string ad) => urunler.First(u => u.Ad.Contains(ad));

            var parcalar = new List<Urun>
            {
                Bul("Ryzen 5 7600"),
                Bul("PRO B760M-A"),
                Bul("FURY Beast 32GB"),
                Bul("CV550"),
                Bul("RTX 5070")
            };

            var sonuc = _uyumlulukServisi.Kontrol(parcalar);
            var liste = string.Join("\n", parcalar.Select(p => "- " + p));

            MessageBox.Show($"Test edilen parçalar:\n{liste}\n\n{sonuc}", "Uyumluluk Testi",
                MessageBoxButtons.OK, sonuc.UyumluMu ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }
        catch (ValidationException ex)
        {
            MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Beklenmeyen hata:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
