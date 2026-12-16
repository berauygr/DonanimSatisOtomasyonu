using DonanimSatis.Entities.Enums;

namespace DonanimSatis.Entities.Concrete;

public class Anakart : Urun
{
    public string Soket { get; set; }
    public string Yonga { get; set; }          // Örn: B650, Z790
    public BellekTipi BellekTipi { get; set; }
    public string FormFaktor { get; set; }     // ATX, mATX, ITX
    public int RamSlotSayisi { get; set; }

    public override string KategoriAdi => "Anakart";

    public override int GucTuketimiWatt => 50;

    public override string OzellikOzeti() =>
        $"{Yonga} yonga seti, Soket {Soket}, {BellekTipi}, {FormFaktor}, {RamSlotSayisi} RAM yuvası";
}
