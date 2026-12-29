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

        // 1) Şubeler (5)
        var merkezSube = new Sube { SubeAdi = "Merkez Şube", Sehir = "İstanbul", Telefon = "0212 555 0101" };
        var ankaraSube = new Sube { SubeAdi = "Çankaya Şube", Sehir = "Ankara", Telefon = "0312 555 0202" };
        var izmirSube = new Sube { SubeAdi = "Alsancak Şube", Sehir = "İzmir", Telefon = "0232 555 0303" };
        var antalyaSube = new Sube { SubeAdi = "Lara Şube", Sehir = "Antalya", Telefon = "0242 555 0404" };
        var bursaSube = new Sube { SubeAdi = "Nilüfer Şube", Sehir = "Bursa", Telefon = "0224 555 0505" };
        context.Subeler.AddRange(merkezSube, ankaraSube, izmirSube, antalyaSube, bursaSube);
        context.SaveChanges();

        // 2) Kullanıcılar (4)
        var admin = new Kullanici { KullaniciAdi = "admin", SifreHash = PasswordHasher.Hash("admin123"), AdSoyad = "Sistem Yöneticisi", Rol = KullaniciRolu.Admin };
        var personel = new Kullanici { KullaniciAdi = "personel", SifreHash = PasswordHasher.Hash("personel123"), AdSoyad = "Kiralama Uzmanı", Rol = KullaniciRolu.Personel };
        var filoYoneticisi = new Kullanici { KullaniciAdi = "filo_yonetici", SifreHash = PasswordHasher.Hash("filo123"), AdSoyad = "Selin Arslan", Rol = KullaniciRolu.Admin };
        var musteriTemsilcisi = new Kullanici { KullaniciAdi = "musteri_temsilci", SifreHash = PasswordHasher.Hash("temsilci123"), AdSoyad = "Mert Kaya", Rol = KullaniciRolu.Personel };
        context.Kullanicilar.AddRange(admin, personel, filoYoneticisi, musteriTemsilcisi);
        context.SaveChanges();

        // 3) Araç Filosu (14 araç — Binek, SUV, Ticari, Elektrikli)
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
            },
            new BinekArac
            {
                SubeId = antalyaSube.Id, Plaka = "07ANT707", Marka = "Fiat", Model = "Egea", Yil = 2024,
                YakitTuru = YakitTuru.Dizel, VitesTuru = VitesTuru.Otomatik, GunlukBazUcret = 1350m,
                GuncelKm = 22100, SonrakiBakimKm = 35000, KoltukSayisi = 5, BagajHacmiLt = 520, KapiSayisi = 4,
                Durum = AracDurumu.Kirada
            },
            new SUV
            {
                SubeId = antalyaSube.Id, Plaka = "07SUV808", Marka = "Hyundai", Model = "Tucson", Yil = 2025,
                YakitTuru = YakitTuru.Hibrit, VitesTuru = VitesTuru.Otomatik, GunlukBazUcret = 2750m,
                GuncelKm = 9400, SonrakiBakimKm = 25000, KoltukSayisi = 5, BagajHacmiLt = 577, DortCekerMi = true,
                Durum = AracDurumu.Kirada
            },
            new ElektrikliArac
            {
                SubeId = merkezSube.Id, Plaka = "34TSL909", Marka = "Tesla", Model = "Model Y", Yil = 2025,
                YakitTuru = YakitTuru.Elektrik, VitesTuru = VitesTuru.Otomatik, GunlukBazUcret = 3400m,
                GuncelKm = 5100, SonrakiBakimKm = 20000, KoltukSayisi = 5, BagajHacmiLt = 854,
                MenzilKm = 533, BataryaKapasitesiKwh = 75.0m,
                Durum = AracDurumu.Musait
            },
            new BinekArac
            {
                SubeId = bursaSube.Id, Plaka = "16BRS110", Marka = "Skoda", Model = "Octavia", Yil = 2023,
                YakitTuru = YakitTuru.Benzin, VitesTuru = VitesTuru.Otomatik, GunlukBazUcret = 1950m,
                GuncelKm = 41200, SonrakiBakimKm = 45000, KoltukSayisi = 5, BagajHacmiLt = 600, KapiSayisi = 5,
                Durum = AracDurumu.Musait
            },
            new TicariArac
            {
                SubeId = bursaSube.Id, Plaka = "16TCR220", Marka = "Mercedes-Benz", Model = "Sprinter", Yil = 2023,
                YakitTuru = YakitTuru.Dizel, VitesTuru = VitesTuru.Manuel, GunlukBazUcret = 3100m,
                GuncelKm = 54800, SonrakiBakimKm = 60000, KoltukSayisi = 3, BagajHacmiLt = 11000, TasimaKapasitesiTon = 2.2,
                Durum = AracDurumu.Bakimda
            },
            new BinekArac
            {
                SubeId = ankaraSube.Id, Plaka = "06ANK330", Marka = "Honda", Model = "Civic", Yil = 2022,
                YakitTuru = YakitTuru.LPG, VitesTuru = VitesTuru.Otomatik, GunlukBazUcret = 1550m,
                GuncelKm = 48700, SonrakiBakimKm = 50000, KoltukSayisi = 5, BagajHacmiLt = 512, KapiSayisi = 4,
                Durum = AracDurumu.Musait
            },
            new SUV
            {
                SubeId = ankaraSube.Id, Plaka = "06QSQ440", Marka = "Nissan", Model = "Qashqai", Yil = 2024,
                YakitTuru = YakitTuru.Hibrit, VitesTuru = VitesTuru.Otomatik, GunlukBazUcret = 2450m,
                GuncelKm = 16300, SonrakiBakimKm = 30000, KoltukSayisi = 5, BagajHacmiLt = 504, DortCekerMi = false,
                Durum = AracDurumu.Musait
            },
            new BinekArac
            {
                SubeId = izmirSube.Id, Plaka = "35PSF550", Marka = "Opel", Model = "Astra", Yil = 2021,
                YakitTuru = YakitTuru.Benzin, VitesTuru = VitesTuru.Manuel, GunlukBazUcret = 1200m,
                GuncelKm = 79500, SonrakiBakimKm = 80000, KoltukSayisi = 5, BagajHacmiLt = 422, KapiSayisi = 5,
                Durum = AracDurumu.Pasif
            }
        };
        context.Araclar.AddRange(araclar);
        context.SaveChanges();

        // 4) Müşteriler (8)
        var musteriler = new List<Musteri>
        {
            new() { AdSoyad = "Ahmet Yılmaz", TcKimlikNo = "12345678901", Telefon = "0532 111 2233", Email = "ahmet.yilmaz@example.com", EhliyetSinifi = "B", EhliyetTarihi = new DateTime(2016, 5, 12), MusteriSegmenti = MusteriSegmenti.Bireysel },
            new() { AdSoyad = "Elif Demir", TcKimlikNo = "98765432109", Telefon = "0533 444 5566", Email = "elif.demir@example.com", EhliyetSinifi = "B", EhliyetTarihi = new DateTime(2019, 8, 20), MusteriSegmenti = MusteriSegmenti.Kurumsal },
            new() { AdSoyad = "Caner Özkan", TcKimlikNo = "23456789012", Telefon = "0535 222 3344", Email = "caner.ozkan@example.com", EhliyetSinifi = "B", EhliyetTarihi = new DateTime(2014, 3, 10), MusteriSegmenti = MusteriSegmenti.Kurumsal },
            new() { AdSoyad = "Zeynep Aydın", TcKimlikNo = "34567890123", Telefon = "0536 333 4455", Email = "zeynep.aydin@example.com", EhliyetSinifi = "B", EhliyetTarihi = new DateTime(2020, 11, 5), MusteriSegmenti = MusteriSegmenti.Bireysel },
            new() { AdSoyad = "Burak Şahin", TcKimlikNo = "45678901234", Telefon = "0537 444 5566", Email = "burak.sahin@example.com", EhliyetSinifi = "C", EhliyetTarihi = new DateTime(2015, 7, 18), MusteriSegmenti = MusteriSegmenti.Kurumsal },
            new() { AdSoyad = "Ayşe Çelik", TcKimlikNo = "56789012345", Telefon = "0538 555 6677", Email = "ayse.celik@example.com", EhliyetSinifi = "B", EhliyetTarihi = new DateTime(2018, 2, 27), MusteriSegmenti = MusteriSegmenti.Bireysel },
            new() { AdSoyad = "Emre Koç", TcKimlikNo = "67890123456", Telefon = "0539 666 7788", Email = "emre.koc@example.com", EhliyetSinifi = "B", EhliyetTarihi = new DateTime(2017, 9, 14), MusteriSegmenti = MusteriSegmenti.Bireysel },
            new() { AdSoyad = "Deniz Aksoy", TcKimlikNo = "78901234567", Telefon = "0542 777 8899", Email = "deniz.aksoy@example.com", EhliyetSinifi = "B", EhliyetTarihi = new DateTime(2021, 1, 9), MusteriSegmenti = MusteriSegmenti.Kurumsal }
        };
        context.Musteriler.AddRange(musteriler);
        context.SaveChanges();

        // 5) Kiralamalar (6 — Tamamlandı, Aktif, Rezerve, İptal)
        var kiralama1 = new Kiralama
        {
            AracId = araclar[0].Id, MusteriId = musteriler[0].Id, KullaniciId = admin.Id,
            BaslangicTarihi = DateTime.Today.AddDays(-25), PlanlananBitisTarihi = DateTime.Today.AddDays(-20),
            GercekTeslimTarihi = DateTime.Today.AddDays(-20), CikisKm = 17900, DonusKm = 18500, GunlukKmLimiti = 300,
            ToplamTutar = 8250m, Depozito = 3300m, DepozitoIadeEdildi = true,
            Durum = KiralamaDurumu.Tamamlandi, HasarNotu = "Sorunsuz teslim alındı."
        };
        var kiralama2 = new Kiralama
        {
            AracId = araclar[2].Id, MusteriId = musteriler[1].Id, KullaniciId = personel.Id,
            BaslangicTarihi = DateTime.Today.AddDays(-12), PlanlananBitisTarihi = DateTime.Today.AddDays(-7),
            GercekTeslimTarihi = DateTime.Today.AddDays(-6), CikisKm = 12300, DonusKm = 14200, GunlukKmLimiti = 300,
            ToplamTutar = 14300m, Depozito = 7800m, GecikmeUcreti = 3250m, KmAsimUcreti = 450m,
            DepozitoIadeEdildi = true, Durum = KiralamaDurumu.Tamamlandi, HasarNotu = "1 gün geç teslim edildi, temiz."
        };
        var kiralama3 = new Kiralama
        {
            AracId = araclar[6].Id, MusteriId = musteriler[3].Id, KullaniciId = personel.Id,
            BaslangicTarihi = DateTime.Today.AddDays(-2), PlanlananBitisTarihi = DateTime.Today.AddDays(3),
            CikisKm = 22100, GunlukKmLimiti = 300, ToplamTutar = 6750m, Depozito = 2700m,
            Durum = KiralamaDurumu.Aktif
        };
        var kiralama4 = new Kiralama
        {
            AracId = araclar[7].Id, MusteriId = musteriler[2].Id, KullaniciId = filoYoneticisi.Id,
            BaslangicTarihi = DateTime.Today.AddDays(-1), PlanlananBitisTarihi = DateTime.Today.AddDays(6),
            CikisKm = 9400, GunlukKmLimiti = 350, ToplamTutar = 19057.50m, Depozito = 8250m,
            Durum = KiralamaDurumu.Aktif
        };
        var kiralama5 = new Kiralama
        {
            AracId = araclar[8].Id, MusteriId = musteriler[7].Id, KullaniciId = musteriTemsilcisi.Id,
            BaslangicTarihi = DateTime.Today.AddDays(5), PlanlananBitisTarihi = DateTime.Today.AddDays(10),
            CikisKm = 5100, GunlukKmLimiti = 300, ToplamTutar = 16150m, Depozito = 8500m,
            Durum = KiralamaDurumu.Rezerve
        };
        var kiralama6 = new Kiralama
        {
            AracId = araclar[9].Id, MusteriId = musteriler[5].Id, KullaniciId = personel.Id,
            BaslangicTarihi = DateTime.Today.AddDays(-15), PlanlananBitisTarihi = DateTime.Today.AddDays(-12),
            CikisKm = 41200, GunlukKmLimiti = 300, ToplamTutar = 5850m, Depozito = 3900m,
            Durum = KiralamaDurumu.Iptal, HasarNotu = "Müşteri plan değişikliği nedeniyle iptal etti."
        };
        context.Kiralamalar.AddRange(kiralama1, kiralama2, kiralama3, kiralama4, kiralama5, kiralama6);
        context.SaveChanges();

        // 6) Ödemeler (6)
        context.Odemeler.AddRange(
            new Odeme { KiralamaId = kiralama1.Id, Tutar = 8250m, OdemeTarihi = DateTime.Today.AddDays(-25), OdemeYontemi = OdemeYontemi.KrediKarti, OdemeTipi = OdemeTipi.KiraOdemesi, Aciklama = "Tam kira tahsilatı" },
            new Odeme { KiralamaId = kiralama1.Id, Tutar = 3300m, OdemeTarihi = DateTime.Today.AddDays(-20), OdemeYontemi = OdemeYontemi.Havale, OdemeTipi = OdemeTipi.DepozitoIadesi, Aciklama = "Kesintisiz depozito iadesi" },
            new Odeme { KiralamaId = kiralama2.Id, Tutar = 14300m, OdemeTarihi = DateTime.Today.AddDays(-12), OdemeYontemi = OdemeYontemi.Havale, OdemeTipi = OdemeTipi.KiraOdemesi, Aciklama = "Kurumsal kira tahsilatı" },
            new Odeme { KiralamaId = kiralama2.Id, Tutar = 3700m, OdemeTarihi = DateTime.Today.AddDays(-6), OdemeYontemi = OdemeYontemi.KrediKarti, OdemeTipi = OdemeTipi.GecikmeCezasi, Aciklama = "Gecikme ve KM aşım ücreti" },
            new Odeme { KiralamaId = kiralama3.Id, Tutar = 6750m, OdemeTarihi = DateTime.Today.AddDays(-2), OdemeYontemi = OdemeYontemi.KrediKarti, OdemeTipi = OdemeTipi.KiraOdemesi, Aciklama = "Kira ön tahsilatı" },
            new Odeme { KiralamaId = kiralama4.Id, Tutar = 10000m, OdemeTarihi = DateTime.Today.AddDays(-1), OdemeYontemi = OdemeYontemi.Havale, OdemeTipi = OdemeTipi.KiraOdemesi, Aciklama = "Kısmi kira tahsilatı" }
        );

        // 7) Bakım Kayıtları (5)
        context.BakimKayitlari.AddRange(
            new BakimKaydi { AracId = araclar[3].Id, BakimTarihi = DateTime.Today.AddDays(-2), IslemTuru = BakimIslemTuru.Periyodik, YapilanKm = 34500, Maliyet = 6850m, ServisAdi = "Ege Yetkili Servis", Aciklama = "Yağ, filtre ve fren balatası kontrolü.", TamamlandiMi = false },
            new BakimKaydi { AracId = araclar[10].Id, BakimTarihi = DateTime.Today.AddDays(-1), IslemTuru = BakimIslemTuru.Ariza, YapilanKm = 54800, Maliyet = 12400m, ServisAdi = "Marmara Ticari Servis", Aciklama = "Enjektör ve turbo hattı kontrolü.", TamamlandiMi = false },
            new BakimKaydi { AracId = araclar[0].Id, BakimTarihi = DateTime.Today.AddDays(-90), IslemTuru = BakimIslemTuru.Lastik, YapilanKm = 15000, Maliyet = 9600m, ServisAdi = "İstanbul Lastik Merkezi", Aciklama = "Kış lastiği değişimi ve balans.", TamamlandiMi = true, TamamlanmaTarihi = DateTime.Today.AddDays(-89) },
            new BakimKaydi { AracId = araclar[4].Id, BakimTarihi = DateTime.Today.AddDays(-60), IslemTuru = BakimIslemTuru.Periyodik, YapilanKm = 55000, Maliyet = 8200m, ServisAdi = "Ford Ticari Servis", Aciklama = "55.000 km ağır bakım.", TamamlandiMi = true, TamamlanmaTarihi = DateTime.Today.AddDays(-58) },
            new BakimKaydi { AracId = araclar[11].Id, BakimTarihi = DateTime.Today.AddDays(-40), IslemTuru = BakimIslemTuru.Hasar, YapilanKm = 46200, Maliyet = 5400m, ServisAdi = "Başkent Kaporta", Aciklama = "Arka tampon lokal boya.", TamamlandiMi = true, TamamlanmaTarihi = DateTime.Today.AddDays(-37) }
        );

        // 8) Belge Uyarıları (7)
        context.BelgeUyarilari.AddRange(
            new BelgeUyarisi { AracId = araclar[13].Id, BelgeTipi = BelgeTipi.Muayene, BaslangicTarihi = DateTime.Today.AddYears(-2).AddDays(-5), BitisTarihi = DateTime.Today.AddDays(-5), Ucret = 1821m },
            new BelgeUyarisi { AracId = araclar[0].Id, BelgeTipi = BelgeTipi.TrafikSigortasi, BaslangicTarihi = DateTime.Today.AddMonths(-11).AddDays(-18), BitisTarihi = DateTime.Today.AddDays(12), Ucret = 9500m },
            new BelgeUyarisi { AracId = araclar[1].Id, BelgeTipi = BelgeTipi.Muayene, BaslangicTarihi = DateTime.Today.AddYears(-2).AddDays(25), BitisTarihi = DateTime.Today.AddDays(25), Ucret = 1821m },
            new BelgeUyarisi { AracId = araclar[4].Id, BelgeTipi = BelgeTipi.Kasko, BaslangicTarihi = DateTime.Today.AddMonths(-11).AddDays(-2), BitisTarihi = DateTime.Today.AddDays(28), Ucret = 19500m },
            new BelgeUyarisi { AracId = araclar[2].Id, BelgeTipi = BelgeTipi.Kasko, BaslangicTarihi = DateTime.Today.AddMonths(-6), BitisTarihi = DateTime.Today.AddMonths(6), Ucret = 24000m },
            new BelgeUyarisi { AracId = araclar[5].Id, BelgeTipi = BelgeTipi.TrafikSigortasi, BaslangicTarihi = DateTime.Today.AddMonths(-3), BitisTarihi = DateTime.Today.AddMonths(9), Ucret = 11200m },
            new BelgeUyarisi { AracId = araclar[8].Id, BelgeTipi = BelgeTipi.Kasko, BaslangicTarihi = DateTime.Today.AddMonths(-2), BitisTarihi = DateTime.Today.AddMonths(10), Ucret = 32000m }
        );

        // 9) AI Sorgu Geçmişi (3)
        context.AiSorgulari.AddRange(
            new AiSorgu
            {
                KullaniciId = admin.Id, Tarih = DateTime.Today.AddDays(-2), OzellikTipi = AiOzellikTipi.Oneri,
                Soru = "4 kişilik aile için geniş bagajlı, ekonomik ve otomatik vites bir araç önerir misin?",
                Yanit = "Önerilen araçlar: 34GHI303 (VW Tiguan, 615 lt bagaj) ve 34ABC101 (Toyota Corolla Hibrit, ekonomik yakıt tüketimi)."
            },
            new AiSorgu
            {
                KullaniciId = filoYoneticisi.Id, Tarih = DateTime.Today.AddDays(-1), OzellikTipi = AiOzellikTipi.FiloAnalizi,
                Soru = "Filo sağlık ve bakım analizi",
                Yanit = "1) 35PSF550 muayene süresi geçmiş, öncelikli yenileyin. 2) 06DEF202 ve 34ABC101 bakım eşiğine yakın. 3) Elektrikli araç doluluğu yüksek, kampanya önerilir."
            },
            new AiSorgu
            {
                KullaniciId = personel.Id, Tarih = DateTime.Today.AddHours(-6), OzellikTipi = AiOzellikTipi.Ozet,
                Soru = "Sağ ön tamponda hafif sürtme izi var, iç döşeme temiz, paspaslar eksiksiz, yakıt %80 dolu teslim alındı.",
                Yanit = "• Sağ ön tamponda hafif sürtme izi tespit edildi.\n• İç döşeme ve paspaslar eksiksiz.\n• Yakıt seviyesi %80 olarak teslim alındı."
            }
        );

        context.SaveChanges();
    }

    public static string HashPassword(string plainPassword) => PasswordHasher.Hash(plainPassword);
}
