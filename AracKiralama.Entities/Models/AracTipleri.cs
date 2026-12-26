namespace AracKiralama.Entities.Models;

public class BinekArac : Arac
{
    public int KapiSayisi { get; set; } = 4;

    public override string AracTipiAdi => "Binek";

    public override decimal KiraHesapla(int gunSayisi)
    {
        if (gunSayisi <= 0)
            throw new ArgumentOutOfRangeException(nameof(gunSayisi), "Gün sayısı en az 1 olmalıdır.");

        return Math.Round(GunlukBazUcret * gunSayisi * UzunDonemIndirimKatsayisi(gunSayisi), 2);
    }

    public override decimal DepozitoHesapla() => Math.Round(GunlukBazUcret * 2m, 2);
}

public class SUV : Arac
{
    public bool DortCekerMi { get; set; }

    public override string AracTipiAdi => "SUV";

    public override decimal KiraHesapla(int gunSayisi)
    {
        if (gunSayisi <= 0)
            throw new ArgumentOutOfRangeException(nameof(gunSayisi), "Gün sayısı en az 1 olmalıdır.");

        // 4x4 SUV araçlarda %10 arazi/sigorta farkı uygulanır.
        var katsayi = DortCekerMi ? 1.10m : 1.00m;
        return Math.Round(GunlukBazUcret * katsayi * gunSayisi * UzunDonemIndirimKatsayisi(gunSayisi), 2);
    }

    public override decimal DepozitoHesapla() => Math.Round(GunlukBazUcret * 3m, 2);
}

public class TicariArac : Arac
{
    public double TasimaKapasitesiTon { get; set; } = 1.0;

    public override string AracTipiAdi => "Ticari";

    public override decimal KiraHesapla(int gunSayisi)
    {
        if (gunSayisi <= 0)
            throw new ArgumentOutOfRangeException(nameof(gunSayisi), "Gün sayısı en az 1 olmalıdır.");

        // Ticari araçlarda kapasite bazlı ek ücret.
        var kapasiteFarki = TasimaKapasitesiTon > 1.5 ? 1.15m : 1.05m;
        return Math.Round(GunlukBazUcret * kapasiteFarki * gunSayisi * UzunDonemIndirimKatsayisi(gunSayisi), 2);
    }

    public override decimal DepozitoHesapla() => Math.Round(GunlukBazUcret * 3.5m, 2);
}

public class ElektrikliArac : Arac
{
    public int MenzilKm { get; set; } = 400;
    public decimal BataryaKapasitesiKwh { get; set; } = 60m;

    public override string AracTipiAdi => "Elektrikli";

    public override decimal KiraHesapla(int gunSayisi)
    {
        if (gunSayisi <= 0)
            throw new ArgumentOutOfRangeException(nameof(gunSayisi), "Gün sayısı en az 1 olmalıdır.");

        // Çevreci teşvik indirimi (%5).
        return Math.Round(GunlukBazUcret * 0.95m * gunSayisi * UzunDonemIndirimKatsayisi(gunSayisi), 2);
    }

    public override decimal DepozitoHesapla() => Math.Round(GunlukBazUcret * 2.5m, 2);
}
