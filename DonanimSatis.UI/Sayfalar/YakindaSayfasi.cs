using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;
using DonanimSatis.UI.Tema;

namespace DonanimSatis.UI.Sayfalar;

/// <summary>Henüz kodlanmamış ekranlar için geçici sayfa. Her ekran tamamlandıkça kaldırılacak.</summary>
public class YakindaSayfasi : SayfaBase
{
    private readonly string _baslik;

    public override string Baslik => _baslik;

    public YakindaSayfasi(string baslik, string aciklama, SvgImage ikon)
    {
        _baslik = baslik;

        var orta = new Panel { Size = new Size(520, 260), Anchor = AnchorStyles.None };

        var resim = new SvgImageBox
        {
            SvgImage = ikon,
            SizeMode = SvgImageSizeMode.Zoom,
            Size = new Size(72, 72),
            Location = new Point(224, 0),
            BackColor = Color.Transparent
        };

        var baslikEtiketi = new LabelControl
        {
            Text = baslik,
            AutoSizeMode = LabelAutoSizeMode.None,
            Size = new Size(520, 40),
            Location = new Point(0, 90)
        };
        baslikEtiketi.Appearance.Font = Fontlar.SayfaBaslik;
        baslikEtiketi.Appearance.ForeColor = Renkler.Yazi;
        baslikEtiketi.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;

        var aciklamaEtiketi = new LabelControl
        {
            Text = aciklama + "\n\nBu ekran yapım aşamasında.",
            AutoSizeMode = LabelAutoSizeMode.None,
            Size = new Size(520, 110),
            Location = new Point(0, 138)
        };
        aciklamaEtiketi.Appearance.Font = Fontlar.Normal;
        aciklamaEtiketi.Appearance.ForeColor = Renkler.YaziSoluk;
        aciklamaEtiketi.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
        aciklamaEtiketi.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;

        orta.Controls.AddRange(new Control[] { resim, baslikEtiketi, aciklamaEtiketi });
        Controls.Add(orta);

        // Paneli sayfanın ortasında tut
        Resize += (_, _) => orta.Location = new Point((Width - orta.Width) / 2, Math.Max(20, (Height - orta.Height) / 2 - 40));
    }
}
