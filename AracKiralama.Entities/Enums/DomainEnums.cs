namespace AracKiralama.Entities.Enums;

public enum AracDurumu
{
    Musait = 1,
    Kirada = 2,
    Bakimda = 3,
    Pasif = 4
}

public enum YakitTuru
{
    Benzin = 1,
    Dizel = 2,
    Hibrit = 3,
    Elektrik = 4,
    LPG = 5
}

public enum VitesTuru
{
    Manuel = 1,
    Otomatik = 2
}

public enum MusteriSegmenti
{
    Bireysel = 1,
    Kurumsal = 2
}

public enum KiralamaDurumu
{
    Aktif = 1,
    Tamamlandi = 2,
    Iptal = 3,
    Rezerve = 4
}

public enum OdemeYontemi
{
    Nakit = 1,
    KrediKarti = 2,
    Havale = 3
}

public enum OdemeTipi
{
    KiraOdemesi = 1,
    DepozitoAlimi = 2,
    DepozitoIadesi = 3,
    GecikmeCezasi = 4,
    KmAsimUcreti = 5,
    HasarKesintisi = 6
}

public enum BakimIslemTuru
{
    Periyodik = 1,
    Ariza = 2,
    Lastik = 3,
    Hasar = 4
}

public enum BelgeTipi
{
    TrafikSigortasi = 1,
    Kasko = 2,
    Muayene = 3
}

public enum KullaniciRolu
{
    Admin = 1,
    Personel = 2
}

public enum AiOzellikTipi
{
    Oneri = 1,
    FiloAnalizi = 2,
    Ozet = 3
}
