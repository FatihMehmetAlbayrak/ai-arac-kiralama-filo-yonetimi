using AracKiralama.Business.Dtos;
using AracKiralama.DataAccess.Context;
using AracKiralama.DataAccess.Repositories;
using AracKiralama.Entities.Enums;
using AracKiralama.Entities.Exceptions;
using AracKiralama.Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace AracKiralama.Business.Services;

public class KiralamaBakiyeDto
{
    public int KiralamaId { get; set; }
    public decimal KiraTutari { get; set; }
    public decimal EkUcretler { get; set; }
    public decimal GenelToplam { get; set; }
    public decimal OdenenTutar { get; set; }
    public decimal KalanBorc => Math.Max(0m, GenelToplam - OdenenTutar);
    public decimal Depozito { get; set; }
    public bool DepozitoIadeEdildi { get; set; }
}

public interface IBakimService
{
    List<BakimKaydi> TumunuGetir();
    List<BakimListDto> ListeDtoGetir();
    List<BakimKaydi> AracaGoreGetir(int aracId);
    BakimKaydi BakimBaslat(int aracId, BakimIslemTuru islemTuru, string servisAdi, string aciklama, decimal tahminiMaliyet = 0m);
    BakimKaydi BakimTamamla(int bakimKaydiId, decimal gercekMaliyet, int yeniSonrakiBakimKmAraligi = 15000, string? aciklama = null);
    void Sil(int bakimKaydiId);
}

public class BakimService : IBakimService
{
    private readonly AracKiralamaDbContext _context;
    private readonly IRepository<BakimKaydi> _bakimRepo;

    public BakimService(AracKiralamaDbContext context, IRepository<BakimKaydi>? bakimRepo = null)
    {
        _context = context;
        _bakimRepo = bakimRepo ?? new EfRepository<BakimKaydi>(context);
    }

    public List<BakimKaydi> TumunuGetir() =>
        _context.BakimKayitlari
            .Include(b => b.Arac)
            .AsNoTracking()
            .OrderByDescending(b => b.BakimTarihi)
            .ToList();

    public List<BakimListDto> ListeDtoGetir() =>
        TumunuGetir()
            .Select(b => new BakimListDto
            {
                Id = b.Id,
                Plaka = b.Arac?.Plaka ?? "-",
                AracBilgi = b.Arac is null ? "-" : $"{b.Arac.Marka} {b.Arac.Model}",
                BakimTarihi = b.BakimTarihi,
                IslemTuru = b.IslemTuru.ToString(),
                YapilanKm = b.YapilanKm,
                Maliyet = b.Maliyet,
                ServisAdi = b.ServisAdi,
                TamamlandiMi = b.TamamlandiMi,
                TamamlanmaTarihi = b.TamamlanmaTarihi
            })
            .ToList();

    public List<BakimKaydi> AracaGoreGetir(int aracId) =>
        _context.BakimKayitlari
            .AsNoTracking()
            .Where(b => b.AracId == aracId)
            .OrderByDescending(b => b.BakimTarihi)
            .ToList();

    public BakimKaydi BakimBaslat(int aracId, BakimIslemTuru islemTuru, string servisAdi, string aciklama, decimal tahminiMaliyet = 0m)
    {
        var arac = _context.Araclar.Find(aracId)
            ?? throw new GecersizIslemException("Bakıma alınacak araç bulunamadı.");

        if (arac.Durum == AracDurumu.Kirada)
            throw new AracMusaitDegilException(arac.Plaka, "Kirada olan araç doğrudan bakıma alınamaz.");

        var kayit = new BakimKaydi
        {
            AracId = arac.Id,
            BakimTarihi = DateTime.Now,
            IslemTuru = islemTuru,
            YapilanKm = arac.GuncelKm,
            Maliyet = tahminiMaliyet,
            ServisAdi = servisAdi?.Trim() ?? string.Empty,
            Aciklama = aciklama?.Trim() ?? string.Empty,
            TamamlandiMi = false
        };

        arac.Durum = AracDurumu.Bakimda;
        _context.BakimKayitlari.Add(kayit);
        _context.SaveChanges();
        return kayit;
    }

    public BakimKaydi BakimTamamla(int bakimKaydiId, decimal gercekMaliyet, int yeniSonrakiBakimKmAraligi = 15000, string? aciklama = null)
    {
        var kayit = _context.BakimKayitlari
            .Include(b => b.Arac)
            .FirstOrDefault(b => b.Id == bakimKaydiId)
            ?? throw new GecersizIslemException("Bakım kaydı bulunamadı.");

        if (kayit.TamamlandiMi)
            throw new GecersizIslemException("Bu bakım kaydı zaten tamamlanmış.");

        kayit.Maliyet = gercekMaliyet;
        kayit.TamamlandiMi = true;
        kayit.TamamlanmaTarihi = DateTime.Now;
        if (!string.IsNullOrWhiteSpace(aciklama))
            kayit.Aciklama = string.IsNullOrWhiteSpace(kayit.Aciklama)
                ? aciklama.Trim()
                : $"{kayit.Aciklama} | {aciklama.Trim()}";

        if (kayit.Arac is not null)
        {
            if (kayit.IslemTuru == BakimIslemTuru.Periyodik && yeniSonrakiBakimKmAraligi > 0)
            {
                kayit.Arac.SonrakiBakimKm = kayit.Arac.GuncelKm + yeniSonrakiBakimKmAraligi;
            }
            kayit.Arac.Durum = AracDurumu.Musait;
        }

        _context.SaveChanges();
        return kayit;
    }

    public void Sil(int bakimKaydiId)
    {
        _ = _bakimRepo.GetById(bakimKaydiId)
            ?? throw new GecersizIslemException("Silinecek bakım kaydı bulunamadı.");

        _bakimRepo.Delete(bakimKaydiId);
    }
}

public interface IOdemeService
{
    List<Odeme> TumunuGetir();
    List<OdemeListDto> ListeDtoGetir();
    List<Odeme> KiralamaOdemeleriniGetir(int kiralamaId);
    Odeme OdemeAl(int kiralamaId, decimal tutar, OdemeYontemi yontem, OdemeTipi tip = OdemeTipi.KiraOdemesi, string aciklama = "");
    Odeme? DepozitoIadeEt(int kiralamaId, OdemeYontemi yontem, decimal hasarKesintisi = 0m, string aciklama = "");
    KiralamaBakiyeDto KiralamaBakiyesiGetir(int kiralamaId);
}

public class OdemeService : IOdemeService
{
    private readonly AracKiralamaDbContext _context;
    private readonly IRepository<Odeme> _odemeRepo;

    public OdemeService(AracKiralamaDbContext context, IRepository<Odeme>? odemeRepo = null)
    {
        _context = context;
        _odemeRepo = odemeRepo ?? new EfRepository<Odeme>(context);
    }

    public List<Odeme> TumunuGetir() =>
        _context.Odemeler
            .Include(o => o.Kiralama)
            .AsNoTracking()
            .OrderByDescending(o => o.OdemeTarihi)
            .ToList();

    public List<OdemeListDto> ListeDtoGetir() =>
        _odemeRepo.GetAll()
            .OrderByDescending(o => o.OdemeTarihi)
            .Select(o => new OdemeListDto
            {
                Id = o.Id,
                KiralamaId = o.KiralamaId,
                OdemeTarihi = o.OdemeTarihi,
                OdemeTipi = o.OdemeTipi.ToString(),
                OdemeYontemi = o.OdemeYontemi.ToString(),
                Tutar = o.Tutar,
                Aciklama = o.Aciklama
            })
            .ToList();

    public List<Odeme> KiralamaOdemeleriniGetir(int kiralamaId) =>
        _context.Odemeler
            .AsNoTracking()
            .Where(o => o.KiralamaId == kiralamaId)
            .OrderBy(o => o.OdemeTarihi)
            .ToList();

    public Odeme OdemeAl(int kiralamaId, decimal tutar, OdemeYontemi yontem, OdemeTipi tip = OdemeTipi.KiraOdemesi, string aciklama = "")
    {
        var kiralama = _context.Kiralamalar.Find(kiralamaId)
            ?? throw new GecersizIslemException("Ödeme yapılacak kiralama kaydı bulunamadı.");

        if (kiralama.Durum == KiralamaDurumu.Iptal)
            throw new GecersizIslemException("İptal edilmiş kiralamaya ödeme alınamaz.");

        var odeme = new Odeme
        {
            KiralamaId = kiralamaId,
            Tutar = tutar,
            OdemeTarihi = DateTime.Now,
            OdemeYontemi = yontem,
            OdemeTipi = tip,
            Aciklama = aciklama?.Trim() ?? string.Empty
        };

        _context.Odemeler.Add(odeme);
        _context.SaveChanges();
        return odeme;
    }

    public Odeme? DepozitoIadeEt(int kiralamaId, OdemeYontemi yontem, decimal hasarKesintisi = 0m, string aciklama = "")
    {
        var kiralama = _context.Kiralamalar.Find(kiralamaId)
            ?? throw new GecersizIslemException("Kiralama kaydı bulunamadı.");

        if (kiralama.Durum != KiralamaDurumu.Tamamlandi)
            throw new GecersizIslemException("Depozito iadesi sadece tamamlanmış kiralamalarda yapılabilir.");

        if (kiralama.DepozitoIadeEdildi)
            throw new GecersizIslemException("Bu kiralamanın depozitosu zaten iade edilmiş.");

        if (hasarKesintisi < 0 || hasarKesintisi > kiralama.Depozito)
            throw new GecersizIslemException($"Hasar kesintisi 0 ile depozito tutarı ({kiralama.Depozito:N2} ₺) arasında olmalıdır.");

        var iadeTutari = kiralama.Depozito - hasarKesintisi;
        kiralama.HasarKesintisi += hasarKesintisi;
        kiralama.DepozitoIadeEdildi = true;

        if (hasarKesintisi > 0)
        {
            _context.Odemeler.Add(new Odeme
            {
                KiralamaId = kiralamaId,
                Tutar = hasarKesintisi,
                OdemeTarihi = DateTime.Now,
                OdemeYontemi = yontem,
                OdemeTipi = OdemeTipi.HasarKesintisi,
                Aciklama = string.IsNullOrWhiteSpace(aciklama) ? "Depozitodan hasar kesintisi" : aciklama.Trim()
            });
        }

        Odeme? iadeKaydi = null;
        if (iadeTutari > 0)
        {
            iadeKaydi = new Odeme
            {
                KiralamaId = kiralamaId,
                Tutar = iadeTutari,
                OdemeTarihi = DateTime.Now,
                OdemeYontemi = yontem,
                OdemeTipi = OdemeTipi.DepozitoIadesi,
                Aciklama = $"Depozito iadesi ({iadeTutari:N2} ₺)"
            };
            _context.Odemeler.Add(iadeKaydi);
        }

        _context.SaveChanges();
        return iadeKaydi;
    }

    public KiralamaBakiyeDto KiralamaBakiyesiGetir(int kiralamaId)
    {
        var kiralama = _context.Kiralamalar
            .AsNoTracking()
            .FirstOrDefault(k => k.Id == kiralamaId)
            ?? throw new GecersizIslemException("Kiralama kaydı bulunamadı.");

        var odemeler = _context.Odemeler
            .AsNoTracking()
            .Where(o => o.KiralamaId == kiralamaId)
            .ToList();

        var odenen = odemeler
            .Where(o => o.OdemeTipi is OdemeTipi.KiraOdemesi or OdemeTipi.GecikmeCezasi or OdemeTipi.KmAsimUcreti or OdemeTipi.HasarKesintisi)
            .Sum(o => o.Tutar);

        return new KiralamaBakiyeDto
        {
            KiralamaId = kiralama.Id,
            KiraTutari = kiralama.ToplamTutar,
            EkUcretler = kiralama.GecikmeUcreti + kiralama.KmAsimUcreti + kiralama.HasarKesintisi,
            GenelToplam = kiralama.GenelToplam,
            OdenenTutar = odenen,
            Depozito = kiralama.Depozito,
            DepozitoIadeEdildi = kiralama.DepozitoIadeEdildi
        };
    }
}

public interface IBelgeUyarisiService
{
    List<BelgeUyarisi> TumunuGetir();
    List<BelgeListDto> ListeDtoGetir();
    List<BelgeUyarisi> YaklasanUyarilariGetir(int gunEsigi = 30);
    List<BelgeUyarisi> SuresiDolanlariGetir();
    void Ekle(BelgeUyarisi belge);
    BelgeUyarisi Yenile(int belgeId, DateTime yeniBaslangic, DateTime yeniBitis, decimal yeniUcret);
    void Sil(int belgeId);
}

public class BelgeUyarisiService : IBelgeUyarisiService
{
    private readonly AracKiralamaDbContext _context;
    private readonly IRepository<BelgeUyarisi> _belgeRepo;

    public BelgeUyarisiService(AracKiralamaDbContext context, IRepository<BelgeUyarisi>? belgeRepo = null)
    {
        _context = context;
        _belgeRepo = belgeRepo ?? new EfRepository<BelgeUyarisi>(context);
    }

    public List<BelgeUyarisi> TumunuGetir() =>
        _context.BelgeUyarilari
            .Include(b => b.Arac)
            .AsNoTracking()
            .OrderBy(b => b.BitisTarihi)
            .ToList();

    public List<BelgeListDto> ListeDtoGetir() =>
        TumunuGetir()
            .Select(b => new BelgeListDto
            {
                Id = b.Id,
                Plaka = b.Arac?.Plaka ?? "-",
                AracBilgi = b.Arac is null ? "-" : $"{b.Arac.Marka} {b.Arac.Model}",
                BelgeTipi = b.BelgeTipi.ToString(),
                BaslangicTarihi = b.BaslangicTarihi,
                BitisTarihi = b.BitisTarihi,
                KalanGun = b.KalanGun,
                Ucret = b.Ucret
            })
            .ToList();

    public List<BelgeUyarisi> YaklasanUyarilariGetir(int gunEsigi = 30) =>
        TumunuGetir()
            .Where(b => b.KalanGun >= 0 && b.KalanGun <= gunEsigi)
            .OrderBy(b => b.KalanGun)
            .ToList();

    public List<BelgeUyarisi> SuresiDolanlariGetir() =>
        TumunuGetir()
            .Where(b => b.KalanGun < 0)
            .OrderBy(b => b.KalanGun)
            .ToList();

    public void Ekle(BelgeUyarisi belge)
    {
        if (belge.BitisTarihi.Date <= belge.BaslangicTarihi.Date)
            throw new GecersizIslemException("Belge bitiş tarihi başlangıç tarihinden sonra olmalıdır.");

        if (!_context.Araclar.Any(a => a.Id == belge.AracId))
            throw new GecersizIslemException("Belge eklenecek araç bulunamadı.");

        _context.BelgeUyarilari.Add(belge);
        _context.SaveChanges();
    }

    public BelgeUyarisi Yenile(int belgeId, DateTime yeniBaslangic, DateTime yeniBitis, decimal yeniUcret)
    {
        if (yeniBitis.Date <= yeniBaslangic.Date)
            throw new GecersizIslemException("Yeni bitiş tarihi başlangıç tarihinden sonra olmalıdır.");

        var belge = _context.BelgeUyarilari.Find(belgeId)
            ?? throw new GecersizIslemException("Yenilenecek belge kaydı bulunamadı.");

        belge.BaslangicTarihi = yeniBaslangic.Date;
        belge.BitisTarihi = yeniBitis.Date;
        belge.Ucret = yeniUcret;

        _context.SaveChanges();
        return belge;
    }

    public void Sil(int belgeId)
    {
        _ = _belgeRepo.GetById(belgeId)
            ?? throw new GecersizIslemException("Silinecek belge kaydı bulunamadı.");

        _belgeRepo.Delete(belgeId);
    }
}

public interface ISubeService
{
    List<Sube> TumunuGetir();
    void Ekle(Sube sube);
    void Guncelle(Sube sube);
    void Sil(int subeId);
    void AracTransferEt(int aracId, int hedefSubeId);
    Dictionary<string, int> SubeAracDagilimi();
}

public class SubeService : ISubeService
{
    private readonly AracKiralamaDbContext _context;
    private readonly IRepository<Sube> _subeRepo;

    public SubeService(AracKiralamaDbContext context, IRepository<Sube>? subeRepo = null)
    {
        _context = context;
        _subeRepo = subeRepo ?? new EfRepository<Sube>(context);
    }

    public List<Sube> TumunuGetir() =>
        _subeRepo.GetAll().OrderBy(s => s.Sehir).ThenBy(s => s.SubeAdi).ToList();

    public void Ekle(Sube sube)
    {
        if (_subeRepo.Find(s => s.SubeAdi == sube.SubeAdi && s.Sehir == sube.Sehir).Count > 0)
            throw new GecersizIslemException($"'{sube.Sehir}' şehrinde '{sube.SubeAdi}' adlı şube zaten mevcut.");

        _subeRepo.Add(sube);
    }

    public void Guncelle(Sube sube) => _subeRepo.Update(sube);

    public void Sil(int subeId)
    {
        _ = _subeRepo.GetById(subeId)
            ?? throw new GecersizIslemException("Silinecek şube bulunamadı.");

        if (_context.Araclar.Any(a => a.SubeId == subeId))
            throw new GecersizIslemException("İçinde kayıtlı araç bulunan şube silinemez. Önce araçları başka şubeye transfer edin.");

        _subeRepo.Delete(subeId);
    }

    public void AracTransferEt(int aracId, int hedefSubeId)
    {
        var arac = _context.Araclar.Find(aracId)
            ?? throw new GecersizIslemException("Transfer edilecek araç bulunamadı.");

        var hedefSube = _context.Subeler.Find(hedefSubeId)
            ?? throw new GecersizIslemException("Hedef şube bulunamadı.");

        if (arac.Durum == AracDurumu.Kirada)
            throw new AracMusaitDegilException(arac.Plaka, "Kirada olan araç transfer edilemez.");

        if (arac.SubeId == hedefSube.Id)
            throw new GecersizIslemException("Araç zaten seçilen şubede bulunuyor.");

        arac.SubeId = hedefSube.Id;
        _context.SaveChanges();
    }

    public Dictionary<string, int> SubeAracDagilimi() =>
        _context.Subeler
            .Include(s => s.Araclar)
            .AsNoTracking()
            .ToDictionary(s => $"{s.SubeAdi} ({s.Sehir})", s => s.Araclar.Count);
}

public interface IAiSorguService
{
    AiSorgu Kaydet(int kullaniciId, AiOzellikTipi ozellikTipi, string soru, string yanit);
    List<AiSorgu> TumunuGetir();
    List<AiSorgu> KullaniciGecmisiGetir(int kullaniciId);
    void Sil(int sorguId);
}

public class AiSorguService : IAiSorguService
{
    private readonly AracKiralamaDbContext _context;
    private readonly IRepository<AiSorgu> _aiRepo;

    public AiSorguService(AracKiralamaDbContext context, IRepository<AiSorgu>? aiRepo = null)
    {
        _context = context;
        _aiRepo = aiRepo ?? new EfRepository<AiSorgu>(context);
    }

    public AiSorgu Kaydet(int kullaniciId, AiOzellikTipi ozellikTipi, string soru, string yanit)
    {
        var kayit = new AiSorgu
        {
            KullaniciId = kullaniciId,
            Tarih = DateTime.Now,
            OzellikTipi = ozellikTipi,
            Soru = soru?.Trim() ?? string.Empty,
            Yanit = yanit?.Trim() ?? string.Empty
        };

        _aiRepo.Add(kayit);
        return kayit;
    }

    public List<AiSorgu> TumunuGetir() =>
        _context.AiSorgulari
            .Include(q => q.Kullanici)
            .AsNoTracking()
            .OrderByDescending(q => q.Tarih)
            .ToList();

    public List<AiSorgu> KullaniciGecmisiGetir(int kullaniciId) =>
        _aiRepo.Find(q => q.KullaniciId == kullaniciId)
            .OrderByDescending(q => q.Tarih)
            .ToList();

    public void Sil(int sorguId)
    {
        _ = _aiRepo.GetById(sorguId)
            ?? throw new GecersizIslemException("Silinecek AI sorgu kaydı bulunamadı.");

        _aiRepo.Delete(sorguId);
    }
}
