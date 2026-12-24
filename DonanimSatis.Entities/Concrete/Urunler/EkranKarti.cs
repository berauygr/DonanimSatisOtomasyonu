using System.ComponentModel.DataAnnotations;

namespace DonanimSatis.Entities.Concrete;

public class EkranKarti : Urun
{
    [Display(Name = "VRAM (GB)", Order = 1)]
    public int VramGB { get; set; }
    [Display(Name = "TDP (W)", Order = 2)]
    public int TDP { get; set; }
    [Display(Name = "Önerilen güç kaynağı (W)", Order = 3)]
    public int OnerilenPsuWatt { get; set; }

    public override string KategoriAdi => "Ekran Kartı";

    public override int GucTuketimiWatt => TDP;

    public override string OzellikOzeti() =>
        $"{VramGB} GB VRAM, {TDP} W, önerilen PSU {OnerilenPsuWatt} W";
}
