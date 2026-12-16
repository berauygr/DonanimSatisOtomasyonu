namespace DonanimSatis.Entities.Concrete;

public class EkranKarti : Urun
{
    public int VramGB { get; set; }
    public int TDP { get; set; }
    public int OnerilenPsuWatt { get; set; }

    public override string KategoriAdi => "Ekran Kartı";

    public override int GucTuketimiWatt => TDP;

    public override string OzellikOzeti() =>
        $"{VramGB} GB VRAM, {TDP} W, önerilen PSU {OnerilenPsuWatt} W";
}
