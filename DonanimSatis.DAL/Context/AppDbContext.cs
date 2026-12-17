using DonanimSatis.DAL.Ayarlar;
using DonanimSatis.Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace DonanimSatis.DAL.Context;

/// <summary>
/// Entity Framework Core'un veritabanıyla konuştuğu sınıf.
/// Tablolar (DbSet) ve aralarındaki ilişkiler burada tanımlanır.
/// </summary>
public class AppDbContext : DbContext
{
    public DbSet<Urun> Urunler => Set<Urun>();
    public DbSet<Marka> Markalar => Set<Marka>();
    public DbSet<Musteri> Musteriler => Set<Musteri>();
    public DbSet<Kullanici> Kullanicilar => Set<Kullanici>();
    public DbSet<Satis> Satislar => Set<Satis>();
    public DbSet<SatisDetay> SatisDetaylari => Set<SatisDetay>();
    public DbSet<Yorum> Yorumlar => Set<Yorum>();

    public AppDbContext() { }

    public AppDbContext(DbContextOptions<AppDbContext> secenekler) : base(secenekler) { }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
            optionsBuilder.UseSqlite(UygulamaAyarlari.BaglantiDizesi);
    }

    protected override void OnModelCreating(ModelBuilder mb)
    {
        // ---------- Ürün hiyerarşisi: TPH (Table Per Hierarchy) ----------
        // Tüm alt sınıflar tek "Urunler" tablosunda; hangi sınıf olduğu "UrunTipi" sütununda tutulur.
        mb.Entity<Urun>(e =>
        {
            e.ToTable("Urunler");
            e.HasDiscriminator<string>("UrunTipi")
                .HasValue<Islemci>("Islemci")
                .HasValue<EkranKarti>("EkranKarti")
                .HasValue<Anakart>("Anakart")
                .HasValue<Ram>("Ram")
                .HasValue<Depolama>("Depolama")
                .HasValue<GucKaynagi>("GucKaynagi");

            e.Property(u => u.Ad).IsRequired().HasMaxLength(150);
            e.Property(u => u.Aciklama).HasMaxLength(1000);
            // SQLite decimal türünde sıralama/karşılaştırma yapamaz, bu yüzden double olarak saklıyoruz
            e.Property(u => u.Fiyat).HasConversion<double>();

            e.HasOne(u => u.Marka)
                .WithMany(m => m.Urunler)
                .HasForeignKey(u => u.MarkaId)
                .OnDelete(DeleteBehavior.Restrict); // Ürünü olan marka silinemez
        });

        // Kardeş sınıflardaki aynı isimli özellikler aynı sütunu paylaşsın (tablo sade kalsın)
        mb.Entity<Islemci>().Property(x => x.Soket).HasColumnName("Soket").HasMaxLength(20);
        mb.Entity<Anakart>().Property(x => x.Soket).HasColumnName("Soket").HasMaxLength(20);

        mb.Entity<Islemci>().Property(x => x.TDP).HasColumnName("TDP");
        mb.Entity<EkranKarti>().Property(x => x.TDP).HasColumnName("TDP");

        mb.Entity<Anakart>().Property(x => x.BellekTipi).HasConversion<string>().HasColumnName("BellekTipi").HasMaxLength(10);
        mb.Entity<Ram>().Property(x => x.BellekTipi).HasConversion<string>().HasColumnName("BellekTipi").HasMaxLength(10);

        mb.Entity<Ram>().Property(x => x.KapasiteGB).HasColumnName("KapasiteGB");
        mb.Entity<Depolama>().Property(x => x.KapasiteGB).HasColumnName("KapasiteGB");

        mb.Entity<Depolama>().Property(x => x.Tip).HasConversion<string>().HasMaxLength(15);
        mb.Entity<Anakart>().Property(x => x.Yonga).HasMaxLength(20);
        mb.Entity<Anakart>().Property(x => x.FormFaktor).HasMaxLength(10);
        mb.Entity<GucKaynagi>().Property(x => x.Sertifika).HasMaxLength(30);

        // ---------- Marka ----------
        mb.Entity<Marka>(e =>
        {
            e.ToTable("Markalar");
            e.Property(m => m.Ad).IsRequired().HasMaxLength(50);
            e.HasIndex(m => m.Ad).IsUnique();
        });

        // ---------- Müşteri ----------
        mb.Entity<Musteri>(e =>
        {
            e.ToTable("Musteriler");
            e.Property(m => m.Ad).IsRequired().HasMaxLength(50);
            e.Property(m => m.Soyad).IsRequired().HasMaxLength(50);
            e.Property(m => m.Telefon).HasMaxLength(15);
            e.Property(m => m.Eposta).HasMaxLength(100);
            e.Property(m => m.Adres).HasMaxLength(250);
        });

        // ---------- Kullanıcı ----------
        mb.Entity<Kullanici>(e =>
        {
            e.ToTable("Kullanicilar");
            e.Property(k => k.KullaniciAdi).IsRequired().HasMaxLength(30);
            e.HasIndex(k => k.KullaniciAdi).IsUnique();
            e.Property(k => k.SifreHash).IsRequired().HasMaxLength(64);
            e.Property(k => k.AdSoyad).HasMaxLength(100);
            e.Property(k => k.Rol).HasConversion<string>().HasMaxLength(20);
        });

        // ---------- Satış ----------
        mb.Entity<Satis>(e =>
        {
            e.ToTable("Satislar");
            e.Property(s => s.ToplamTutar).HasConversion<double>();
            e.Property(s => s.Aciklama).HasMaxLength(500);

            e.HasOne(s => s.Musteri)
                .WithMany(m => m.Satislar)
                .HasForeignKey(s => s.MusteriId)
                .OnDelete(DeleteBehavior.Restrict); // Satışı olan müşteri silinemez

            e.HasOne(s => s.Kullanici)
                .WithMany(k => k.Satislar)
                .HasForeignKey(s => s.KullaniciId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ---------- Satış Detayı (Satış <-> Ürün çoka-çok ara tablo) ----------
        mb.Entity<SatisDetay>(e =>
        {
            e.ToTable("SatisDetaylari");
            e.Property(d => d.BirimFiyat).HasConversion<double>();

            e.HasOne(d => d.Satis)
                .WithMany(s => s.Detaylar)
                .HasForeignKey(d => d.SatisId)
                .OnDelete(DeleteBehavior.Cascade); // Satış silinirse satırları da silinir

            e.HasOne(d => d.Urun)
                .WithMany(u => u.SatisDetaylari)
                .HasForeignKey(d => d.UrunId)
                .OnDelete(DeleteBehavior.Restrict); // Satılmış ürün silinemez
        });

        // ---------- Yorum ----------
        mb.Entity<Yorum>(e =>
        {
            e.ToTable("Yorumlar");
            e.Property(y => y.Metin).IsRequired().HasMaxLength(1000);

            e.HasOne(y => y.Urun)
                .WithMany(u => u.Yorumlar)
                .HasForeignKey(y => y.UrunId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(y => y.Musteri)
                .WithMany(m => m.Yorumlar)
                .HasForeignKey(y => y.MusteriId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
