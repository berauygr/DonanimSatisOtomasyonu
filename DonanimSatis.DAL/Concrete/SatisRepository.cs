using DonanimSatis.DAL.Abstract;
using DonanimSatis.Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace DonanimSatis.DAL.Concrete;

public class SatisRepository : Repository<Satis>, ISatisRepository
{
    public void SatisKaydet(Satis satis)
    {
        using var ctx = YeniBaglam();
        // Ya hepsi ya hiçbiri: stok düşme ve satış kaydı birlikte başarılı olmalı
        using var islem = ctx.Database.BeginTransaction();

        foreach (var detay in satis.Detaylar)
        {
            var urun = ctx.Urunler.Find(detay.UrunId)
                ?? throw new InvalidOperationException($"Ürün bulunamadı (Id: {detay.UrunId}).");

            if (urun.Stok < detay.Adet)
                throw new InvalidOperationException($"{urun.Ad} için yeterli stok yok. Mevcut stok: {urun.Stok}");

            urun.Stok -= detay.Adet;
        }

        ctx.Satislar.Add(satis);
        ctx.SaveChanges();
        islem.Commit();
    }

    public List<Satis> GetirDetayli()
    {
        using var ctx = YeniBaglam();
        return ctx.Satislar.AsNoTracking()
            .Include(s => s.Musteri)
            .Include(s => s.Kullanici)
            .Include(s => s.Detaylar).ThenInclude(d => d.Urun).ThenInclude(u => u.Marka)
            .OrderByDescending(s => s.OlusturmaTarihi)
            .ToList();
    }
}
