using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DonanimSatis.BLL.Servisler;
using DonanimSatis.DAL.YapayZeka;
using DonanimSatis.UI.Tema;
using static DonanimSatis.UI.Tema.Olcek;

namespace DonanimSatis.UI.Sayfalar;

/// <summary>
/// Çekirdek Zekâ ekranı: solda Gemini destekli sohbet, sağda "bütçeye göre sistem öner" aracı.
/// Önerilen sistem tek tıkla sanal kasaya aktarılabilir.
/// </summary>
public class CekirdekZekaSayfasi : SayfaBase
{
    private static readonly string[] HazirSorular =
    {
        "40.000 ₺'ye 1080p oyun bilgisayarı öner",
        "Ryzen 5 7600 ile hangi anakartlar uyumlu?",
        "RTX 5070 için kaç watt güç kaynağı gerekir?",
        "DDR4 ile DDR5 arasındaki fark ne?"
    };

    private static readonly string[] Amaclar =
    {
        "1080p oyun", "1440p oyun", "4K oyun", "Video düzenleme ve tasarım", "Yazılım geliştirme", "Ofis ve günlük kullanım"
    };

    private readonly CekirdekZekaServisi _zeka = new();
    private readonly List<YapayZekaMesaji> _gecmis = new();

    private FlowLayoutPanel _mesajlar;
    private MemoEdit _girdi;
    private SimpleButton _gonder;
    private LabelControl _durum;

    // Sistem önerisi
    private SpinEdit _butce;
    private ComboBoxEdit _amac;
    private SimpleButton _onerButonu;
    private LabelControl _oneriSonucu;
    private SimpleButton _kasayaAktar;
    private SistemOnerisi _sonOneri;

    public override string Baslik => "Çekirdek Zekâ";

    public CekirdekZekaSayfasi()
    {
        var govde = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        govde.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        govde.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Px(380)));
        govde.Controls.Add(SohbetOlustur(), 0, 0);
        govde.Controls.Add(OneriOlustur(), 1, 0);
        Controls.Add(govde);

        Load += (_, _) => KarsilamaMesaji();
    }

    // ------------------------------------------------------------------ Kurulum

    private Control SohbetOlustur()
    {
        var kart = new Kart("Çekirdek Zekâ", "Gemini destekli mağaza asistanı");
        var amblem = new SvgImageBox { SvgImage = SvgIkonlar.CekirdekZeka("#0F766E"), SizeMode = SvgImageSizeMode.Zoom, Size = new Size(Px(22), Px(22)), BackColor = Renkler.Kart, Margin = new Padding(0, Px(2), Px(4), 0) };
        kart.BaslikSagi.Controls.Add(amblem);

        _mesajlar = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            BackColor = Renkler.ArkaPlan,
            Padding = new Padding(Px(10))
        };
        _mesajlar.Resize += (_, _) => BalonGenislikleriniAyarla();

        // Hazır soru düğmeleri
        var hazirlar = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = Px(40), WrapContents = false, AutoScroll = true, Padding = new Padding(0, Px(6), 0, 0), BackColor = Renkler.Kart };
        foreach (var soru in HazirSorular)
        {
            var dugme = new SimpleButton { Text = soru, Height = Px(28), Width = TextRenderer.MeasureText(soru, Fontlar.Kucuk).Width + Px(26), Margin = new Padding(0, 0, Px(6), 0), Cursor = Cursors.Hand };
            dugme.Appearance.Font = Fontlar.Kucuk;
            dugme.Click += async (_, _) => await GonderAsync(soru);
            hazirlar.Controls.Add(dugme);
        }

        // Yazma alanı
        var girdiSeridi = new Panel { Dock = DockStyle.Bottom, Height = Px(70), Padding = new Padding(0, Px(8), 0, 0), BackColor = Renkler.Kart };
        _gonder = new SimpleButton { Text = "Gönder", Dock = DockStyle.Right, Width = Px(100), Cursor = Cursors.Hand };
        _gonder.Appearance.Font = Fontlar.Kalin;
        _gonder.Appearance.BackColor = Renkler.Mavi;
        _gonder.Appearance.ForeColor = Color.White;
        _gonder.Click += async (_, _) => await GonderAsync(_girdi.Text);

        _girdi = new MemoEdit { Dock = DockStyle.Fill };
        _girdi.Properties.NullValuePrompt = "Çekirdek Zekâ'ya bir soru yaz... (Enter: gönder, Shift+Enter: yeni satır)";
        _girdi.Properties.ScrollBars = ScrollBars.None;
        _girdi.KeyDown += async (_, e) =>
        {
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;
                await GonderAsync(_girdi.Text);
            }
        };
        girdiSeridi.Controls.Add(_girdi);
        girdiSeridi.Controls.Add(new Panel { Dock = DockStyle.Right, Width = Px(8), BackColor = Renkler.Kart });
        girdiSeridi.Controls.Add(_gonder);

        _durum = new LabelControl { Dock = DockStyle.Bottom, AutoSizeMode = LabelAutoSizeMode.Vertical, Padding = new Padding(0, Px(6), 0, 0) };
        _durum.Appearance.Font = Fontlar.Kucuk;
        _durum.Appearance.ForeColor = Renkler.YaziSoluk;

        kart.Icerik.Controls.Add(_mesajlar);
        kart.Icerik.Controls.Add(hazirlar);
        kart.Icerik.Controls.Add(girdiSeridi);
        kart.Icerik.Controls.Add(_durum);
        return kart;
    }

    private Control OneriOlustur()
    {
        var kart = new Kart("Bütçeye göre sistem öner");

        var duzen = new TableLayoutPanel { Dock = DockStyle.Top, ColumnCount = 1, AutoSize = true, BackColor = Renkler.Kart };

        duzen.Controls.Add(Etiket("Bütçe (₺)"));
        _butce = new SpinEdit { Dock = DockStyle.Top, Margin = new Padding(0, Px(2), 0, Px(10)) };
        _butce.Properties.IsFloatValue = false;
        _butce.Properties.MinValue = 10_000;
        _butce.Properties.MaxValue = 300_000;
        _butce.Properties.Increment = 5_000;
        _butce.Value = 45_000;
        duzen.Controls.Add(_butce);

        duzen.Controls.Add(Etiket("Kullanım amacı"));
        _amac = new ComboBoxEdit { Dock = DockStyle.Top, Margin = new Padding(0, Px(2), 0, Px(10)) };
        _amac.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        _amac.Properties.Items.AddRange(Amaclar);
        _amac.SelectedIndex = 0;
        duzen.Controls.Add(_amac);

        _onerButonu = new SimpleButton { Text = "Sistem öner", Dock = DockStyle.Top, Height = Px(36), Cursor = Cursors.Hand };
        _onerButonu.Appearance.Font = Fontlar.Kalin;
        _onerButonu.Appearance.BackColor = Renkler.Turkuaz;
        _onerButonu.Appearance.ForeColor = Renkler.Lacivert;
        _onerButonu.Click += async (_, _) => await SistemOnerAsync();
        duzen.Controls.Add(_onerButonu);

        _oneriSonucu = new LabelControl
        {
            Dock = DockStyle.Fill,
            AutoSizeMode = LabelAutoSizeMode.None,
            AllowHtmlString = true,
            Padding = new Padding(0, Px(14), 0, 0),
            Text = "<color=#6B7280>Bütçeni ve amacını seç; Çekirdek Zekâ stoktaki ürünlerden uyumlu bir sistem hazırlasın. " +
                   "Önerilen sistem kod tarafında uyumluluk kontrolünden geçirilir.</color>"
        };
        _oneriSonucu.Appearance.Font = Fontlar.Normal;
        _oneriSonucu.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
        _oneriSonucu.Appearance.TextOptions.VAlignment = VertAlignment.Top;

        _kasayaAktar = new SimpleButton { Text = "Sanal kasaya aktar", Dock = DockStyle.Bottom, Height = Px(40), Enabled = false, Cursor = Cursors.Hand };
        _kasayaAktar.Appearance.Font = Fontlar.Kalin;
        _kasayaAktar.Appearance.BackColor = Renkler.Lacivert;
        _kasayaAktar.Appearance.ForeColor = Color.White;
        _kasayaAktar.Click += (_, _) => KasayaAktar();

        kart.Icerik.Controls.Add(_oneriSonucu);
        kart.Icerik.Controls.Add(duzen);
        kart.Icerik.Controls.Add(_kasayaAktar);
        return kart;
    }

    private static LabelControl Etiket(string metin)
    {
        var etiket = new LabelControl { Text = metin };
        etiket.Appearance.Font = Fontlar.Kalin;
        etiket.Appearance.ForeColor = Renkler.Yazi;
        return etiket;
    }

    // ------------------------------------------------------------------ Sohbet

    public override void Yenile()
    {
        _durum.Text = _zeka.HazirMi
            ? $"Model: {_zeka.ModelAdi} · Cevaplar yapay zeka tarafından üretilir, önemli kararlarda kontrol edin."
            : "API anahtarı bulunamadı: DonanimSatis.UI/appsettings.json dosyasına Gemini anahtarını ekleyin.";
        _durum.Appearance.ForeColor = _zeka.HazirMi ? Renkler.YaziSoluk : Renkler.Kirmizi;
    }

    private void KarsilamaMesaji()
    {
        if (_mesajlar.Controls.Count > 0) return;
        BalonEkle(false, "Merhaba! Ben Çekirdek Zekâ. Stoktaki ürünleri biliyorum; bütçene ve kullanım amacına göre parça önerebilir, " +
                         "uyumluluk sorularını cevaplayabilirim. Aşağıdaki hazır sorulardan birine tıklayabilir ya da kendi sorunu yazabilirsin.");
    }

    private async Task GonderAsync(string metin)
    {
        metin = metin?.Trim();
        if (string.IsNullOrEmpty(metin) || !_gonder.Enabled) return;

        _girdi.Text = "";
        BalonEkle(true, metin);
        _gecmis.Add(new YapayZekaMesaji(MesajRolu.Kullanici, metin));

        var bekleme = BalonEkle(false, "Düşünüyorum…");
        Mesgul(true);
        try
        {
            var cevap = await _zeka.SohbetEtAsync(_gecmis);
            _gecmis.Add(new YapayZekaMesaji(MesajRolu.Model, cevap));
            MetniAyarla(bekleme, cevap);
        }
        catch (Exception ex)
        {
            // Başarısız soruyu geçmişten çıkar ki sonraki istekte tekrar gönderilmesin
            _gecmis.RemoveAt(_gecmis.Count - 1);
            MetniAyarla(bekleme, "⚠ " + ex.Message, Renkler.Kirmizi);
        }
        finally
        {
            Mesgul(false);
            AsagiKaydir();
            _girdi.Focus();
        }
    }

    private void Mesgul(bool mesgul)
    {
        _gonder.Enabled = !mesgul;
        _gonder.Text = mesgul ? "…" : "Gönder";
    }

    /// <summary>Mesaj balonu ekler ve içindeki yazıyı döndürür (cevap gelince güncellemek için).</summary>
    private LabelControl BalonEkle(bool kullanici, string metin)
    {
        // Satır = tam genişlikte şerit; balon onun içinde sola (asistan) veya sağa (kullanıcı) yaslanır.
        // Balonu Dock ile değil konumla yerleştiriyoruz: Dock=Left/Right balonun yüksekliğini satıra kilitliyordu.
        var satir = new Panel { Height = Px(40), Margin = new Padding(0, 0, 0, Px(8)), BackColor = Renkler.ArkaPlan, Tag = kullanici };
        var balon = new Panel
        {
            BackColor = kullanici ? Renkler.Mavi : Color.White,
            Padding = new Padding(Px(14), Px(10), Px(14), Px(10))
        };

        // Yükseklik otomatik değil; metne göre biz hesaplıyoruz (BalonuBoyutla)
        var yazi = new LabelControl { Dock = DockStyle.Top, AutoSizeMode = LabelAutoSizeMode.None, Text = metin };
        yazi.Appearance.Font = Fontlar.Normal;
        yazi.Appearance.ForeColor = kullanici ? Color.White : Renkler.Yazi;
        yazi.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
        yazi.Appearance.TextOptions.VAlignment = VertAlignment.Top;
        balon.Controls.Add(yazi);

        if (!kullanici)
        {
            var kim = new LabelControl { Text = "ÇEKİRDEK ZEKÂ", Dock = DockStyle.Top, AutoSizeMode = LabelAutoSizeMode.None, Height = Px(20) };
            kim.Appearance.Font = Fontlar.KucukKalin;
            kim.Appearance.ForeColor = Renkler.TurkuazKoyu;
            balon.Controls.Add(kim);
        }

        balon.Tag = yazi; // boyutlandırırken yazıya ulaşmak için
        satir.Controls.Add(balon);
        _mesajlar.Controls.Add(satir);
        BalonuBoyutla(satir);
        AsagiKaydir();
        return yazi;
    }

    /// <summary>Balondaki yazıyı değiştirir ve balonu yeni metne göre büyütür.</summary>
    private void MetniAyarla(LabelControl yazi, string metin, Color? renk = null)
    {
        yazi.Text = metin;
        if (renk.HasValue) yazi.Appearance.ForeColor = renk.Value;
        if (yazi.Parent?.Parent is Panel satir)
            BalonuBoyutla(satir);
        AsagiKaydir();
    }

    private void BalonGenislikleriniAyarla()
    {
        foreach (Control satir in _mesajlar.Controls)
            BalonuBoyutla(satir);
    }

    /// <summary>Satırın genişliğini sohbet alanına, balonun yüksekliğini metnin satır sayısına göre ayarlar.</summary>
    private void BalonuBoyutla(Control satir)
    {
        satir.Width = Math.Max(Px(200), _mesajlar.ClientSize.Width - _mesajlar.Padding.Horizontal - SystemInformation.VerticalScrollBarWidth);
        if (satir.Controls.Count == 0 || satir.Controls[0] is not Panel balon || balon.Tag is not LabelControl yazi) return;

        var genislik = Math.Min(Px(680), (int)(satir.Width * 0.78));
        var yaziGenisligi = genislik - balon.Padding.Horizontal;
        var olcu = TextRenderer.MeasureText(yazi.Text ?? "", yazi.Appearance.Font, new Size(yaziGenisligi, int.MaxValue),
                                            TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl);
        yazi.Height = olcu.Height + Px(8);

        var baslikYuksekligi = balon.Controls.Cast<Control>().Where(c => c != yazi).Sum(c => c.Height);
        var yukseklik = yazi.Height + baslikYuksekligi + balon.Padding.Vertical;

        var kullanici = satir.Tag is true;
        balon.Bounds = new Rectangle(kullanici ? satir.Width - genislik : 0, 0, genislik, yukseklik);
        satir.Height = yukseklik;
    }

    private void AsagiKaydir()
    {
        if (_mesajlar.Controls.Count > 0)
            _mesajlar.ScrollControlIntoView(_mesajlar.Controls[_mesajlar.Controls.Count - 1]);
    }

    // ------------------------------------------------------------------ Sistem önerisi

    private async Task SistemOnerAsync()
    {
        var amac = _amac.EditValue as string;
        _onerButonu.Enabled = false;
        _onerButonu.Text = "Çekirdek Zekâ hazırlıyor…";
        _kasayaAktar.Enabled = false;
        _sonOneri = null;

        try
        {
            var oneri = await _zeka.SistemOnerAsync(_butce.Value, amac);
            _sonOneri = oneri;
            _oneriSonucu.Text = OneriMetni(oneri);
            _kasayaAktar.Enabled = oneri.Parcalar.Count > 0;
        }
        catch (Exception ex)
        {
            _oneriSonucu.Text = $"<color=#E11D48>⚠ {ex.Message}</color>";
        }
        finally
        {
            _onerButonu.Enabled = true;
            _onerButonu.Text = "Sistem öner";
        }
    }

    private string OneriMetni(SistemOnerisi oneri)
    {
        var satirlar = oneri.Parcalar
            .OrderBy(p => p.KategoriAdi)
            .Select(p => $"<b>{p.KategoriAdi}</b>: {p}  <color=#6B7280>{Bicim.Para(p.Fiyat)}</color>");

        var durum = oneri.Sonuc.UyumluMu && oneri.Sonuc.EksikParcalar.Count == 0 && oneri.Toplam <= _butce.Value
            ? $"<color=#047857><b>✓ Uyumluluk kontrolünden geçti</b></color>{(oneri.DenemeSayisi > 1 ? " (ikinci denemede düzeltildi)" : "")}"
            : "<color=#B45309><b>! Kontrolde sorun var:</b> " +
              string.Join("; ", oneri.Sonuc.Hatalar.Concat(oneri.Sonuc.EksikParcalar.Select(e => e + " eksik"))) + "</color>";

        return string.Join("\n", satirlar) +
               $"\n\n<b>Toplam: {Bicim.Para(oneri.Toplam)}</b>  <color=#6B7280>(bütçe {Bicim.Para(_butce.Value)})</color>" +
               $"\nGüç: {oneri.Sonuc.ToplamGucWatt} W · Isı yükü: {oneri.Sonuc.IsiYukuWatt} W" +
               $"\n{durum}\n\n<color=#0F766E><b>Neden bu sistem?</b></color>\n{oneri.Gerekce}";
    }

    private void KasayaAktar()
    {
        if (_sonOneri == null) return;
        PaylasilanKasa.Kasa.Temizle();
        foreach (var parca in _sonOneri.Parcalar)
            PaylasilanKasa.Kasa.Tak(parca);
        SayfaAc(SayfaTuru.SanalKasa);
    }
}
