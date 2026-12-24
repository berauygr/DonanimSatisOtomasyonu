using DonanimSatis.BLL.Modeller;

namespace DonanimSatis.UI.Tema;

/// <summary>
/// Ürünler ve Karşılaştır sayfasından "Sanal kasaya ekle" denildiğinde aynı kasaya eklenmesi için
/// uygulama boyunca tek bir sanal kasa nesnesi kullanılır.
/// </summary>
public static class PaylasilanKasa
{
    public static SanalKasa Kasa { get; } = new();
}
