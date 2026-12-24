using System.ComponentModel.DataAnnotations;
using DonanimSatis.Entities.Enums;

namespace DonanimSatis.Entities.Concrete;

public class Ram : Urun
{
    [Display(Name = "Bellek tipi", Order = 1)]
    public BellekTipi BellekTipi { get; set; }
    [Display(Name = "Kapasite (GB)", Order = 2)]
    public int KapasiteGB { get; set; }        // Kitin toplam kapasitesi
    [Display(Name = "Hız (MHz)", Order = 3)]
    public int HizMHz { get; set; }
    [Display(Name = "Modül sayısı", Order = 4)]
    public int ModulSayisi { get; set; } = 2;

    public override string KategoriAdi => "RAM";

    public override int GucTuketimiWatt => 5 * ModulSayisi;

    public override string OzellikOzeti() =>
        $"{KapasiteGB} GB ({ModulSayisi} modül) {BellekTipi} {HizMHz} MHz";
}
