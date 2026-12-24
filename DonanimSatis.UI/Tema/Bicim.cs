using System.Globalization;

namespace DonanimSatis.UI.Tema;

/// <summary>Para, tarih ve puan gibi değerlerin ekrandaki yazımı.</summary>
public static class Bicim
{
    public static readonly CultureInfo Turkce = new("tr-TR");

    // Bölünmez boşluk: "2.699" ile "₺" satır sonunda ayrılmasın
    public static string Para(decimal tutar) => tutar.ToString("N0", Turkce) + "\u00A0₺";

    /// <summary>"05321234567" → "0532 123 45 67"</summary>
    public static string Telefon(string telefon)
    {
        if (string.IsNullOrWhiteSpace(telefon)) return "";
        var r = new string(telefon.Where(char.IsDigit).ToArray());
        if (r.Length == 10) r = "0" + r;
        return r.Length == 11 ? $"{r[..4]} {r[4..7]} {r[7..9]} {r[9..]}" : telefon;
    }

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
