using AracKiralama.Business.Dtos;
using AracKiralama.DataAccess.Context;
using AracKiralama.DataAccess.Repositories;
using AracKiralama.DataAccess.Security;
using AracKiralama.Entities.Enums;
using AracKiralama.Entities.Exceptions;
using AracKiralama.Entities.Models;

namespace AracKiralama.Business.Services;

public interface IKullaniciService
{
    List<KullaniciListDto> ListeDtoGetir();
    Kullanici KullaniciEkle(string kullaniciAdi, string sifre, string adSoyad, KullaniciRolu rol);
    void RolGuncelle(int kullaniciId, KullaniciRolu yeniRol);
    void SifreGuncelle(int kullaniciId, string yeniSifre);
    void Sil(int kullaniciId);
}

public class KullaniciService : IKullaniciService
{
    private readonly AracKiralamaDbContext _context;
    private readonly IRepository<Kullanici> _repository;

    public KullaniciService(AracKiralamaDbContext context, IRepository<Kullanici>? repository = null)
    {
        _context = context;
        _repository = repository ?? new EfRepository<Kullanici>(context);
    }

    public List<KullaniciListDto> ListeDtoGetir() =>
        _repository.GetAll()
            .OrderBy(k => k.KullaniciAdi)
            .Select(k => new KullaniciListDto
            {
                Id = k.Id,
                KullaniciAdi = k.KullaniciAdi,
                AdSoyad = k.AdSoyad,
                Rol = k.Rol.ToString()
            })
            .ToList();

    public Kullanici KullaniciEkle(string kullaniciAdi, string sifre, string adSoyad, KullaniciRolu rol)
    {
        var cleanUser = kullaniciAdi?.Trim() ?? string.Empty;
        if (cleanUser.Length < 3)
            throw new GecersizIslemException("Kullanıcı adı en az 3 karakter olmalıdır.");

        if (string.IsNullOrWhiteSpace(sifre) || sifre.Length < 6)
            throw new GecersizIslemException("Parola en az 6 karakter olmalıdır.");

        if (_repository.Find(k => k.KullaniciAdi == cleanUser).Count > 0)
            throw new GecersizIslemException($"'{cleanUser}' kullanıcı adı zaten kullanılıyor.");

        var kullanici = new Kullanici
        {
            KullaniciAdi = cleanUser,
            SifreHash = PasswordHasher.Hash(sifre),
            AdSoyad = adSoyad?.Trim() ?? string.Empty,
            Rol = rol
        };

        _repository.Add(kullanici);
        return kullanici;
    }

    public void RolGuncelle(int kullaniciId, KullaniciRolu yeniRol)
    {
        var kullanici = _repository.GetById(kullaniciId)
            ?? throw new GecersizIslemException("Kullanıcı bulunamadı.");

        if (kullanici.Rol == KullaniciRolu.Admin && yeniRol != KullaniciRolu.Admin)
        {
            var adminSayisi = _repository.Find(k => k.Rol == KullaniciRolu.Admin).Count;
            if (adminSayisi <= 1)
                throw new GecersizIslemException("Sistemde en az bir Admin kullanıcı bulunmalıdır.");
        }

        kullanici.Rol = yeniRol;
        _repository.Update(kullanici);
    }

    public void SifreGuncelle(int kullaniciId, string yeniSifre)
    {
        if (string.IsNullOrWhiteSpace(yeniSifre) || yeniSifre.Length < 6)
            throw new GecersizIslemException("Yeni parola en az 6 karakter olmalıdır.");

        var kullanici = _repository.GetById(kullaniciId)
            ?? throw new GecersizIslemException("Kullanıcı bulunamadı.");

        kullanici.SifreHash = PasswordHasher.Hash(yeniSifre);
        _repository.Update(kullanici);
    }

    public void Sil(int kullaniciId)
    {
        var kullanici = _repository.GetById(kullaniciId)
            ?? throw new GecersizIslemException("Silinecek kullanıcı bulunamadı.");

        if (kullanici.Rol == KullaniciRolu.Admin)
        {
            var adminSayisi = _repository.Find(k => k.Rol == KullaniciRolu.Admin).Count;
            if (adminSayisi <= 1)
                throw new GecersizIslemException("Son Admin kullanıcı silinemez.");
        }

        if (_context.Kiralamalar.Any(k => k.KullaniciId == kullaniciId && k.Durum == KiralamaDurumu.Aktif))
            throw new GecersizIslemException("Aktif kiralaması bulunan kullanıcı silinemez.");

        _repository.Delete(kullaniciId);
    }
}
