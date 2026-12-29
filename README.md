![FiloAI Banner](docs/assets/filoai-cover.jpg)

# FiloAI — AI Destekli Araç Kiralama ve Filo Yönetim Sistemi

Nesne Tabanlı Programlama (2. Sınıf) dönem projesi kapsamında **C# / .NET 10**, **DevExpress WinForms v26.2**, **Entity Framework Core (SQLite)** ve **Google Gemini AI** kullanılarak katmanlı mimari ile geliştirilen masaüstü uygulaması.

## Özellikler
- **Modern `FiloAI` Arayüzü (DevExpress WinForms v26.2):** Kobalt mavi (`#2563EB`) üst başlık, sade sol navigasyon menüsü, yuvarlatılmış kart tasarımı ve canlı **Açık ↔ Koyu Tema** geçişi (`WXI` Clearness / Darkness).
- **Dashboard:** KPI kartları, 2 adet `ChartControl` (*Filo Durum Dağılımı* & *Şube Bazlı Araç Dağılımı*) ve yaklaşan bakım/belge uyarıları tablosu.
- **Araç Filosu & Polimorfizm:** `BinekArac`, `SUV`, `TicariArac`, `ElektrikliArac` tipleri için çok biçimli kira ve depozito hesabı, renkli durum rozetleri, arama/filtreleme, şube transferi, Excel/PDF dışa aktarma.
- **Müşteri Yönetimi:** `DXErrorProvider` ile canlı doğrulama, TC Kimlik / e-posta / ehliyet süresi kontrolleri.
- **Kiralama & İleri Tarihli Rezervasyon:** Tarih çakışma engeli, rezervasyon teslimi, dönüşte otomatik **gecikme cezası** ve **KM aşım ücreti** hesabı, **`XtraReport` PDF Kira Sözleşmesi** çıktısı.
- **Ödeme & Depozito:** Kısmi ödeme takibi, kalan bakiye hesabı ve hasar kesintili depozito iadesi.
- **Bakım & Belge Uyarıları:** Bakım başlatma/tamamlama (`SonrakiBakimKm` güncelleme) ve sigorta/kasko/muayene bitiş uyarıları + yenileme.
- **Güvenlik & Kullanıcı Yönetimi:** Rastgele salt + **PBKDF2 (SHA-256)** parola özetleme, rol bazlı erişim (`Admin` / `Personel`).
- **Google Gemini AI Asistanı:** Doğal dille araç önerisi, filo sağlık analizi, hasar notu özetleme ve SQLite üzerinde kalıcı sorgu geçmişi.

## Mimari (Katmanlı Yapı)
- **`AracKiralama.Entities`** — Soyut `Arac` sınıfı, alt araç sınıfları, domain modelleri, enum'lar ve özel exception sınıfları.
- **`AracKiralama.DataAccess`** — EF Core 10 + SQLite (`AracKiralamaDbContext`, TPH eşleme, `InitialCreate` migration), generic `IRepository<T>` / `EfRepository<T>`, `PasswordHasher` (PBKDF2), `DbInitializer`.
- **`AracKiralama.AI`** — Google Gemini REST API (`HttpClient`) servis katmanı (`IAIAsistanService`, `GeminiAsistanService`).
- **`AracKiralama.Business`** — Servis katmanı (`AuthService`, `AracService`, `MusteriService`, `KiralamaService`, `BakimService`, `OdemeService`, `BelgeUyarisiService`, `SubeService`, `KullaniciService`, `AiSorguService`, `FiloDashboardService`) ve UI için düz DTO'lar.
- **`AracKiralama.UI`** — DevExpress WinForms v26.2.3 masaüstü uygulaması (`LoginForm`, `MainForm`, `DashboardView`, tüm CRUD/filo/AI ekranları ve `KiraSozlesmesiReport`).
- **`AracKiralama.ConsoleDemo`** — Çekirdek iş mantığını etkileşimli menü ve `--auto` moduyla doğrulayan konsol aracı.

## Kullanılan Teknolojiler
- C# / .NET 10 & Visual Studio 2026
- DevExpress WinForms & Reporting (`v26.2.3`)
- Entity Framework Core `10.0.16` & SQLite
- Google Gemini API (`HttpClient`)

## Demo Giriş Bilgileri
| Rol | Kullanıcı Adı | Parola |
|---|---|---|
| Admin | `admin` | `admin123` |
| Personel | `personel` | `personel123` |

## Gemini API Anahtarı Ayarlama (Güvenli Kullanım)
API anahtarları **asla** GitHub reposuna yüklenmez (`.gitignore` ile hariç tutulmuştur):
1. `appsettings.example.json` dosyasını `appsettings.json` olarak kopyalayıp çalıştırılabilir klasöre (veya proje köküne) koyun ve `GeminiApiKey` alanını doldurun.
2. Alternatif olarak ortam değişkeni tanımlayın:
   ```powershell
   $env:GEMINI_API_KEY="BURAYA_API_ANAHTARINIZ"
   ```

## Kurulum ve Çalıştırma
```powershell
dotnet build AracKiralama.slnx
dotnet run --project AracKiralama.UI
```
*(Etkileşimli konsol doğrulaması için: `dotnet run --project AracKiralama.ConsoleDemo`)*

## Ekran Görüntüleri

### Dashboard (Açık Tema)
![Dashboard Açık Tema](docs/screenshots/dashboard-light.png)

### Dashboard (Koyu Tema)
![Dashboard Koyu Tema](docs/screenshots/dashboard-dark.png)

### Kullanıcı Yönetimi
![Kullanıcı Yönetimi](docs/screenshots/kullanici-yonetimi.png)

### Gemini AI Asistanı
![Gemini AI Asistanı](docs/screenshots/gemini-ai.png)
