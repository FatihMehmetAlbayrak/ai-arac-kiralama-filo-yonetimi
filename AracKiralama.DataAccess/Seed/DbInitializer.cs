using AracKiralama.DataAccess.Context;
using AracKiralama.DataAccess.Security;
using AracKiralama.Entities.Enums;
using AracKiralama.Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace AracKiralama.DataAccess.Seed;

public static class DbInitializer
{
    public static void Initialize(AracKiralamaDbContext context)
    {
        if (context.Database.GetMigrations().Any())
            context.Database.Migrate();
        else
            context.Database.EnsureCreated();

        if (context.Subeler.Any())
            return;

        var merkezSube = new Sube { SubeAdi = "Merkez Şube", Sehir = "İstanbul", Telefon = "0212 555 0101" };
        var ankaraSube = new Sube { SubeAdi = "Çankaya Şube", Sehir = "Ankara", Telefon = "0312 555 0202" };
        var izmirSube = new Sube { SubeAdi = "Alsancak Şube", Sehir = "İzmir", Telefon = "0232 555 0303" };
        context.Subeler.AddRange(merkezSube, ankaraSube, izmirSube);
        context.SaveChanges();

        var admin = new Kullanici
        {
            KullaniciAdi = "admin",
            SifreHash = PasswordHasher.Hash("admin123"),
            AdSoyad = "Sistem Yöneticisi",
            Rol = KullaniciRolu.Admin
        };
        var personel = new Kullanici
        {
            KullaniciAdi = "personel",
            SifreHash = PasswordHasher.Hash("personel123"),
            AdSoyad = "Kiralama Uzmanı",
            Rol = KullaniciRolu.Personel
        };
        context.Kullanicilar.AddRange(admin, personel);
        context.SaveChanges();

        var araclar = new List<Arac>
        {
            new BinekArac
            {
                SubeId = merkezSube.Id, Plaka = "34ABC101", Marka = "Toyota", Model = "Corolla", Yil = 2024,
                YakitTuru = YakitTuru.Hibrit, VitesTuru = VitesTuru.Otomatik, GunlukBazUcret = 1650m,
                GuncelKm = 18500, SonrakiBakimKm = 20000, KoltukSayisi = 5, BagajHacmiLt = 471, KapiSayisi = 4,
                Durum = AracDurumu.Musait
            },
            new BinekArac
            {
                SubeId = ankaraSube.Id, Plaka = "06DEF202", Marka = "Renault", Model = "Clio", Yil = 2023,
                YakitTuru = YakitTuru.Benzin, VitesTuru = VitesTuru.Manuel, GunlukBazUcret = 1150m,
                GuncelKm = 29400, SonrakiBakimKm = 30000, KoltukSayisi = 5, BagajHacmiLt = 391, KapiSayisi = 5,
                Durum = AracDurumu.Musait
            },
            new SUV
            {
                SubeId = merkezSube.Id, Plaka = "34GHI303", Marka = "Volkswagen", Model = "Tiguan", Yil = 2024,
                YakitTuru = YakitTuru.Dizel, VitesTuru = VitesTuru.Otomatik, GunlukBazUcret = 2600m,
                GuncelKm = 14200, SonrakiBakimKm = 30000, KoltukSayisi = 5, BagajHacmiLt = 615, DortCekerMi = true,
                Durum = AracDurumu.Musait
            },
            new SUV
            {
                SubeId = izmirSube.Id, Plaka = "35JKL404", Marka = "Peugeot", Model = "3008", Yil = 2023,
                YakitTuru = YakitTuru.Benzin, VitesTuru = VitesTuru.Otomatik, GunlukBazUcret = 2250m,
                GuncelKm = 34500, SonrakiBakimKm = 45000, KoltukSayisi = 5, BagajHacmiLt = 520, DortCekerMi = false,
                Durum = AracDurumu.Bakimda
            },
            new TicariArac
            {
                SubeId = merkezSube.Id, Plaka = "34MNO505", Marka = "Ford", Model = "Transit", Yil = 2022,
                YakitTuru = YakitTuru.Dizel, VitesTuru = VitesTuru.Manuel, GunlukBazUcret = 2400m,
                GuncelKm = 61000, SonrakiBakimKm = 65000, KoltukSayisi = 3, BagajHacmiLt = 9500, TasimaKapasitesiTon = 1.8,
                Durum = AracDurumu.Musait
            },
            new ElektrikliArac
            {
                SubeId = izmirSube.Id, Plaka = "35ELK606", Marka = "TOGG", Model = "T10X V2", Yil = 2025,
                YakitTuru = YakitTuru.Elektrik, VitesTuru = VitesTuru.Otomatik, GunlukBazUcret = 2900m,
                GuncelKm = 6800, SonrakiBakimKm = 25000, KoltukSayisi = 5, BagajHacmiLt = 441,
                MenzilKm = 523, BataryaKapasitesiKwh = 88.5m,
                Durum = AracDurumu.Musait
            }
        };
        context.Araclar.AddRange(araclar);
        context.SaveChanges();

        var musteriler = new List<Musteri>
        {
            new()
            {
                AdSoyad = "Ahmet Yılmaz", TcKimlikNo = "12345678901", Telefon = "0532 111 2233",
                Email = "ahmet.yilmaz@example.com", EhliyetSinifi = "B",
                EhliyetTarihi = new DateTime(2016, 5, 12), MusteriSegmenti = MusteriSegmenti.Bireysel
            },
            new()
            {
                AdSoyad = "Elif Demir", TcKimlikNo = "98765432109", Telefon = "0533 444 5566",
                Email = "elif.demir@example.com", EhliyetSinifi = "B",
                EhliyetTarihi = new DateTime(2019, 8, 20), MusteriSegmenti = MusteriSegmenti.Kurumsal
            }
        };
        context.Musteriler.AddRange(musteriler);
        context.SaveChanges();

        var bakim = new BakimKaydi
        {
            AracId = araclar[3].Id,
            BakimTarihi = DateTime.Today.AddDays(-2),
            IslemTuru = BakimIslemTuru.Periyodik,
            YapilanKm = 34500,
            Maliyet = 6850m,
            ServisAdi = "Ege Yetkili Servis",
            Aciklama = "Yağ, filtre ve fren balatası kontrolü.",
            TamamlandiMi = false
        };
        context.BakimKayitlari.Add(bakim);

        var belgeler = new List<BelgeUyarisi>
        {
            new()
            {
                AracId = araclar[0].Id, BelgeTipi = BelgeTipi.TrafikSigortasi,
                BaslangicTarihi = DateTime.Today.AddMonths(-11).AddDays(-18),
                BitisTarihi = DateTime.Today.AddDays(12), Ucret = 9500m
            },
            new()
            {
                AracId = araclar[1].Id, BelgeTipi = BelgeTipi.Muayene,
                BaslangicTarihi = DateTime.Today.AddYears(-2).AddDays(25),
                BitisTarihi = DateTime.Today.AddDays(25), Ucret = 1821m
            },
            new()
            {
                AracId = araclar[2].Id, BelgeTipi = BelgeTipi.Kasko,
                BaslangicTarihi = DateTime.Today.AddMonths(-6),
                BitisTarihi = DateTime.Today.AddMonths(6), Ucret = 24000m
            }
        };
        context.BelgeUyarilari.AddRange(belgeler);
        context.SaveChanges();
    }

    public static string HashPassword(string plainPassword) => PasswordHasher.Hash(plainPassword);
}
