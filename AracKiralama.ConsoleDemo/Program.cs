using System.Text;
using System.Text.Json;
using AracKiralama.AI.Services;
using AracKiralama.Business.Services;
using AracKiralama.DataAccess.Context;
using AracKiralama.DataAccess.Seed;
using AracKiralama.Entities.Enums;
using AracKiralama.Entities.Exceptions;
using AracKiralama.Entities.Models;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

var dbPath = Path.Combine(AppContext.BaseDirectory, "arackiralama_demo.db");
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
var kullaniciService = new KullaniciService(context);
var dashboardService = new FiloDashboardService(context);

var apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
var configPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
if (string.IsNullOrWhiteSpace(apiKey) && File.Exists(configPath))
{
    try
    {
        using var doc = JsonDocument.Parse(File.ReadAllText(configPath));
        if (doc.RootElement.TryGetProperty("GeminiApiKey", out var keyProp))
            apiKey = keyProp.GetString();
    }
    catch { /* ignore malformed local config */ }
}
var aiService = new GeminiAsistanService(apiKey);

if (args.Contains("--auto", StringComparer.OrdinalIgnoreCase))
{
    await OtomatikTestCalistirAsync();
    return;
}

Kullanici? aktifKullanici = authService.GirisYap("admin", "admin123");

while (true)
{
    Console.Clear();
    Console.WriteLine("=================================================================");
    Console.WriteLine("  AI Destekli Araç Kiralama ve Filo Yönetim Sistemi (Demo .EXE)  ");
    Console.WriteLine("=================================================================");
    Console.WriteLine($"Aktif Kullanıcı : {(aktifKullanici is null ? "Giriş yapılmadı" : $"{aktifKullanici.AdSoyad} ({aktifKullanici.Rol})")}");
    Console.WriteLine($"Veritabanı      : {dbPath}");
    Console.WriteLine($"Gemini AI       : {(aiService.YapilandirildiMi ? "Yapılandırıldı" : "API anahtarı yok (güvenli mod)")}");
    Console.WriteLine("-----------------------------------------------------------------");
    Console.WriteLine("  1. Araçları Listele (DTO + 7 günlük polimorfik fiyat)");
    Console.WriteLine("  2. Yeni Araç Ekle (Binek / SUV / Ticari / Elektrikli)");
    Console.WriteLine("  3. Müşterileri Listele / Yeni Müşteri Ekle");
    Console.WriteLine("  4. Kiralamaları Listele / Rezervasyon Oluştur");
    Console.WriteLine("  5. Rezervasyon Teslim Et / Araç Teslim Al (Gecikme + KM)");
    Console.WriteLine("  6. Ödeme Al & Depozito İadesi");
    Console.WriteLine("  7. Bakım Kayıtları (Başlat / Tamamla)");
    Console.WriteLine("  8. Belge Uyarıları (Sigorta / Kasko / Muayene)");
    Console.WriteLine("  9. Şube Dağılımı & Araç Transferi");
    Console.WriteLine(" 10. Filo Özeti (Dashboard)");
    Console.WriteLine(" 11. Gemini AI Araç Önerisi & Geçmiş");
    Console.WriteLine(" 12. Kullanıcı Girişi / Değiştir");
    Console.WriteLine(" 13. Otomatik Tüm Senaryo Testini Çalıştır");
    Console.WriteLine("  0. Çıkış");
    Console.Write("\nSeçiminiz: ");
    var secim = Console.ReadLine()?.Trim();

    try
    {
        switch (secim)
        {
            case "1": AraclariListele(); break;
            case "2": YeniAracEkle(); break;
            case "3": MusteriMenusu(); break;
            case "4": KiralamaMenusu(); break;
            case "5": TeslimMenusu(); break;
            case "6": OdemeMenusu(); break;
            case "7": BakimMenusu(); break;
            case "8": BelgeMenusu(); break;
            case "9": SubeMenusu(); break;
            case "10": DashboardGoster(); break;
            case "11": await AiMenusuAsync(); break;
            case "12": GirisMenusu(); break;
            case "13": await OtomatikTestCalistirAsync(); break;
            case "0": return;
            default: Console.WriteLine("Geçersiz seçim."); break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\n[HATA] {ex.Message}");
    }

    Console.WriteLine("\nDevam etmek için bir tuşa basın...");
    Console.ReadKey(true);
}

void AraclariListele()
{
    Console.WriteLine("\n--- ARAÇ FİLOSU ---");
    var liste = aracService.TumunuGetir();
    foreach (var a in liste)
    {
        Console.WriteLine($"#{a.Id,-2} | {a.Plaka,-9} | {a.AracTipiAdi,-10} | {a.Marka} {a.Model} ({a.Yil}) | {a.Sube?.SubeAdi,-13} | {a.Durum,-7} | {a.GuncelKm,6} km | Günlük: {a.GunlukBazUcret:N0} ₺ | 7g: {a.KiraHesapla(7):N0} ₺");
    }
}

void YeniAracEkle()
{
    Console.WriteLine("\n--- YENİ ARAÇ EKLE ---");
    Console.WriteLine("Tip: 1=Binek, 2=SUV, 3=Ticari, 4=Elektrikli");
    var tip = Oku("Seçim: ");
    var subeler = subeService.TumunuGetir();
    foreach (var s in subeler) Console.WriteLine($"  #{s.Id} - {s}");
    var subeId = OkuInt("Şube ID: ");
    var plaka = Oku("Plaka: ");
    var marka = Oku("Marka: ");
    var model = Oku("Model: ");
    var yil = OkuInt("Yıl: ");
    var ucret = OkuDecimal("Günlük Baz Ücret (₺): ");
    var km = OkuInt("Güncel KM: ");

    Arac arac = tip switch
    {
        "2" => new SUV { DortCekerMi = Oku("4x4 mü? (e/h): ").Equals("e", StringComparison.OrdinalIgnoreCase) },
        "3" => new TicariArac { TasimaKapasitesiTon = (double)OkuDecimal("Taşıma Kapasitesi (ton): ") },
        "4" => new ElektrikliArac { MenzilKm = OkuInt("Menzil (km): "), YakitTuru = YakitTuru.Elektrik },
        _ => new BinekArac { KapiSayisi = 4 }
    };

    arac.SubeId = subeId;
    arac.Plaka = plaka;
    arac.Marka = marka;
    arac.Model = model;
    arac.Yil = yil;
    arac.GunlukBazUcret = ucret;
    arac.GuncelKm = km;
    arac.SonrakiBakimKm = km + 15000;
    arac.VitesTuru = VitesTuru.Otomatik;
    if (tip != "4") arac.YakitTuru = YakitTuru.Benzin;

    aracService.Ekle(arac);
    Console.WriteLine($"Araç eklendi: {arac}");
}

void MusteriMenusu()
{
    Console.WriteLine("\n--- MÜŞTERİLER ---");
    foreach (var m in musteriService.TumunuGetir())
        Console.WriteLine($"#{m.Id} | {m.AdSoyad} | TC: {m.TcKimlikNo} | Tel: {m.Telefon} | Ehliyet: {m.EhliyetSinifi} ({m.EhliyetTarihi:dd.MM.yyyy})");

    if (!Oku("\nYeni müşteri eklemek ister misiniz? (e/h): ").Equals("e", StringComparison.OrdinalIgnoreCase))
        return;

    var musteri = new Musteri
    {
        AdSoyad = Oku("Ad Soyad: "),
        TcKimlikNo = Oku("TC Kimlik No (11 hane): "),
        Telefon = Oku("Telefon: "),
        Email = Oku("E-posta: "),
        EhliyetSinifi = "B",
        EhliyetTarihi = OkuTarih("Ehliyet Tarihi (gg.aa.yyyy): ")
    };
    musteriService.Ekle(musteri);
    Console.WriteLine("Müşteri eklendi.");
}

void KiralamaMenusu()
{
    Console.WriteLine("\n--- KİRALAMALAR ---");
    foreach (var k in kiralamaService.ListeDtoGetir())
        Console.WriteLine($"#{k.Id} | {k.Plaka} | {k.MusteriAdSoyad} | {k.BaslangicTarihi:dd.MM.yyyy}-{k.PlanlananBitisTarihi:dd.MM.yyyy} | {k.Durum} | Toplam: {k.GenelToplam:N2} ₺");

    if (!Oku("\nYeni kiralama/rezervasyon oluşturmak ister misiniz? (e/h): ").Equals("e", StringComparison.OrdinalIgnoreCase))
        return;

    if (aktifKullanici is null) { Console.WriteLine("Önce giriş yapmalısınız."); return; }
    AraclariListele();
    var aracId = OkuInt("Araç ID: ");
    foreach (var m in musteriService.TumunuGetir()) Console.WriteLine($"  #{m.Id} - {m}");
    var musteriId = OkuInt("Müşteri ID: ");
    var bas = OkuTarih("Başlangıç Tarihi (gg.aa.yyyy): ");
    var bit = OkuTarih("Bitiş Tarihi (gg.aa.yyyy): ");
    var kayit = kiralamaService.KiralamaOlustur(aracId, musteriId, aktifKullanici.Id, bas, bit);
    Console.WriteLine($"Oluşturuldu: #{kayit.Id} | Durum: {kayit.Durum} | Tutar: {kayit.ToplamTutar:N2} ₺ | Depozito: {kayit.Depozito:N2} ₺");
}

void TeslimMenusu()
{
    Console.WriteLine("\n--- TESLİM ET / TESLİM AL ---");
    var kayitlar = kiralamaService.ListeDtoGetir().Where(k => k.Durum is "Rezerve" or "Aktif").ToList();
    if (kayitlar.Count == 0) { Console.WriteLine("Rezerve veya Aktif kiralama yok."); return; }
    foreach (var k in kayitlar)
        Console.WriteLine($"#{k.Id} | {k.Plaka} | {k.MusteriAdSoyad} | {k.Durum} | {k.BaslangicTarihi:dd.MM.yyyy}-{k.PlanlananBitisTarihi:dd.MM.yyyy}");

    var id = OkuInt("Kiralama ID: ");
    var islem = Oku("1=Rezervasyonu Teslim Et, 2=Aracı Teslim Al: ");
    if (islem == "1")
    {
        var k = kiralamaService.RezervasyonTeslimEt(id);
        Console.WriteLine($"Teslim edildi: #{k.Id} -> {k.Durum}");
    }
    else if (islem == "2")
    {
        var km = OkuInt("Dönüş KM: ");
        var not = Oku("Hasar/Teslim Notu: ");
        var k = kiralamaService.AracTeslimAl(id, km, not);
        Console.WriteLine($"Teslim alındı: Kira={k.ToplamTutar:N2} ₺ | Gecikme={k.GecikmeUcreti:N2} ₺ | KM Aşım={k.KmAsimUcreti:N2} ₺ | Genel={k.GenelToplam:N2} ₺");
    }
}

void OdemeMenusu()
{
    Console.WriteLine("\n--- ÖDEMELER & DEPOZİTO ---");
    foreach (var k in kiralamaService.ListeDtoGetir())
    {
        var b = odemeService.KiralamaBakiyesiGetir(k.Id);
        Console.WriteLine($"#{k.Id} | {k.Plaka} | Toplam: {b.GenelToplam:N2} ₺ | Ödenen: {b.OdenenTutar:N2} ₺ | Kalan: {b.KalanBorc:N2} ₺ | Depozito İade: {b.DepozitoIadeEdildi}");
    }
    var sec = Oku("\n1=Ödeme Al, 2=Depozito İade Et, Enter=Geri: ");
    if (sec == "1")
    {
        var id = OkuInt("Kiralama ID: ");
        var tutar = OkuDecimal("Tutar (₺): ");
        odemeService.OdemeAl(id, tutar, OdemeYontemi.KrediKarti);
        Console.WriteLine("Ödeme kaydedildi.");
    }
    else if (sec == "2")
    {
        var id = OkuInt("Kiralama ID: ");
        var kesinti = OkuDecimal("Hasar Kesintisi (₺): ");
        var iade = odemeService.DepozitoIadeEt(id, OdemeYontemi.Havale, kesinti);
        Console.WriteLine(iade is null ? "Depozitonun tamamı hasar kesintisi olarak tutuldu." : $"Depozito iade edildi: {iade.Tutar:N2} ₺");
    }
}

void BakimMenusu()
{
    Console.WriteLine("\n--- BAKIM KAYITLARI ---");
    foreach (var b in bakimService.ListeDtoGetir())
        Console.WriteLine($"#{b.Id} | {b.Plaka} | {b.IslemTuru} | {b.ServisAdi} | {b.Maliyet:N2} ₺ | Tamamlandı: {b.TamamlandiMi}");

    var sec = Oku("\n1=Bakım Başlat, 2=Bakım Tamamla, Enter=Geri: ");
    if (sec == "1")
    {
        AraclariListele();
        var aracId = OkuInt("Araç ID: ");
        var servis = Oku("Servis Adı: ");
        var aciklama = Oku("Açıklama: ");
        bakimService.BakimBaslat(aracId, BakimIslemTuru.Periyodik, servis, aciklama);
        Console.WriteLine("Araç bakıma alındı.");
    }
    else if (sec == "2")
    {
        var id = OkuInt("Bakım Kaydı ID: ");
        var maliyet = OkuDecimal("Gerçek Maliyet (₺): ");
        var b = bakimService.BakimTamamla(id, maliyet);
        Console.WriteLine($"Bakım tamamlandı. Araç durumu: {b.Arac?.Durum}");
    }
}

void BelgeMenusu()
{
    Console.WriteLine("\n--- BELGE UYARILARI ---");
    foreach (var b in belgeService.ListeDtoGetir())
        Console.WriteLine($"#{b.Id} | {b.Plaka} | {b.BelgeTipi} | Bitiş: {b.BitisTarihi:dd.MM.yyyy} | Kalan: {b.KalanGun} gün | {b.Ucret:N2} ₺");

    if (!Oku("\nBelge yenilemek ister misiniz? (e/h): ").Equals("e", StringComparison.OrdinalIgnoreCase))
        return;

    var id = OkuInt("Belge ID: ");
    var ucret = OkuDecimal("Yenileme Ücreti (₺): ");
    belgeService.Yenile(id, DateTime.Today, DateTime.Today.AddYears(1), ucret);
    Console.WriteLine("Belge 1 yıl yenilendi.");
}

void SubeMenusu()
{
    Console.WriteLine("\n--- ŞUBE DAĞILIMI ---");
    foreach (var item in subeService.SubeAracDagilimi())
        Console.WriteLine($"  - {item.Key}: {item.Value} araç");

    if (!Oku("\nAraç transfer etmek ister misiniz? (e/h): ").Equals("e", StringComparison.OrdinalIgnoreCase))
        return;

    AraclariListele();
    var aracId = OkuInt("Araç ID: ");
    foreach (var s in subeService.TumunuGetir()) Console.WriteLine($"  #{s.Id} - {s}");
    var subeId = OkuInt("Hedef Şube ID: ");
    subeService.AracTransferEt(aracId, subeId);
    Console.WriteLine("Araç transfer edildi.");
}

void DashboardGoster()
{
    var ozet = dashboardService.OzetGetir();
    Console.WriteLine("\n--- FİLO ÖZETİ ---");
    Console.WriteLine($"Toplam Araç          : {ozet.ToplamArac}");
    Console.WriteLine($"Toplam Kira Geliri   : {ozet.ToplamKiraGeliri:N2} ₺");
    Console.WriteLine($"Toplam Bakım Maliyet : {ozet.ToplamBakimMaliyeti:N2} ₺");
    Console.WriteLine("Durum Dağılımı:");
    foreach (var d in ozet.DurumDagilimi)
        Console.WriteLine($"  - {d.Key}: {d.Value}");
    Console.WriteLine("Bakımı Yaklaşanlar   : " + (ozet.BakimYaklasanPlakalar.Count > 0 ? string.Join(", ", ozet.BakimYaklasanPlakalar) : "Yok"));
    Console.WriteLine("Belgesi Yaklaşanlar  : " + (ozet.BelgesiYaklasanUyarilar.Count > 0 ? string.Join(", ", ozet.BelgesiYaklasanUyarilar) : "Yok"));
}

async Task AiMenusuAsync()
{
    Console.WriteLine("\n--- GEMINI AI ASİSTANI ---");
    var talep = Oku("Müşteri talebi (boş=sadece geçmişi göster): ");
    if (!string.IsNullOrWhiteSpace(talep))
    {
        var yanit = await aiService.AracOnerAsync(talep, aracService.MusaitAraclariGetir());
        Console.WriteLine($"\nAI Yanıtı:\n{yanit}");
        if (aktifKullanici is not null)
            aiSorguService.Kaydet(aktifKullanici.Id, AiOzellikTipi.Oneri, talep, yanit);
    }

    Console.WriteLine("\nSon AI Sorguları:");
    foreach (var q in aiSorguService.TumunuGetir().Take(5))
        Console.WriteLine($"  #{q.Id} [{q.Tarih:dd.MM HH:mm}] {q.Soru} -> {q.Yanit[..Math.Min(80, q.Yanit.Length)]}");
}

void GirisMenusu()
{
    var k = Oku("Kullanıcı Adı (ör. admin / personel): ");
    var s = Oku("Parola (ör. admin123 / personel123): ");
    var bulunan = authService.GirisYap(k, s);
    if (bulunan is null)
        Console.WriteLine("Hatalı kullanıcı adı veya parola.");
    else
    {
        aktifKullanici = bulunan;
        Console.WriteLine($"Giriş yapıldı: {bulunan.AdSoyad} ({bulunan.Rol})");
    }
}

async Task OtomatikTestCalistirAsync()
{
    Console.WriteLine("\n=== Otomatik Çekirdek Test Başlıyor ===");
    var admin = authService.GirisYap("admin", "admin123")!;
    Console.WriteLine($"[1] Giriş (PBKDF2): {admin.AdSoyad} ({admin.Rol})");
    Console.WriteLine($"[2] Toplam Araç: {aracService.TumunuGetir().Count} | Şube: {subeService.TumunuGetir().Count}");
    Console.WriteLine($"[3] Müsait Araçlar:");
    foreach (var a in aracService.MusaitAraclariGetir())
        Console.WriteLine($"    - {a} | 7g: {a.KiraHesapla(7):N2} ₺ | Depozito: {a.DepozitoHesapla():N2} ₺");
    var ozet = dashboardService.OzetGetir();
    Console.WriteLine($"[4] Filo Gelir: {ozet.ToplamKiraGeliri:N2} ₺ | Bakım: {ozet.ToplamBakimMaliyeti:N2} ₺");
    var aiMsg = await aiService.AracOnerAsync("4 kişilik aile, geniş bagaj", aracService.MusaitAraclariGetir());
    Console.WriteLine($"[5] Gemini AI: {aiMsg}");
    Console.WriteLine("=== Otomatik Test Tamamlandı ===");
}

static string Oku(string prompt)
{
    Console.Write(prompt);
    return Console.ReadLine()?.Trim() ?? string.Empty;
}

static int OkuInt(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        if (int.TryParse(Console.ReadLine()?.Trim(), out var v)) return v;
        Console.WriteLine("Lütfen geçerli bir tam sayı girin.");
    }
}

static decimal OkuDecimal(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        var raw = Console.ReadLine()?.Trim().Replace(',', '.') ?? "";
        if (decimal.TryParse(raw, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var v))
            return v;
        Console.WriteLine("Lütfen geçerli bir tutar girin.");
    }
}

static DateTime OkuTarih(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        var raw = Console.ReadLine()?.Trim() ?? "";
        if (DateTime.TryParseExact(raw, "dd.MM.yyyy", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out var dt))
            return dt;
        Console.WriteLine("Lütfen gg.aa.yyyy biçiminde girin (ör. 30.12.2026).");
    }
}
