namespace AracKiralama.Business.Dtos;

/// <summary>
/// DevExpress GridControl ve XtraReport veri bağlama (DataBinding) için düzleştirilmiş liste DTO'ları.
/// </summary>
public class AracListDto
{
    public int Id { get; set; }
    public string Plaka { get; set; } = string.Empty;
    public string AracTipi { get; set; } = string.Empty;
    public string MarkaModel { get; set; } = string.Empty;
    public int Yil { get; set; }
    public string SubeAdi { get; set; } = string.Empty;
    public string YakitTuru { get; set; } = string.Empty;
    public string VitesTuru { get; set; } = string.Empty;
    public decimal GunlukBazUcret { get; set; }
    public int GuncelKm { get; set; }
    public int SonrakiBakimKm { get; set; }
    public string Durum { get; set; } = string.Empty;
    public bool BakimYaklasti { get; set; }
}

public class KiralamaListDto
{
    public int Id { get; set; }
    public string Plaka { get; set; } = string.Empty;
    public string AracBilgi { get; set; } = string.Empty;
    public string MusteriAdSoyad { get; set; } = string.Empty;
    public string PersonelAdSoyad { get; set; } = string.Empty;
    public DateTime BaslangicTarihi { get; set; }
    public DateTime PlanlananBitisTarihi { get; set; }
    public DateTime? GercekTeslimTarihi { get; set; }
    public decimal ToplamTutar { get; set; }
    public decimal EkUcretler { get; set; }
    public decimal GenelToplam { get; set; }
    public decimal Depozito { get; set; }
    public bool DepozitoIadeEdildi { get; set; }
    public string Durum { get; set; } = string.Empty;
}

public class BakimListDto
{
    public int Id { get; set; }
    public string Plaka { get; set; } = string.Empty;
    public string AracBilgi { get; set; } = string.Empty;
    public DateTime BakimTarihi { get; set; }
    public string IslemTuru { get; set; } = string.Empty;
    public int YapilanKm { get; set; }
    public decimal Maliyet { get; set; }
    public string ServisAdi { get; set; } = string.Empty;
    public bool TamamlandiMi { get; set; }
    public DateTime? TamamlanmaTarihi { get; set; }
}

public class BelgeListDto
{
    public int Id { get; set; }
    public string Plaka { get; set; } = string.Empty;
    public string AracBilgi { get; set; } = string.Empty;
    public string BelgeTipi { get; set; } = string.Empty;
    public DateTime BaslangicTarihi { get; set; }
    public DateTime BitisTarihi { get; set; }
    public int KalanGun { get; set; }
    public decimal Ucret { get; set; }
}

public class OdemeListDto
{
    public int Id { get; set; }
    public int KiralamaId { get; set; }
    public DateTime OdemeTarihi { get; set; }
    public string OdemeTipi { get; set; } = string.Empty;
    public string OdemeYontemi { get; set; } = string.Empty;
    public decimal Tutar { get; set; }
    public string Aciklama { get; set; } = string.Empty;
}

public class KullaniciListDto
{
    public int Id { get; set; }
    public string KullaniciAdi { get; set; } = string.Empty;
    public string AdSoyad { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty;
}
