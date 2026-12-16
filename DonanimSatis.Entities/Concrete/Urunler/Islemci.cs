namespace DonanimSatis.Entities.Concrete;

public class Islemci : Urun
{
    public string Soket { get; set; }          // Örn: AM5, LGA1700
    public int CekirdekSayisi { get; set; }
    public int IzlekSayisi { get; set; }
    public double TemelHizGHz { get; set; }
    public int TDP { get; set; }

    public override string KategoriAdi => "İşlemci";

    public override int GucTuketimiWatt => TDP;

    public override string OzellikOzeti() =>
        $"{CekirdekSayisi} çekirdek / {IzlekSayisi} izlek, {TemelHizGHz} GHz, Soket {Soket}, {TDP} W";
}
