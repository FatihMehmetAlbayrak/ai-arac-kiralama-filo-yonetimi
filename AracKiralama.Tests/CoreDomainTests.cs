using AracKiralama.Business.Services;
using AracKiralama.DataAccess.Context;
using AracKiralama.DataAccess.Security;
using AracKiralama.DataAccess.Seed;
using AracKiralama.Entities.Enums;
using AracKiralama.Entities.Exceptions;
using AracKiralama.Entities.Models;

namespace AracKiralama.Tests;

public class CoreDomainTests
{
    [Fact]
    public void Polymorphic_KiraHesapla_Applies_Type_Specific_Rules()
    {
        Arac binek = new BinekArac { GunlukBazUcret = 1000m };
        Arac suv4x4 = new SUV { GunlukBazUcret = 1000m, DortCekerMi = true };
        Arac ticari = new TicariArac { GunlukBazUcret = 1000m, TasimaKapasitesiTon = 1.8 };
        Arac elektrikli = new ElektrikliArac { GunlukBazUcret = 1000m };

        Assert.Equal(5000m, binek.KiraHesapla(5));
        Assert.Equal(5500m, suv4x4.KiraHesapla(5));
        Assert.Equal(5750m, ticari.KiraHesapla(5));
        Assert.Equal(4750m, elektrikli.KiraHesapla(5));

        // 7+ gün %10 uzun dönem indirimi
        Assert.Equal(6300m, binek.KiraHesapla(7));
    }

    [Fact]
    public void Encapsulation_Rejects_Invalid_Tc_And_Negative_Km()
    {
        var musteri = new Musteri();
        Assert.Throws<ArgumentException>(() => musteri.TcKimlikNo = "123");
        Assert.Throws<ArgumentException>(() => musteri.Email = "gecersiz-eposta");

        var arac = new BinekArac();
        Assert.Throws<ArgumentOutOfRangeException>(() => arac.GuncelKm = -10);
        Assert.Throws<ArgumentOutOfRangeException>(() => arac.GunlukBazUcret = -500m);
    }

    [Fact]
    public void PasswordHasher_Pbkdf2_Verifies_Correct_And_Rejects_Wrong_Password()
    {
        var hash1 = PasswordHasher.Hash("GizliParola123");
        var hash2 = PasswordHasher.Hash("GizliParola123");

        Assert.NotEqual(hash1, hash2); // rastgele salt
        Assert.True(PasswordHasher.Verify("GizliParola123", hash1));
        Assert.False(PasswordHasher.Verify("YanlisParola", hash1));
    }

    [Fact]
    public void Kiralama_Reservation_Conflict_Late_Fee_And_Full_Deposit_Deduction()
    {
        var dbPath = Path.Combine(Path.GetTempPath(), $"arackiralama_test_{Guid.NewGuid():N}.db");
        try
        {
            using var context = new AracKiralamaDbContext(dbPath);
            DbInitializer.Initialize(context);

            var aracService = new AracService(context);
            var musteriService = new MusteriService(context);
            var authService = new AuthService(context);
            var kiralamaService = new KiralamaService(context);
            var odemeService = new OdemeService(context);

            var admin = authService.GirisYap("admin", "admin123")!;
            var arac = aracService.MusaitAraclariGetir().First();
            var musteri = musteriService.TumunuGetir().First();

            // İleri tarihli rezervasyon aracı hemen 'Kirada' yapmamalı
            var rezerve = kiralamaService.KiralamaOlustur(
                arac.Id, musteri.Id, admin.Id,
                DateTime.Today.AddDays(3), DateTime.Today.AddDays(6), gunlukKmLimiti: 200);

            Assert.Equal(KiralamaDurumu.Rezerve, rezerve.Durum);
            Assert.Equal(AracDurumu.Musait, aracService.IdIleGetir(arac.Id)!.Durum);

            // Çakışan tarih engellenmeli
            Assert.Throws<TarihCakismaException>(() =>
                kiralamaService.KiralamaOlustur(
                    arac.Id, musteri.Id, admin.Id,
                    DateTime.Today.AddDays(4), DateTime.Today.AddDays(7)));

            // Teslim et -> 1 gün gecikme + km aşımı ile teslim al
            var aktif = kiralamaService.RezervasyonTeslimEt(rezerve.Id);
            Assert.Equal(KiralamaDurumu.Aktif, aktif.Durum);

            var teslim = kiralamaService.AracTeslimAl(
                aktif.Id,
                aktif.CikisKm + 1000,
                "Hasar testi",
                gercekTeslimTarihi: aktif.PlanlananBitisTarihi.AddDays(1));

            Assert.True(teslim.GecikmeUcreti > 0);
            Assert.True(teslim.KmAsimUcreti > 0);

            // Depozitonun tamamı hasar kesintisi olursa null dönmeli (sahte 0.01m üretmemeli)
            var iade = odemeService.DepozitoIadeEt(teslim.Id, OdemeYontemi.Havale, hasarKesintisi: teslim.Depozito);
            Assert.Null(iade);
            Assert.True(odemeService.KiralamaBakiyesiGetir(teslim.Id).DepozitoIadeEdildi);
        }
        finally
        {
            if (File.Exists(dbPath))
            {
                try { File.Delete(dbPath); } catch { /* ignore sqlite lock cleanup */ }
            }
        }
    }
}
