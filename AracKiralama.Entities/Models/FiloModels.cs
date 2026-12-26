using AracKiralama.Entities.Enums;

namespace AracKiralama.Entities.Models;

public class Musteri
{
    public int Id { get; set; }

    private string _adSoyad = string.Empty;
    public string AdSoyad
    {
        get => _adSoyad;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Müşteri adı soyadı boş olamaz.");
            _adSoyad = value.Trim();
        }
    }

    private string _tcKimlikNo = string.Empty;
    public string TcKimlikNo
    {
        get => _tcKimlikNo;
        set
        {
            var cleaned = value?.Trim() ?? string.Empty;
            if (cleaned.Length != 11 || !cleaned.All(char.IsDigit))
                throw new ArgumentException("TC Kimlik No 11 haneli rakam olmalıdır.");
            _tcKimlikNo = cleaned;
        }
    }

    public string Telefon { get; set; } = string.Empty;

    private string _email = string.Empty;
    public string Email
    {
        get => _email;
        set
        {
            if (!string.IsNullOrWhiteSpace(value) && !value.Contains('@'))
                throw new ArgumentException("Geçerli bir e-posta adresi giriniz.");
            _email = value.Trim();
        }
    }

    public string EhliyetSinifi { get; set; } = "B";
    public DateTime EhliyetTarihi { get; set; }
    public MusteriSegmenti MusteriSegmenti { get; set; } = MusteriSegmenti.Bireysel;

    public ICollection<Kiralama> Kiralamalar { get; set; } = new List<Kiralama>();

    public override string ToString() => $"{AdSoyad} ({TcKimlikNo})";
}

public class Kullanici
{
    public int Id { get; set; }
    public string KullaniciAdi { get; set; } = string.Empty;
    public string SifreHash { get; set; } = string.Empty;
    public string AdSoyad { get; set; } = string.Empty;
    public KullaniciRolu Rol { get; set; } = KullaniciRolu.Personel;

    public ICollection<Kiralama> OlusturulanKiralamalar { get; set; } = new List<Kiralama>();
    public ICollection<AiSorgu> AiSorgulari { get; set; } = new List<AiSorgu>();
}

public class Kiralama
{
    public int Id { get; set; }
    public int AracId { get; set; }
    public Arac? Arac { get; set; }
    public int MusteriId { get; set; }
    public Musteri? Musteri { get; set; }
    public int KullaniciId { get; set; }
    public Kullanici? Kullanici { get; set; }

    public DateTime BaslangicTarihi { get; set; }
    public DateTime PlanlananBitisTarihi { get; set; }
    public DateTime? GercekTeslimTarihi { get; set; }

    public int CikisKm { get; set; }
    public int? DonusKm { get; set; }
    public int GunlukKmLimiti { get; set; } = 300;

    public decimal ToplamTutar { get; set; }
    public decimal Depozito { get; set; }
    public decimal GecikmeUcreti { get; set; }
    public decimal KmAsimUcreti { get; set; }
    public decimal HasarKesintisi { get; set; }
    public bool DepozitoIadeEdildi { get; set; }
    public decimal GenelToplam => ToplamTutar + GecikmeUcreti + KmAsimUcreti + HasarKesintisi;

    public KiralamaDurumu Durum { get; set; } = KiralamaDurumu.Aktif;
    public string HasarNotu { get; set; } = string.Empty;

    public ICollection<Odeme> Odemeler { get; set; } = new List<Odeme>();
}

public class Odeme
{
    public int Id { get; set; }
    public int KiralamaId { get; set; }
    public Kiralama? Kiralama { get; set; }

    private decimal _tutar;
    public decimal Tutar
    {
        get => _tutar;
        set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(Tutar), "Ödeme tutarı sıfırdan büyük olmalıdır.");
            _tutar = value;
        }
    }

    public DateTime OdemeTarihi { get; set; } = DateTime.Now;
    public OdemeYontemi OdemeYontemi { get; set; } = OdemeYontemi.KrediKarti;
    public OdemeTipi OdemeTipi { get; set; } = OdemeTipi.KiraOdemesi;
    public string Aciklama { get; set; } = string.Empty;
}

public class BakimKaydi
{
    public int Id { get; set; }
    public int AracId { get; set; }
    public Arac? Arac { get; set; }

    public DateTime BakimTarihi { get; set; } = DateTime.Now;
    public BakimIslemTuru IslemTuru { get; set; } = BakimIslemTuru.Periyodik;
    public int YapilanKm { get; set; }

    private decimal _maliyet;
    public decimal Maliyet
    {
        get => _maliyet;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(Maliyet), "Bakım maliyeti negatif olamaz.");
            _maliyet = value;
        }
    }

    public string ServisAdi { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;
    public bool TamamlandiMi { get; set; } = true;
    public DateTime? TamamlanmaTarihi { get; set; }
}

public class BelgeUyarisi
{
    public int Id { get; set; }
    public int AracId { get; set; }
    public Arac? Arac { get; set; }

    public BelgeTipi BelgeTipi { get; set; }
    public DateTime BaslangicTarihi { get; set; }
    public DateTime BitisTarihi { get; set; }
    public decimal Ucret { get; set; }

    public int KalanGun => (BitisTarihi.Date - DateTime.Today).Days;
}

public class AiSorgu
{
    public int Id { get; set; }
    public int KullaniciId { get; set; }
    public Kullanici? Kullanici { get; set; }

    public DateTime Tarih { get; set; } = DateTime.Now;
    public string Soru { get; set; } = string.Empty;
    public string Yanit { get; set; } = string.Empty;
    public AiOzellikTipi OzellikTipi { get; set; } = AiOzellikTipi.Oneri;
}
