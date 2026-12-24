using System.ComponentModel.DataAnnotations;

namespace DonanimSatis.Entities.Concrete;

public class Islemci : Urun
{
    [Display(Name = "Soket", Order = 1)]
    public string Soket { get; set; }          // Örn: AM5, LGA1700
    [Display(Name = "Çekirdek sayısı", Order = 2)]
    public int CekirdekSayisi { get; set; }
    [Display(Name = "İzlek sayısı", Order = 3)]
    public int IzlekSayisi { get; set; }
    [Display(Name = "Temel hız (GHz)", Order = 4)]
    public double TemelHizGHz { get; set; }
    [Display(Name = "TDP (W)", Order = 5)]
    public int TDP { get; set; }
    [Display(Name = "Dahili grafik var", Order = 6)]
    public bool DahiliGrafikVar { get; set; }  // Yoksa sistemde ekran kartı şart

    public override string KategoriAdi => "İşlemci";

    public override int GucTuketimiWatt => TDP;

    public override string OzellikOzeti() =>
        $"{CekirdekSayisi} çekirdek / {IzlekSayisi} izlek, {TemelHizGHz} GHz, Soket {Soket}, {TDP} W" +
        (DahiliGrafikVar ? ", dahili grafik var" : ", dahili grafik yok");
}
