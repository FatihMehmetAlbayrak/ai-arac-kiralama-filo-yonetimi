# AI Destekli Araç Kiralama ve Filo Yönetim Sistemi

Nesne Tabanlı Programlama (2. Sınıf) dönem projesi kapsamında C# ve katmanlı mimari ile geliştirilen masaüstü araç kiralama ve filo yönetim uygulaması.

## Mimari (Katmanlı Yapı)
- **`AracKiralama.Entities`** — Soyut `Arac` sınıfı, kalıtım (`BinekArac`, `SUV`, `TicariArac`, `ElektrikliArac`), çok biçimli kira/depozito hesabı, kapsülleme, enum'lar ve özel domain exception sınıfları.
- **`AracKiralama.DataAccess`** — Entity Framework Core + SQLite (`AracKiralamaDbContext`, TPH eşleme), generic `IRepository<T>` / `EfRepository<T>`, başlangıç verileri (`DbInitializer`).
- **`AracKiralama.AI`** — Google Gemini API (`HttpClient`) entegrasyonu (`IAIAsistanService`, `GeminiAsistanService`).
- **`AracKiralama.Business`** — Kimlik doğrulama, araç/müşteri/kiralama/rezervasyon/teslim servisleri, gecikme ve km aşım ücreti hesabı, bakım (`BakimService`), ödeme & depozito (`OdemeService`), belge uyarıları (`BelgeUyarisiService`), şube transferi (`SubeService`), AI sorgu geçmişi (`AiSorguService`) ve filo dashboard istatistikleri.
- **`AracKiralama.ConsoleDemo`** — DevExpress arayüzü kurulmadan önce tüm çekirdek iş mantığının ve veritabanı akışlarının doğrulanması için konsol test projesi.
- *(Sonraki Aşama)* **`AracKiralama.UI`** — DevExpress WinForms arayüz katmanı (`RibbonForm`, `GridControl`, `ChartControl`, `XtraReport`).

## Kullanılan Teknolojiler
- C# / .NET 10
- Visual Studio 2026
- Entity Framework Core 10 & SQLite
- Google Gemini API (`HttpClient`)
- DevExpress WinForms *(30 günlük deneme süresi arayüz aşamasında başlatılacaktır)*

## Güvenlik ve Yapılandırma
API anahtarları **kesinlikle** repoya yüklenmez:
1. `appsettings.example.json` dosyasını `appsettings.json` olarak kopyalayın (`.gitignore` ile hariç tutulmuştur) ve kendi `GeminiApiKey` değerinizi yazın.
2. Alternatif olarak `GEMINI_API_KEY` ortam değişkenini tanımlayabilirsiniz.

## Çalıştırma (Çekirdek Demo)
```powershell
dotnet build
dotnet run --project AracKiralama.ConsoleDemo
```
