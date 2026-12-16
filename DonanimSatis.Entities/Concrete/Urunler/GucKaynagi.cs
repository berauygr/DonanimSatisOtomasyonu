namespace DonanimSatis.Entities.Concrete;

public class GucKaynagi : Urun
{
    public int Watt { get; set; }
    public string Sertifika { get; set; }      // Örn: 80+ Bronze, 80+ Gold
    public bool Moduler { get; set; }

    public override string KategoriAdi => "Güç Kaynağı";

    // Güç kaynağı enerji tüketmez, sağlar. Bu yüzden ezmeye gerek yok (varsayılan 0).

    public override string OzellikOzeti() =>
        $"{Watt} W, {Sertifika}, {(Moduler ? "modüler" : "modüler değil")}";
}
