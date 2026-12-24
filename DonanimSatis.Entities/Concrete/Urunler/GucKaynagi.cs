using System.ComponentModel.DataAnnotations;

namespace DonanimSatis.Entities.Concrete;

public class GucKaynagi : Urun
{
    [Display(Name = "Güç (W)", Order = 1)]
    public int Watt { get; set; }
    [Display(Name = "Sertifika", Order = 2)]
    public string Sertifika { get; set; }      // Örn: 80+ Bronze, 80+ Gold
    [Display(Name = "Modüler kablo", Order = 3)]
    public bool Moduler { get; set; }

    public override string KategoriAdi => "Güç Kaynağı";

    // Güç kaynağı enerji tüketmez, sağlar. Bu yüzden ezmeye gerek yok (varsayılan 0).

    public override string OzellikOzeti() =>
        $"{Watt} W, {Sertifika}, {(Moduler ? "modüler" : "modüler değil")}";
}
