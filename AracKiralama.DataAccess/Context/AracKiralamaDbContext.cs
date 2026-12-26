using AracKiralama.Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace AracKiralama.DataAccess.Context;

public class AracKiralamaDbContext : DbContext
{
    public string DatabasePath { get; }

    public DbSet<Sube> Subeler => Set<Sube>();
    public DbSet<Arac> Araclar => Set<Arac>();
    public DbSet<BinekArac> BinekAraclar => Set<BinekArac>();
    public DbSet<SUV> SuvAraclar => Set<SUV>();
    public DbSet<TicariArac> TicariAraclar => Set<TicariArac>();
    public DbSet<ElektrikliArac> ElektrikliAraclar => Set<ElektrikliArac>();
    public DbSet<Musteri> Musteriler => Set<Musteri>();
    public DbSet<Kullanici> Kullanicilar => Set<Kullanici>();
    public DbSet<Kiralama> Kiralamalar => Set<Kiralama>();
    public DbSet<Odeme> Odemeler => Set<Odeme>();
    public DbSet<BakimKaydi> BakimKayitlari => Set<BakimKaydi>();
    public DbSet<BelgeUyarisi> BelgeUyarilari => Set<BelgeUyarisi>();
    public DbSet<AiSorgu> AiSorgulari => Set<AiSorgu>();

    public AracKiralamaDbContext()
        : this(Path.Combine(AppContext.BaseDirectory, "arackiralama.db"))
    {
    }

    public AracKiralamaDbContext(string databasePath)
    {
        DatabasePath = databasePath;
    }

    public AracKiralamaDbContext(DbContextOptions<AracKiralamaDbContext> options)
        : base(options)
    {
        DatabasePath = string.Empty;
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite($"Data Source={DatabasePath}");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // TPH (Table Per Hierarchy) - tüm araç tipleri tek tabloda saklanır.
        modelBuilder.Entity<Arac>(entity =>
        {
            entity.ToTable("Araclar");
            entity.HasKey(a => a.Id);
            entity.HasIndex(a => a.Plaka).IsUnique();
            entity.Property(a => a.Plaka).HasMaxLength(20).IsRequired();
            entity.Property(a => a.Marka).HasMaxLength(60).IsRequired();
            entity.Property(a => a.Model).HasMaxLength(60).IsRequired();
            entity.Property(a => a.GunlukBazUcret).HasPrecision(10, 2);

            entity.HasDiscriminator<string>("AracTipi")
                  .HasValue<BinekArac>("Binek")
                  .HasValue<SUV>("SUV")
                  .HasValue<TicariArac>("Ticari")
                  .HasValue<ElektrikliArac>("Elektrikli");

            entity.HasOne(a => a.Sube)
                  .WithMany(s => s.Araclar)
                  .HasForeignKey(a => a.SubeId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Sube>(entity =>
        {
            entity.ToTable("Subeler");
            entity.HasKey(s => s.Id);
            entity.Property(s => s.SubeAdi).HasMaxLength(100).IsRequired();
            entity.Property(s => s.Sehir).HasMaxLength(50).IsRequired();
            entity.Property(s => s.Telefon).HasMaxLength(25);
        });

        modelBuilder.Entity<Musteri>(entity =>
        {
            entity.ToTable("Musteriler");
            entity.HasKey(m => m.Id);
            entity.HasIndex(m => m.TcKimlikNo).IsUnique();
            entity.Property(m => m.TcKimlikNo).HasMaxLength(11).IsRequired();
            entity.Property(m => m.AdSoyad).HasMaxLength(120).IsRequired();
            entity.Property(m => m.Email).HasMaxLength(120);
        });

        modelBuilder.Entity<Kullanici>(entity =>
        {
            entity.ToTable("Kullanicilar");
            entity.HasKey(k => k.Id);
            entity.HasIndex(k => k.KullaniciAdi).IsUnique();
            entity.Property(k => k.KullaniciAdi).HasMaxLength(50).IsRequired();
            entity.Property(k => k.SifreHash).HasMaxLength(200).IsRequired();
        });

        modelBuilder.Entity<Kiralama>(entity =>
        {
            entity.ToTable("Kiralamalar");
            entity.HasKey(k => k.Id);
            entity.Property(k => k.ToplamTutar).HasPrecision(12, 2);
            entity.Property(k => k.Depozito).HasPrecision(12, 2);
            entity.Property(k => k.GecikmeUcreti).HasPrecision(12, 2);
            entity.Property(k => k.KmAsimUcreti).HasPrecision(12, 2);
            entity.Property(k => k.HasarKesintisi).HasPrecision(12, 2);
            entity.Ignore(k => k.GenelToplam);

            entity.HasOne(k => k.Arac)
                  .WithMany(a => a.Kiralamalar)
                  .HasForeignKey(k => k.AracId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(k => k.Musteri)
                  .WithMany(m => m.Kiralamalar)
                  .HasForeignKey(k => k.MusteriId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(k => k.Kullanici)
                  .WithMany(u => u.OlusturulanKiralamalar)
                  .HasForeignKey(k => k.KullaniciId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Odeme>(entity =>
        {
            entity.ToTable("Odemeler");
            entity.HasKey(o => o.Id);
            entity.Property(o => o.Tutar).HasPrecision(12, 2);

            entity.HasOne(o => o.Kiralama)
                  .WithMany(k => k.Odemeler)
                  .HasForeignKey(o => o.KiralamaId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<BakimKaydi>(entity =>
        {
            entity.ToTable("BakimKayitlari");
            entity.HasKey(b => b.Id);
            entity.Property(b => b.Maliyet).HasPrecision(12, 2);

            entity.HasOne(b => b.Arac)
                  .WithMany(a => a.BakimKayitlari)
                  .HasForeignKey(b => b.AracId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<BelgeUyarisi>(entity =>
        {
            entity.ToTable("BelgeUyarilari");
            entity.HasKey(b => b.Id);
            entity.Property(b => b.Ucret).HasPrecision(10, 2);
            entity.Ignore(b => b.KalanGun);

            entity.HasOne(b => b.Arac)
                  .WithMany(a => a.BelgeUyarilari)
                  .HasForeignKey(b => b.AracId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AiSorgu>(entity =>
        {
            entity.ToTable("AiSorgulari");
            entity.HasKey(q => q.Id);

            entity.HasOne(q => q.Kullanici)
                  .WithMany(u => u.AiSorgulari)
                  .HasForeignKey(q => q.KullaniciId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
