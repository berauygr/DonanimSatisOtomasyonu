using System.Globalization;

namespace DonanimSatis.UI.Tema;

/// <summary>Para, tarih ve puan gibi değerlerin ekrandaki yazımı.</summary>
public static class Bicim
{
    public static readonly CultureInfo Turkce = new("tr-TR");

    // Bölünmez boşluk: "2.699" ile "₺" satır sonunda ayrılmasın
    public static string Para(decimal tutar) => tutar.ToString("N0", Turkce) + "\u00A0₺";

    public static string Sayi(int sayi) => sayi.ToString("N0", Turkce);

    public static string Puan(double puan) => puan.ToString("0.0", Turkce);

    public static string Yildiz(int puan) => new string('★', puan) + new string('☆', 5 - puan);

    /// <summary>"Ahmet Yılmaz" → "AY"</summary>
    public static string BasHarfler(string adSoyad)
    {
        if (string.IsNullOrWhiteSpace(adSoyad)) return "?";
        var parcalar = adSoyad.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return string.Concat(parcalar.Take(2).Select(p => char.ToUpper(p[0], Turkce)));
    }
}
