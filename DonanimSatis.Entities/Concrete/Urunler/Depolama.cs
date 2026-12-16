using DonanimSatis.Entities.Enums;

namespace DonanimSatis.Entities.Concrete;

public class Depolama : Urun
{
    public DepolamaTipi Tip { get; set; }
    public int KapasiteGB { get; set; }
    public int OkumaHiziMBs { get; set; }

    public override string KategoriAdi => "Depolama";

    public override int GucTuketimiWatt => Tip == DepolamaTipi.HDD ? 10 : 6;

    public override string OzellikOzeti() =>
        $"{Tip.ToString().Replace('_', ' ')}, {KapasiteGB} GB, okuma {OkumaHiziMBs} MB/s";
}
