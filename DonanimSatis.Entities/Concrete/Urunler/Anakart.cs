using System.ComponentModel.DataAnnotations;
using DonanimSatis.Entities.Enums;

namespace DonanimSatis.Entities.Concrete;

public class Anakart : Urun
{
    [Display(Name = "Soket", Order = 1)]
    public string Soket { get; set; }
    [Display(Name = "Yonga seti", Order = 2)]
    public string Yonga { get; set; }          // Örn: B650, Z790
    [Display(Name = "Bellek tipi", Order = 3)]
    public BellekTipi BellekTipi { get; set; }
    [Display(Name = "Form faktör", Order = 4)]
    public string FormFaktor { get; set; }     // ATX, mATX, ITX
    [Display(Name = "RAM yuvası sayısı", Order = 5)]
    public int RamSlotSayisi { get; set; }

    public override string KategoriAdi => "Anakart";

    public override int GucTuketimiWatt => 50;

    public override string OzellikOzeti() =>
        $"{Yonga} yonga seti, Soket {Soket}, {BellekTipi}, {FormFaktor}, {RamSlotSayisi} RAM yuvası";
}
