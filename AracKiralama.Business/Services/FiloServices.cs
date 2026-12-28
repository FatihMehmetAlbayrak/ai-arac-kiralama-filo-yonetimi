using AracKiralama.AI.Models;
using AracKiralama.Business.Dtos;
using AracKiralama.DataAccess.Context;
using AracKiralama.DataAccess.Repositories;
using AracKiralama.DataAccess.Security;
using AracKiralama.Entities.Enums;
using AracKiralama.Entities.Exceptions;
using AracKiralama.Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace AracKiralama.Business.Services;

public interface IAuthService
{
    Kullanici? GirisYap(string kullaniciAdi, string sifre);
}

public class AuthService : IAuthService
{
    private readonly IRepository<Kullanici> _kullaniciRepo;

    public AuthService(AracKiralamaDbContext context, IRepository<Kullanici>? kullaniciRepo = null)
    {
        _kullaniciRepo = kullaniciRepo ?? new EfRepository<Kullanici>(context);
    }

    public Kullanici? GirisYap(string kullaniciAdi, string sifre)
    {
        if (string.IsNullOrWhiteSpace(kullaniciAdi) || string.IsNullOrWhiteSpace(sifre))
            return null;

        var kullanici = _kullaniciRepo
            .Find(k => k.KullaniciAdi == kullaniciAdi.Trim())
            .FirstOrDefault();

        if (kullanici is null)
            return null;

        return PasswordHasher.Verify(sifre, kullanici.SifreHash) ? kullanici : null;
    }
}

public interface IAracService
{
    List<Arac> TumunuGetir();
    List<AracListDto> ListeDtoGetir();
    List<Arac> MusaitAraclariGetir();
    List<Arac> BakimYaklasanlariGetir(int uyariEsigiKm = 1500);
    Arac? IdIleGetir(int id);
    void Ekle(Arac arac);
    void Guncelle(Arac arac);
    void Sil(int id);
}

public class AracService : IAracService
{
    private readonly AracKiralamaDbContext _context;
    private readonly IRepository<Arac> _aracRepo;

    public AracService(AracKiralamaDbContext context, IRepository<Arac>? aracRepo = null)
    {
        _context = context;
        _aracRepo = aracRepo ?? new EfRepository<Arac>(context);
    }

    public List<Arac> TumunuGetir() =>
        _context.Araclar.Include(a => a.Sube).AsNoTracking().OrderBy(a => a.Plaka).ToList();

    public List<AracListDto> ListeDtoGetir() =>
        TumunuGetir()
            .Select(a => new AracListDto
            {
                Id = a.Id,
                Plaka = a.Plaka,
                AracTipi = a.AracTipiAdi,
                MarkaModel = $"{a.Marka} {a.Model}",
                Yil = a.Yil,
                SubeAdi = a.Sube?.SubeAdi ?? "-",
                YakitTuru = a.YakitTuru.ToString(),
                VitesTuru = a.VitesTuru.ToString(),
                GunlukBazUcret = a.GunlukBazUcret,
                GuncelKm = a.GuncelKm,
                SonrakiBakimKm = a.SonrakiBakimKm,
                Durum = a.Durum.ToString(),
                BakimYaklasti = a.BakimGerekliMi()
            })
            .ToList();

    public List<Arac> MusaitAraclariGetir() =>
        _context.Araclar.Include(a => a.Sube)
            .AsNoTracking()
            .Where(a => a.Durum == AracDurumu.Musait)
            .OrderBy(a => a.GunlukBazUcret)
            .ToList();

    public List<Arac> BakimYaklasanlariGetir(int uyariEsigiKm = 1500) =>
        _context.Araclar.Include(a => a.Sube)
            .AsNoTracking()
            .ToList()
            .Where(a => a.BakimGerekliMi(uyariEsigiKm))
            .OrderBy(a => a.SonrakiBakimKm - a.GuncelKm)
            .ToList();

    public Arac? IdIleGetir(int id) =>
        _context.Araclar.Include(a => a.Sube).FirstOrDefault(a => a.Id == id);

    public void Ekle(Arac arac)
    {
        if (_aracRepo.Find(a => a.Plaka == arac.Plaka).Count > 0)
            throw new GecersizIslemException($"'{arac.Plaka}' plakalı araç zaten kayıtlı.");

        _aracRepo.Add(arac);
    }

    public void Guncelle(Arac arac) => _aracRepo.Update(arac);

    public void Sil(int id)
    {
        _ = _aracRepo.GetById(id)
            ?? throw new GecersizIslemException("Silinecek araç bulunamadı.");

        if (_context.Kiralamalar.Any(k => k.AracId == id && k.Durum == KiralamaDurumu.Aktif))
            throw new GecersizIslemException("Aktif kiralaması olan araç silinemez.");

        _aracRepo.Delete(id);
    }
}

public interface IMusteriService
{
    List<Musteri> TumunuGetir();
    void Ekle(Musteri musteri);
    void Guncelle(Musteri musteri);
    void Sil(int id);
}

public class MusteriService : IMusteriService
{
    private readonly AracKiralamaDbContext _context;
    private readonly IRepository<Musteri> _musteriRepo;

    public MusteriService(AracKiralamaDbContext context, IRepository<Musteri>? musteriRepo = null)
    {
        _context = context;
        _musteriRepo = musteriRepo ?? new EfRepository<Musteri>(context);
    }

    public List<Musteri> TumunuGetir() =>
        _musteriRepo.GetAll().OrderBy(m => m.AdSoyad).ToList();

    public void Ekle(Musteri musteri)
    {
        if (_musteriRepo.Find(m => m.TcKimlikNo == musteri.TcKimlikNo).Count > 0)
            throw new GecersizIslemException("Bu TC Kimlik Numarası ile kayıtlı müşteri zaten var.");

        _musteriRepo.Add(musteri);
    }

    public void Guncelle(Musteri musteri) => _musteriRepo.Update(musteri);

    public void Sil(int id)
    {
        _ = _musteriRepo.GetById(id)
            ?? throw new GecersizIslemException("Silinecek müşteri bulunamadı.");

        if (_context.Kiralamalar.Any(k => k.MusteriId == id && k.Durum == KiralamaDurumu.Aktif))
            throw new GecersizIslemException("Aktif kiralaması olan müşteri silinemez.");

        _musteriRepo.Delete(id);
    }
}

public interface IKiralamaService
{
    List<Kiralama> TumunuGetir();
    List<KiralamaListDto> ListeDtoGetir();
    Kiralama KiralamaOlustur(int aracId, int musteriId, int kullaniciId, DateTime baslangic, DateTime bitis, int gunlukKmLimiti = 300);
    Kiralama RezervasyonTeslimEt(int kiralamaId);
    Kiralama AracTeslimAl(int kiralamaId, int donusKm, string hasarNotu = "", DateTime? gercekTeslimTarihi = null, decimal hasarKesintisi = 0m, decimal kmAsimBirimUcreti = 4.50m);
    void IptalEt(int kiralamaId);
}

public class KiralamaService : IKiralamaService
{
    private readonly AracKiralamaDbContext _context;

    public KiralamaService(AracKiralamaDbContext context)
    {
        _context = context;
    }

    public List<Kiralama> TumunuGetir() =>
        _context.Kiralamalar
            .Include(k => k.Arac)
            .Include(k => k.Musteri)
            .Include(k => k.Kullanici)
            .AsNoTracking()
            .OrderByDescending(k => k.BaslangicTarihi)
            .ToList();

    public List<KiralamaListDto> ListeDtoGetir() =>
        TumunuGetir()
            .Select(k => new KiralamaListDto
            {
                Id = k.Id,
                Plaka = k.Arac?.Plaka ?? "-",
                AracBilgi = k.Arac is null ? "-" : $"{k.Arac.Marka} {k.Arac.Model}",
                MusteriAdSoyad = k.Musteri?.AdSoyad ?? "-",
                PersonelAdSoyad = k.Kullanici?.AdSoyad ?? "-",
                BaslangicTarihi = k.BaslangicTarihi,
                PlanlananBitisTarihi = k.PlanlananBitisTarihi,
                GercekTeslimTarihi = k.GercekTeslimTarihi,
                ToplamTutar = k.ToplamTutar,
                EkUcretler = k.GecikmeUcreti + k.KmAsimUcreti + k.HasarKesintisi,
                GenelToplam = k.GenelToplam,
                Depozito = k.Depozito,
                DepozitoIadeEdildi = k.DepozitoIadeEdildi,
                Durum = k.Durum.ToString()
            })
            .ToList();

    public Kiralama KiralamaOlustur(int aracId, int musteriId, int kullaniciId, DateTime baslangic, DateTime bitis, int gunlukKmLimiti = 300)
    {
        if (bitis.Date <= baslangic.Date)
            throw new GecersizIslemException("Bitiş tarihi başlangıç tarihinden sonra olmalıdır.");

        if (gunlukKmLimiti <= 0)
            throw new GecersizIslemException("Günlük kilometre limiti sıfırdan büyük olmalıdır.");

        var arac = _context.Araclar.Find(aracId)
            ?? throw new GecersizIslemException("Seçilen araç bulunamadı.");

        if (arac.Durum == AracDurumu.Bakimda || arac.Durum == AracDurumu.Pasif)
            throw new AracMusaitDegilException(arac.Plaka, arac.Durum.ToString());

        var cakismaVar = _context.Kiralamalar.Any(k =>
            k.AracId == aracId &&
            (k.Durum == KiralamaDurumu.Aktif || k.Durum == KiralamaDurumu.Rezerve) &&
            baslangic.Date < k.PlanlananBitisTarihi.Date &&
            bitis.Date > k.BaslangicTarihi.Date);

        if (cakismaVar)
            throw new TarihCakismaException(arac.Plaka, baslangic, bitis);

        var musteri = _context.Musteriler.Find(musteriId)
            ?? throw new GecersizIslemException("Seçilen müşteri bulunamadı.");

        if ((DateTime.Today - musteri.EhliyetTarihi.Date).TotalDays < 365)
            throw new GecersizIslemException("Müşterinin ehliyet süresi en az 1 yıl olmalıdır.");

        var gunSayisi = Math.Max(1, (bitis.Date - baslangic.Date).Days);

        // Çok biçimlilik (Polymorphism): alt sınıf kendi fiyat/depozito hesabını uygular.
        var toplamTutar = arac.KiraHesapla(gunSayisi);
        var depozito = arac.DepozitoHesapla();

        // İleri tarihli kiralamalar 'Rezerve' olarak açılır, araç henüz teslim edilmediği için 'Kirada' olmaz.
        var ileriTarihliMi = baslangic.Date > DateTime.Today;

        var kiralama = new Kiralama
        {
            AracId = arac.Id,
            MusteriId = musteri.Id,
            KullaniciId = kullaniciId,
            BaslangicTarihi = baslangic.Date,
            PlanlananBitisTarihi = bitis.Date,
            CikisKm = arac.GuncelKm,
            GunlukKmLimiti = gunlukKmLimiti,
            ToplamTutar = toplamTutar,
            Depozito = depozito,
            Durum = ileriTarihliMi ? KiralamaDurumu.Rezerve : KiralamaDurumu.Aktif
        };

        if (!ileriTarihliMi)
            arac.Durum = AracDurumu.Kirada;

        _context.Kiralamalar.Add(kiralama);
        _context.SaveChanges();

        return kiralama;
    }

    public Kiralama RezervasyonTeslimEt(int kiralamaId)
    {
        var kiralama = _context.Kiralamalar
            .Include(k => k.Arac)
            .FirstOrDefault(k => k.Id == kiralamaId)
            ?? throw new GecersizIslemException("Rezervasyon kaydı bulunamadı.");

        if (kiralama.Durum != KiralamaDurumu.Rezerve)
            throw new GecersizIslemException("Sadece 'Rezerve' durumundaki kayıtlar müşteriye teslim edilebilir.");

        if (kiralama.Arac is not null)
        {
            if (kiralama.Arac.Durum != AracDurumu.Musait)
                throw new AracMusaitDegilException(kiralama.Arac.Plaka, kiralama.Arac.Durum.ToString());

            kiralama.CikisKm = kiralama.Arac.GuncelKm;
            kiralama.Arac.Durum = AracDurumu.Kirada;
        }

        kiralama.Durum = KiralamaDurumu.Aktif;
        _context.SaveChanges();
        return kiralama;
    }

    public Kiralama AracTeslimAl(
        int kiralamaId,
        int donusKm,
        string hasarNotu = "",
        DateTime? gercekTeslimTarihi = null,
        decimal hasarKesintisi = 0m,
        decimal kmAsimBirimUcreti = 4.50m)
    {
        var kiralama = _context.Kiralamalar
            .Include(k => k.Arac)
            .FirstOrDefault(k => k.Id == kiralamaId)
            ?? throw new GecersizIslemException("Kiralama kaydı bulunamadı.");

        if (kiralama.Durum != KiralamaDurumu.Aktif)
            throw new GecersizIslemException("Sadece aktif kiralamalar teslim alınabilir.");

        if (donusKm < kiralama.CikisKm)
            throw new GecersizIslemException($"Dönüş kilometresi çıkış kilometresinden ({kiralama.CikisKm}) küçük olamaz.");

        if (hasarKesintisi < 0)
            throw new GecersizIslemException("Hasar kesintisi negatif olamaz.");

        var teslimZamani = gercekTeslimTarihi ?? DateTime.Now;
        var planlananGun = Math.Max(1, (kiralama.PlanlananBitisTarihi.Date - kiralama.BaslangicTarihi.Date).Days);

        // Gecikme cezası: planlanan bitiş tarihini aşan her gün için günlük baz ücretin %125'i
        decimal gecikmeUcreti = 0m;
        var gecikmeGun = (teslimZamani.Date - kiralama.PlanlananBitisTarihi.Date).Days;
        if (gecikmeGun > 0 && kiralama.Arac is not null)
        {
            gecikmeUcreti = Math.Round(gecikmeGun * kiralama.Arac.GunlukBazUcret * 1.25m, 2);
        }

        // KM aşım ücreti: (planlanan gün + gecikme günü) * günlük km limiti üzerindeki her km için birim ücret
        decimal kmAsimUcreti = 0m;
        var toplamKullanilanGun = planlananGun + Math.Max(0, gecikmeGun);
        var izinVerilenKm = toplamKullanilanGun * kiralama.GunlukKmLimiti;
        var yapilanKm = donusKm - kiralama.CikisKm;
        if (yapilanKm > izinVerilenKm)
        {
            var asilanKm = yapilanKm - izinVerilenKm;
            kmAsimUcreti = Math.Round(asilanKm * kmAsimBirimUcreti, 2);
        }

        kiralama.GercekTeslimTarihi = teslimZamani;
        kiralama.DonusKm = donusKm;
        kiralama.GecikmeUcreti = gecikmeUcreti;
        kiralama.KmAsimUcreti = kmAsimUcreti;
        kiralama.HasarKesintisi = hasarKesintisi;
        kiralama.HasarNotu = hasarNotu?.Trim() ?? string.Empty;
        kiralama.Durum = KiralamaDurumu.Tamamlandi;

        if (kiralama.Arac is not null)
        {
            kiralama.Arac.GuncelKm = donusKm;
            kiralama.Arac.Durum = kiralama.Arac.BakimGerekliMi() ? AracDurumu.Bakimda : AracDurumu.Musait;
        }

        _context.SaveChanges();
        return kiralama;
    }

    public void IptalEt(int kiralamaId)
    {
        var kiralama = _context.Kiralamalar
            .Include(k => k.Arac)
            .FirstOrDefault(k => k.Id == kiralamaId)
            ?? throw new GecersizIslemException("Kiralama kaydı bulunamadı.");

        if (kiralama.Durum != KiralamaDurumu.Aktif && kiralama.Durum != KiralamaDurumu.Rezerve)
            throw new GecersizIslemException("Sadece aktif veya rezerve kiralamalar iptal edilebilir.");

        var durumEski = kiralama.Durum;
        kiralama.Durum = KiralamaDurumu.Iptal;
        if (durumEski == KiralamaDurumu.Aktif && kiralama.Arac is not null)
            kiralama.Arac.Durum = AracDurumu.Musait;

        _context.SaveChanges();
    }
}

public class FiloDashboardService
{
    private readonly AracKiralamaDbContext _context;

    public FiloDashboardService(AracKiralamaDbContext context)
    {
        _context = context;
    }

    public FiloOzetDto OzetGetir(int belgeUyariGun = 30, int bakimUyariKm = 1500)
    {
        var araclar = _context.Araclar.AsNoTracking().ToList();
        var durumDagilimi = Enum.GetValues<AracDurumu>()
            .ToDictionary(d => d, d => araclar.Count(a => a.Durum == d));

        var bakimYaklasan = araclar
            .Where(a => a.BakimGerekliMi(bakimUyariKm))
            .Select(a => $"{a.Plaka} (Kalan: {a.SonrakiBakimKm - a.GuncelKm} km)")
            .ToList();

        var belgeler = _context.BelgeUyarilari
            .Include(b => b.Arac)
            .AsNoTracking()
            .ToList()
            .Where(b => b.KalanGun <= belgeUyariGun)
            .OrderBy(b => b.KalanGun)
            .Select(b => $"{b.Arac?.Plaka} - {b.BelgeTipi} ({b.KalanGun} gün kaldı)")
            .ToList();

        var toplamGelir = _context.Kiralamalar
            .Where(k => k.Durum != KiralamaDurumu.Iptal)
            .AsEnumerable()
            .Sum(k => k.GenelToplam);

        var toplamBakim = _context.BakimKayitlari
            .AsEnumerable()
            .Sum(b => b.Maliyet);

        return new FiloOzetDto
        {
            ToplamArac = araclar.Count,
            DurumDagilimi = durumDagilimi,
            BakimYaklasanPlakalar = bakimYaklasan,
            BelgesiYaklasanUyarilar = belgeler,
            ToplamKiraGeliri = toplamGelir,
            ToplamBakimMaliyeti = toplamBakim
        };
    }

    public Dictionary<string, decimal> AylikGelirDagilimi()
    {
        return _context.Kiralamalar
            .Where(k => k.Durum != KiralamaDurumu.Iptal)
            .AsEnumerable()
            .GroupBy(k => k.BaslangicTarihi.ToString("yyyy-MM"))
            .OrderBy(g => g.Key)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.GenelToplam));
    }
}
