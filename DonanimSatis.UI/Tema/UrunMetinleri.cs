using DonanimSatis.Entities.Concrete;
using DonanimSatis.Entities.Enums;

namespace DonanimSatis.UI.Tema;

/// <summary>Ürün kartlarında kullanılan kısa metinler (uzun özellik özetinin kart boyutundaki hâli).</summary>
public static class UrunMetinleri
{
    public static string KisaOzet(Urun urun) => urun switch
    {
        Islemci i => $"{i.CekirdekSayisi} çekirdek · {i.Soket} · {i.TDP} W",
        Anakart a => $"{a.Soket} · {a.Yonga} · {a.BellekTipi} · {a.FormFaktor}",
        Ram r => $"{r.KapasiteGB} GB {r.BellekTipi} {r.HizMHz} MHz",
        EkranKarti e => $"{e.VramGB} GB VRAM · {e.TDP} W",
        Depolama d => $"{(d.KapasiteGB >= 1000 ? d.KapasiteGB / 1000 + " TB" : d.KapasiteGB + " GB")} {DepolamaTipiAdi(d.Tip)} · {d.OkumaHiziMBs} MB/s",
        GucKaynagi g => $"{g.Watt} W · {g.Sertifika}",
        _ => urun.OzellikOzeti()
    };

    public static string DepolamaTipiAdi(DepolamaTipi tip) => tip switch
    {
        DepolamaTipi.NVMe_SSD => "NVMe SSD",
        DepolamaTipi.SATA_SSD => "SATA SSD",
        _ => "HDD"
    };

    /// <summary>Stok durumu, düz metin olarak (TileView kartlarında; rengi StokRengi verir).</summary>
    public static string StokMetni(int stok) => stok switch
    {
        0 => "Stokta yok",
        <= 3 => $"Son {stok} adet",
        _ => $"Stokta {stok} adet"
    };

    public static Color StokRengi(int stok) => stok switch
    {
        0 => Renkler.Kirmizi,
        <= 3 => Renkler.TuruncuKoyu,
        _ => Renkler.YesilKoyu
    };

    /// <summary>Stok durumu, renkli HTML metin olarak (DevExpress kontrolleri basit HTML destekler).</summary>
    public static string StokHtml(int stok) => stok switch
    {
        0 => "<color=#E11D48><b>Stokta yok</b></color>",
        <= 3 => $"<color=#B45309><b>Son {stok} adet</b></color>",
        _ => $"<color=#047857>Stokta {stok} adet</color>"
    };
}
