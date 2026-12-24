using DonanimSatis.BLL.Exceptions;
using DonanimSatis.DAL.Abstract;
using DonanimSatis.DAL.Concrete;
using DonanimSatis.Entities.Concrete;

namespace DonanimSatis.BLL.Servisler;

public class UrunServisi : BaseServis<Urun>
{
    private readonly IUrunRepository _urunRepo;

    public UrunServisi() : this(new UrunRepository()) { }

    public UrunServisi(IUrunRepository repo) : base(repo)
    {
        _urunRepo = repo;
    }

    /// <summary>Tüm ürünler, marka bilgisiyle, kategori ve fiyata göre sıralı.</summary>
    public override List<Urun> Listele() => _urunRepo.GetirMarkaIle();

    public List<Urun> StoktakileriGetir() => _urunRepo.GetirStoktakiler();

    /// <summary>Generic metot: TipeGoreGetir&lt;EkranKarti&gt;() sadece ekran kartlarını döndürür.</summary>
    public List<TUrun> TipeGoreGetir<TUrun>() where TUrun : Urun => _urunRepo.GetirTipe<TUrun>();

    public List<Urun> Ara(string metin)
    {
        if (string.IsNullOrWhiteSpace(metin))
            return Listele();

        metin = metin.Trim();
        return Listele()
            .Where(u => u.ToString().Contains(metin, StringComparison.CurrentCultureIgnoreCase)
                     || u.KategoriAdi.Contains(metin, StringComparison.CurrentCultureIgnoreCase))
            .ToList();
    }

    /// <summary>Rol yetkisi: ürün silme sadece yöneticiye açık (arayüzde buton gizlense de kural burada).</summary>
    public override void Sil(int id)
    {
        if (!Oturum.AdminMi)
            throw new ValidationException("Ürün silme yetkisi sadece yöneticidedir.");
        base.Sil(id);
    }

    /// <summary>
    /// Ad, fiyat ve stok zaten Urun sınıfının property'lerinde doğrulanıyor (kapsülleme).
    /// Burada türe özel kurallar kontrol edilir.
    /// </summary>
    protected override void Dogrula(Urun urun)
    {
        if (urun.MarkaId <= 0)
            throw new ValidationException("Lütfen bir marka seçin.");

        // Desen eşleştirme (pattern matching) ile ürünün gerçek türüne göre kontrol
        switch (urun)
        {
            case Islemci islemci when string.IsNullOrWhiteSpace(islemci.Soket):
                throw new ValidationException("İşlemci için soket bilgisi zorunludur.");
            case Islemci islemci2 when islemci2.CekirdekSayisi <= 0 || islemci2.IzlekSayisi < islemci2.CekirdekSayisi:
                throw new ValidationException("Çekirdek sayısı 0'dan büyük, izlek sayısı da çekirdek sayısından az olmamalı.");
            case Anakart anakart when string.IsNullOrWhiteSpace(anakart.Soket):
                throw new ValidationException("Anakart için soket bilgisi zorunludur.");
            case Anakart anakart2 when anakart2.RamSlotSayisi <= 0:
                throw new ValidationException("Anakartın RAM yuvası sayısı 0'dan büyük olmalıdır.");
            case Ram ram when ram.KapasiteGB <= 0 || ram.HizMHz <= 0 || ram.ModulSayisi <= 0:
                throw new ValidationException("RAM için kapasite, hız ve modül sayısı 0'dan büyük olmalıdır.");
            case EkranKarti ekranKarti when ekranKarti.VramGB <= 0:
                throw new ValidationException("Ekran kartı için VRAM miktarı 0'dan büyük olmalıdır.");
            case Depolama depolama when depolama.KapasiteGB <= 0:
                throw new ValidationException("Depolama kapasitesi 0'dan büyük olmalıdır.");
            case GucKaynagi gucKaynagi when gucKaynagi.Watt <= 0:
                throw new ValidationException("Güç kaynağının watt değeri 0'dan büyük olmalıdır.");
        }
    }
}
