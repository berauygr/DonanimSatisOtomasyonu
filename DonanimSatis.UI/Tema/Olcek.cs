namespace DonanimSatis.UI.Tema;

/// <summary>
/// Windows ekran ölçeği (%100, %125, %150...). Yazı tipleri ölçekle birlikte kendiliğinden büyür,
/// ama kodda piksel olarak verdiğimiz konum ve boyutlar büyümez; yazılar kutulara sığmayıp üst üste biner.
/// Bu yüzden tüm piksel değerleri Px() ile yazılır: %100'de Px(100) = 100, %150'de Px(100) = 150.
/// (DevExpress'in kendisinin büyüttüğü değerlerde kullanılmaz: menü/buton ikon boyutu, TileView ItemPadding, tablo satır yüksekliği.)
/// </summary>
public static class Olcek
{
    private static readonly float Oran = OraniBul();

    /// <summary>%100 ölçeğe göre verilen piksel değerini bu ekranın ölçeğine çevirir.</summary>
    public static int Px(int deger) => (int)Math.Round(deger * Oran);

    private static float OraniBul()
    {
        using var g = Graphics.FromHwnd(IntPtr.Zero); // ekranın kendisi
        return g.DpiX / 96f; // 96 DPI = %100
    }
}
