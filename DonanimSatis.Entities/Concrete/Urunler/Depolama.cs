using System.ComponentModel.DataAnnotations;
using DonanimSatis.Entities.Enums;

namespace DonanimSatis.Entities.Concrete;

public class Depolama : Urun
{
    [Display(Name = "Tip", Order = 1)]
    public DepolamaTipi Tip { get; set; }
    [Display(Name = "Kapasite (GB)", Order = 2)]
    public int KapasiteGB { get; set; }
    [Display(Name = "Okuma hızı (MB/s)", Order = 3)]
    public int OkumaHiziMBs { get; set; }

    public override string KategoriAdi => "Depolama";

    public override int GucTuketimiWatt => Tip == DepolamaTipi.HDD ? 10 : 6;

    public override string OzellikOzeti() =>
        $"{Tip.ToString().Replace('_', ' ')}, {KapasiteGB} GB, okuma {OkumaHiziMBs} MB/s";
}
