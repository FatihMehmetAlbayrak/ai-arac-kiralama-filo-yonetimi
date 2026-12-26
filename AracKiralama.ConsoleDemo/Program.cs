using System.Text;
using System.Text.Json;
using AracKiralama.AI.Services;
using AracKiralama.Business.Services;
using AracKiralama.DataAccess.Context;
using AracKiralama.DataAccess.Seed;
using AracKiralama.Entities.Enums;
using AracKiralama.Entities.Exceptions;

Console.OutputEncoding = Encoding.UTF8;
Console.WriteLine("=== AI Destekli Araç Kiralama ve Filo Yönetim Sistemi (Adım 1 Testi) ===\n");

var dbPath = Path.Combine(AppContext.BaseDirectory, "arackiralama_demo.db");
if (File.Exists(dbPath))
    File.Delete(dbPath);

using var context = new AracKiralamaDbContext(dbPath);
DbInitializer.Initialize(context);

var authService = new AuthService(context);
var aracService = new AracService(context);
var musteriService = new MusteriService(context);
var kiralamaService = new KiralamaService(context);
var bakimService = new BakimService(context);
var odemeService = new OdemeService(context);
var belgeService = new BelgeUyarisiService(context);
var subeService = new SubeService(context);
var aiSorguService = new AiSorguService(context);
var dashboardService = new FiloDashboardService(context);

// 1) Giriş
var kullanici = authService.GirisYap("admin", "admin123")!;
Console.WriteLine($"[1] Giriş başarılı: {kullanici.AdSoyad} ({kullanici.Rol})");

// 2) Şube dağılımı ve araç transferi
var subeler = subeService.TumunuGetir();
var dagilim = subeService.SubeAracDagilimi();
Console.WriteLine("\n[2] Şube Araç Dağılımı:");
foreach (var item in dagilim)
    Console.WriteLine($"  - {item.Key}: {item.Value} araç");

var transferArac = aracService.MusaitAraclariGetir().First();
var hedefSube = subeler.First(s => s.Id != transferArac.SubeId);
subeService.AracTransferEt(transferArac.Id, hedefSube.Id);
Console.WriteLine($"  -> Transfer yapıldı: {transferArac.Plaka} => {hedefSube.SubeAdi}");

// 3) Bakım tamamlama (Peugeot 3008 - başlangıçta Bakimda)
var acikBakim = bakimService.TumunuGetir().First(b => !b.TamamlandiMi);
var tamamlananBakim = bakimService.BakimTamamla(acikBakim.Id, 7200m, 15000, "Periyodik bakım bitti.");
Console.WriteLine($"\n[3] Bakım tamamlandı: {tamamlananBakim.Arac?.Plaka} | Yeni Sonraki Bakım KM: {tamamlananBakim.Arac?.SonrakiBakimKm} | Yeni Durum: {tamamlananBakim.Arac?.Durum}");

// 4) İleri tarihli rezervasyon -> teslim etme -> gecikmeli ve km aşımlı iade
var arac = aracService.MusaitAraclariGetir().First();
var musteri = musteriService.TumunuGetir().First();
var rezerve = kiralamaService.KiralamaOlustur(
    arac.Id, musteri.Id, kullanici.Id,
    DateTime.Today.AddDays(2), DateTime.Today.AddDays(5), gunlukKmLimiti: 250);
Console.WriteLine($"\n[4] İleri tarihli rezervasyon: #{rezerve.Id} | Durum: {rezerve.Durum} | Araç Durumu: {aracService.IdIleGetir(arac.Id)?.Durum}");

try
{
    kiralamaService.KiralamaOlustur(arac.Id, musteri.Id, kullanici.Id, DateTime.Today.AddDays(3), DateTime.Today.AddDays(6));
}
catch (TarihCakismaException ex)
{
    Console.WriteLine($"  -> Çakışma engellendi: {ex.Message}");
}

var aktif = kiralamaService.RezervasyonTeslimEt(rezerve.Id);
Console.WriteLine($"  -> Müşteriye teslim edildi: #{aktif.Id} | Durum: {aktif.Durum} | Araç Durumu: {aracService.IdIleGetir(arac.Id)?.Durum}");

// 1 gün gecikme + km aşımı simülasyonu
var iade = kiralamaService.AracTeslimAl(
    aktif.Id,
    aktif.CikisKm + 1250,
    "Sağ ön tamponda hafif çizik var.",
    gercekTeslimTarihi: aktif.PlanlananBitisTarihi.AddDays(1),
    hasarKesintisi: 0m);
Console.WriteLine($"  -> Araç teslim alındı: Kira={iade.ToplamTutar:N2} ₺ | Gecikme={iade.GecikmeUcreti:N2} ₺ | KM Aşım={iade.KmAsimUcreti:N2} ₺ | Genel Toplam={iade.GenelToplam:N2} ₺");

// 5) Ödeme & depozito iadesi
odemeService.OdemeAl(iade.Id, iade.ToplamTutar, OdemeYontemi.KrediKarti, OdemeTipi.KiraOdemesi, "Kira bedeli tahsil edildi");
odemeService.DepozitoIadeEt(iade.Id, OdemeYontemi.Havale, hasarKesintisi: 500m, aciklama: "Tampon çizik kesintisi");
var bakiye = odemeService.KiralamaBakiyesiGetir(iade.Id);
Console.WriteLine($"\n[5] Ödeme Özeti (#{bakiye.KiralamaId}): Genel Toplam={bakiye.GenelToplam:N2} ₺ | Ödenen={bakiye.OdenenTutar:N2} ₺ | Kalan={bakiye.KalanBorc:N2} ₺ | Depozito İade Edildi={bakiye.DepozitoIadeEdildi}");

// 6) Belge uyarıları ve yenileme
var yaklasanBelgeler = belgeService.YaklasanUyarilariGetir(30);
Console.WriteLine($"\n[6] 30 Gün İçinde Bitecek Belge Sayısı: {yaklasanBelgeler.Count}");
if (yaklasanBelgeler.Count > 0)
{
    var ilk = yaklasanBelgeler[0];
    var yenilenen = belgeService.Yenile(ilk.Id, DateTime.Today, DateTime.Today.AddYears(1), ilk.Ucret + 1000m);
    Console.WriteLine($"  -> Belge yenilendi: {ilk.Arac?.Plaka} {yenilenen.BelgeTipi} | Yeni Kalan Gün: {yenilenen.KalanGun}");
}

// 7) AI sorgu geçmişi kaydı
string? apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
var configPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
if (string.IsNullOrWhiteSpace(apiKey) && File.Exists(configPath))
{
    using var doc = JsonDocument.Parse(File.ReadAllText(configPath));
    if (doc.RootElement.TryGetProperty("GeminiApiKey", out var keyProp))
        apiKey = keyProp.GetString();
}

var aiService = new GeminiAsistanService(apiKey);
var talep = "4 kişilik aile, geniş bagaj, otomatik vites";
var yanit = await aiService.AracOnerAsync(talep, aracService.MusaitAraclariGetir());
var aiKayit = aiSorguService.Kaydet(kullanici.Id, AiOzellikTipi.Oneri, talep, yanit);
Console.WriteLine($"\n[7] AI sorgusu veritabanına kaydedildi (#{aiKayit.Id}) | Toplam Kayıt: {aiSorguService.TumunuGetir().Count}");
Console.WriteLine($"    -> {yanit}");

// 8) Dashboard Özeti
var ozet = dashboardService.OzetGetir();
Console.WriteLine($"\n[8] Filo Özeti -> Araç: {ozet.ToplamArac} | Toplam Gelir: {ozet.ToplamKiraGeliri:N2} ₺ | Bakım Maliyeti: {ozet.ToplamBakimMaliyeti:N2} ₺");
Console.WriteLine("\n=== Adım 1 servis testleri başarıyla tamamlandı ===");
