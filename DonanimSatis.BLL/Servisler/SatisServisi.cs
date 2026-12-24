using DonanimSatis.BLL.Exceptions;
using DonanimSatis.BLL.Modeller;
using DonanimSatis.DAL.Abstract;
using DonanimSatis.DAL.Concrete;
using DonanimSatis.Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace DonanimSatis.BLL.Servisler;

/// <summary>
/// Satış işlemleri. Satış, sepet üzerinden yapılır; bu yüzden
/// BaseServis'teki tek nesnelik Ekle yerine kendi SatisYap metodu vardır.
/// </summary>
public class SatisServisi
{
    private readonly ISatisRepository _repo;

    public SatisServisi() : this(new SatisRepository()) { }

    public SatisServisi(ISatisRepository repo)
    {
        _repo = repo ?? throw new ArgumentNullException(nameof(repo));
    }

    public List<Satis> Listele() => _repo.GetirDetayli();

    /// <summary>Faturası basılacak satış: müşteri, personel ve ürünleriyle birlikte.</summary>
    public Satis DetayliGetir(int satisId) =>
        Listele().FirstOrDefault(s => s.Id == satisId)
        ?? throw new ValidationException("Satış kaydı bulunamadı.");

    /// <summary>Bir müşterinin tüm alışverişleri (en yeni önce).</summary>
    public List<Satis> MusteriSatislari(int musteriId) =>
        Listele().Where(s => s.MusteriId == musteriId).ToList();

    public Satis SatisYap(int musteriId, Sepet sepet, string aciklama = null)
    {
        if (!Oturum.GirisYapildiMi)
            throw new ValidationException("Satış yapmak için önce giriş yapmalısınız.");
        if (musteriId <= 0)
            throw new ValidationException("Lütfen bir müşteri seçin.");
        if (sepet == null || sepet.BosMu)
            throw new ValidationException("Sepet boş. Önce ürün ekleyin.");

        var satis = new Satis
        {
            MusteriId = musteriId,
            KullaniciId = Oturum.AktifKullanici.Id,
            Aciklama = aciklama
        };

        // Sadece Id'leri veriyoruz; satış anındaki fiyat BirimFiyat olarak saklanır
        foreach (var kalem in sepet.Kalemler)
        {
            satis.Detaylar.Add(new SatisDetay
            {
                UrunId = kalem.Urun.Id,
                Adet = kalem.Adet,
                BirimFiyat = kalem.Urun.Fiyat
            });
        }

        satis.ToplamiHesapla();

        try
        {
            _repo.SatisKaydet(satis);
        }
        catch (InvalidOperationException ex)
        {
            throw new ValidationException(ex.Message, ex);
        }
        catch (DbUpdateException ex)
        {
            throw new ValidationException("Satış kaydedilemedi: " + (ex.InnerException?.Message ?? ex.Message), ex);
        }

        sepet.Temizle();
        return satis;
    }
}
