using DonanimSatis.Entities.Abstract;

namespace DonanimSatis.Entities.Concrete;

public class Marka : BaseEntity
{
    private string _ad;

    public string Ad
    {
        get => _ad;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Marka adı boş olamaz.");
            _ad = value.Trim();
        }
    }

    public List<Urun> Urunler { get; set; } = new();

    public override string ToString() => Ad;
}
