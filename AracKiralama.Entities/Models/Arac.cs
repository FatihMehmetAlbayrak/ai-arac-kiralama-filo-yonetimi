using AracKiralama.Entities.Enums;

namespace AracKiralama.Entities.Models;

/// <summary>
/// Tüm araç tipleri için soyut taban sınıf (Abstraction & Encapsulation).
/// EF Core TPH (Table Per Hierarchy) ile tek tabloda saklanır.
/// </summary>
public abstract class Arac
{
    public int Id { get; set; }
    public int SubeId { get; set; }
    public Sube? Sube { get; set; }

    private string _plaka = string.Empty;
    public string Plaka
    {
        get => _plaka;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Plaka boş olamaz.");
            _plaka = value.Trim().ToUpperInvariant();
        }
    }

    public string Marka { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;

    private int _yil = DateTime.Now.Year;
    public int Yil
    {
        get => _yil;
        set
        {
            if (value < 1990 || value > DateTime.Now.Year + 1)
                throw new ArgumentOutOfRangeException(nameof(Yil), "Geçersiz model yılı.");
            _yil = value;
        }
    }

    public YakitTuru YakitTuru { get; set; }
    public VitesTuru VitesTuru { get; set; }

    private decimal _gunlukBazUcret;
    public decimal GunlukBazUcret
    {
        get => _gunlukBazUcret;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(GunlukBazUcret), "Günlük ücret negatif olamaz.");
            _gunlukBazUcret = value;
        }
    }

    private int _guncelKm;
    public int GuncelKm
    {
        get => _guncelKm;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(GuncelKm), "Kilometre negatif olamaz.");
            _guncelKm = value;
        }
    }

    public int SonrakiBakimKm { get; set; }
    public int KoltukSayisi { get; set; } = 5;
    public int BagajHacmiLt { get; set; } = 400;
    public AracDurumu Durum { get; set; } = AracDurumu.Musait;

    public ICollection<Kiralama> Kiralamalar { get; set; } = new List<Kiralama>();
    public ICollection<BakimKaydi> BakimKayitlari { get; set; } = new List<BakimKaydi>();
    public ICollection<BelgeUyarisi> BelgeUyarilari { get; set; } = new List<BelgeUyarisi>();

    /// <summary>
    /// Araç tipini UI/rapor katmanında göstermek için soyut özellik.
    /// </summary>
    public abstract string AracTipiAdi { get; }

    /// <summary>
    /// Çok biçimli günlük kiralama toplam tutarı hesabı.
    /// </summary>
    public abstract decimal KiraHesapla(int gunSayisi);

    /// <summary>
    /// Çok biçimli depozito hesabı.
    /// </summary>
    public abstract decimal DepozitoHesapla();

    /// <summary>
    /// Bakım eşiği yaklaşmış veya aşılmış mı?
    /// </summary>
    public virtual bool BakimGerekliMi(int uyariEsigiKm = 1000) =>
        SonrakiBakimKm > 0 && (SonrakiBakimKm - GuncelKm) <= uyariEsigiKm;

    protected decimal UzunDonemIndirimKatsayisi(int gunSayisi)
    {
        if (gunSayisi >= 14) return 0.85m;
        if (gunSayisi >= 7) return 0.90m;
        return 1.00m;
    }

    public override string ToString() => $"{Plaka} - {Marka} {Model} ({Yil}) [{AracTipiAdi}]";
}
