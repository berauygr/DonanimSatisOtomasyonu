using DonanimSatis.Entities.Enums;

namespace DonanimSatis.Entities.Concrete;

public class Ram : Urun
{
    public BellekTipi BellekTipi { get; set; }
    public int KapasiteGB { get; set; }        // Kitin toplam kapasitesi
    public int HizMHz { get; set; }
    public int ModulSayisi { get; set; } = 2;

    public override string KategoriAdi => "RAM";

    public override int GucTuketimiWatt => 5 * ModulSayisi;

    public override string OzellikOzeti() =>
        $"{KapasiteGB} GB ({ModulSayisi} modül) {BellekTipi} {HizMHz} MHz";
}
