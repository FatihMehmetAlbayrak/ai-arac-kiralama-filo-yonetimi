![FiloAI Banner](assets/filoai-cover.jpg)

# Dönem Projesi Raporu — AI Destekli Araç Kiralama ve Filo Yönetim Sistemi (`FiloAI`)

## 1. Kapak
- **Ders:** Nesne Tabanlı Programlama (2. Sınıf)
- **Proje Adı:** AI Destekli Araç Kiralama ve Filo Yönetim Sistemi (`FiloAI`)
- **Öğrenci Ad Soyad:** `[ADINIZ SOYADINIZ]`
- **Öğrenci Numarası:** `[ÖĞRENCİ NUMARANIZ]`
- **Teslim Tarihi:** `[TESLİM TARİHİ]`
- **GitHub Deposu:** https://github.com/FatihMehmetAlbayrak/ai-arac-kiralama-filo-yonetimi

---

## 2. Özet ve Projenin Amacı
Bu proje, araç kiralama ve filo yönetimi süreçlerini tek bir masaüstü uygulamada birleştirmek amacıyla Nesne Tabanlı Programlama (OOP) ilkeleri doğrultusunda geliştirilmiştir. Sistem; araç envanteri, müşteri kayıtları, ileri tarihli rezervasyonlar, teslim alma/gecikme/km aşım ücretlendirmesi, kısmi ödeme ve depozito iadesi, bakım ve belge uyarıları, şube transferleri, kullanıcı yönetimi ve **Google Gemini AI** destekli akıllı öneri/analiz özelliklerini içermektedir.

---

## 3. Kullanılan Teknolojiler
- **Geliştirme Ortamı & Dil:** Visual Studio 2026, C# / .NET 10
- **Masaüstü Arayüz:** DevExpress WinForms & Reporting (`v26.2.3`) — `XtraForm`, `GridControl`, `ChartControl`, `XtraTabControl`, `LookUpEdit`, `DateEdit`, `SpinEdit`, `DXErrorProvider`, `XtraReport`
- **Veritabanı & ORM:** SQLite & Entity Framework Core `10.0.16` (TPH eşleme, `InitialCreate` migration)
- **Güvenlik:** Rastgele 16-byte salt + PBKDF2 (SHA-256, 100.000 iterasyon) parola özetleme
- **Yapay Zeka:** Google Gemini REST API (`gemini-3.5-flash-lite`, `HttpClient`, `x-goog-api-key` header)
- **Sürüm Kontrolü:** Git & GitHub (public repository, `.gitignore` ile gizli dosyaların korunması)
- **Test:** xUnit birim testleri (`AracKiralama.Tests`)

---

## 4. Veritabanı Tasarımı (ER Şeması)
Veritabanı toplam **9 ilişkili tablodan** oluşmaktadır. Araç tipleri (`BinekArac`, `SUV`, `TicariArac`, `ElektrikliArac`) EF Core **TPH (Table Per Hierarchy)** yaklaşımıyla `Araclar` tablosundaki `AracTipi` ayrıştırıcı kolonu üzerinden saklanır.

```mermaid
erDiagram
    SUBELER ||--o{ ARACLAR : "barindirir"
    ARACLAR ||--o{ KIRALAMALAR : "kiralanir"
    ARACLAR ||--o{ BAKIM_KAYITLARI : "bakim_gorur"
    ARACLAR ||--o{ BELGE_UYARILARI : "takip_edilir"
    MUSTERILER ||--o{ KIRALAMALAR : "yapar"
    KIRALAMALAR ||--o{ ODEMELER : "icerebilir"
    KULLANICILAR ||--o{ KIRALAMALAR : "olusturur"
    KULLANICILAR ||--o{ AI_SORGULARI : "sorar"

    SUBELER { int Id PK; string SubeAdi; string Sehir; string Telefon }
    ARACLAR { int Id PK; int SubeId FK; string Plaka UK; string AracTipi; decimal GunlukBazUcret; int GuncelKm; string Durum }
    MUSTERILER { int Id PK; string AdSoyad; string TcKimlikNo UK; string Email; date EhliyetTarihi }
    KIRALAMALAR { int Id PK; int AracId FK; int MusteriId FK; int KullaniciId FK; datetime BaslangicTarihi; datetime PlanlananBitisTarihi; decimal ToplamTutar; decimal GecikmeUcreti; decimal KmAsimUcreti; string Durum }
    ODEMELER { int Id PK; int KiralamaId FK; decimal Tutar; string OdemeYontemi; string OdemeTipi }
    BAKIM_KAYITLARI { int Id PK; int AracId FK; datetime BakimTarihi; string IslemTuru; decimal Maliyet; bool TamamlandiMi }
    BELGE_UYARILARI { int Id PK; int AracId FK; string BelgeTipi; date BitisTarihi; decimal Ucret }
    KULLANICILAR { int Id PK; string KullaniciAdi UK; string SifreHash; string Rol }
    AI_SORGULARI { int Id PK; int KullaniciId FK; datetime Tarih; string Soru; string Yanit; string OzellikTipi }
```

---

## 5. Sınıf Yapısı, Mimari ve OOP Kavramları

Çözüm **5 ana katmana** + **1 test projesine** ayrılmıştır:
- `AracKiralama.Entities` → Varlık sınıfları, enum'lar ve özel exception'lar
- `AracKiralama.DataAccess` → `AracKiralamaDbContext`, `IRepository<T>`, `EfRepository<T>`, `PasswordHasher`, `Migrations`, `DbInitializer`
- `AracKiralama.AI` → `IAIAsistanService`, `GeminiAsistanService`, `FiloOzetDto`
- `AracKiralama.Business` → İş mantığı servisleri ve UI için düz DTO'lar
- `AracKiralama.UI` → DevExpress WinForms arayüzü ve `KiraSozlesmesiReport`
- `AracKiralama.Tests` → xUnit birim testleri

```mermaid
classDiagram
    class Arac {
        <<abstract>>
        +string Plaka
        +decimal GunlukBazUcret
        +int GuncelKm
        +KiraHesapla(int gunSayisi)* decimal
        +DepozitoHesapla()* decimal
        +BakimGerekliMi(int esik) bool
    }
    Arac <|-- BinekArac
    Arac <|-- SUV
    Arac <|-- TicariArac
    Arac <|-- ElektrikliArac
```

| OOP Kavramı | Projede Kullanıldığı Yer |
|---|---|
| **Soyutlama (`abstract`)** | `Arac` soyut taban sınıfı |
| **Kalıtım (`Inheritance`)** | `BinekArac`, `SUV`, `TicariArac`, `ElektrikliArac` ← `Arac` |
| **Çok Biçimlilik (`Polymorphism`)** | Her araç tipinin `KiraHesapla()` ve `DepozitoHesapla()` metotlarını farklı kuralla ezmesi (`override`) |
| **Kapsülleme (`Encapsulation`)** | `Plaka`, `TcKimlikNo`, `Email`, `Yil`, `GunlukBazUcret`, `GuncelKm` property doğrulamaları |
| **Arayüz (`Interface`) & Generic** | `IRepository<T>`, `IAracService`, `IKiralamaService`, `IBakimService`, `IOdemeService`, `IAIAsistanService` |
| **Koleksiyonlar** | `List<T>`, `Dictionary<AracDurumu, int>`, `Dictionary<string, decimal>` |
| **İstisna Yönetimi** | `AracMusaitDegilException`, `TarihCakismaException`, `GecersizIslemException` + `try/catch` |

---

## 6. Ekran Görüntüleri ile Uygulamanın Tanıtımı

### Dashboard (Açık Tema)
![Dashboard Açık Tema](screenshots/dashboard-light.png)

### Dashboard (Koyu Tema)
![Dashboard Koyu Tema](screenshots/dashboard-dark.png)

### Kullanıcı Yönetimi
![Kullanıcı Yönetimi](screenshots/kullanici-yonetimi.png)

### Gemini AI Asistanı
![Gemini AI Asistanı](screenshots/gemini-ai.png)

---

## 7. Karşılaşılan Zorluklar ve Çözümler
1. **DevExpress 30 günlük deneme süresinin korunması:** Çekirdek katmanlar (`Entities`, `DataAccess`, `Business`, `AI`) ve `ConsoleDemo` önce DevExpress kurulmadan geliştirildi; deneme süresi yalnızca sunuma 30 günden az kala başlatılarak arayüz tek seferde bağlandı.
2. **Gemini API `AQ.` anahtarı ve `HTTP 401` / `404` hataları:** Google AI Studio'nun yeni nesil anahtarlarının `?key=` yerine `x-goog-api-key` header'ı gerektirdiği tespit edildi; ayrıca `gemini-2.5-flash` modeli yeni hesaplarda kapatıldığı için varsayılan model `gemini-3.5-flash-lite` olarak güncellendi ve canlı testler doğrulandı.
3. **EF Core SQLite `NU1903` uyarısı:** `Microsoft.EntityFrameworkCore.Sqlite` paketi `10.0.16` sürümüne yükseltilerek `SQLitePCLRaw 2.1.14` ile güvenlik uyarısı giderildi.
4. **İleri tarihli rezervasyon yönetimi:** İleri tarihli kiralamaların aracı anında `Kirada` yapması sorunu `KiralamaDurumu.Rezerve` ve `RezervasyonTeslimEt()` akışıyla çözüldü.
5. **Parola güvenliği ve API anahtarı gizliliği:** Sabit SHA-256 yerine PBKDF2 + rastgele salt yapısına geçildi; API anahtarı ortam değişkeni (`GEMINI_API_KEY`) üzerinden okunarak `.gitignore` ile korundu.

---

## 8. Sonuç, GitHub Bağlantısı ve Kaynaklar
Proje, dönem projesi yönergesindeki tüm teknik gereksinimleri (OOP ilkeleri, ilişkili veritabanı ve EF Core migration, DevExpress WinForms & Reporting, GitHub sürüm kontrolü ve canlı Gemini AI entegrasyonu) karşılar biçimde tamamlanmıştır.

- **GitHub Deposu:** https://github.com/FatihMehmetAlbayrak/ai-arac-kiralama-filo-yonetimi
- **Kaynaklar:**
  - Microsoft Entity Framework Core Belgeleri: https://learn.microsoft.com/ef/core
  - DevExpress WinForms Belgeleri: https://docs.devexpress.com
  - Google Gemini API Belgeleri: https://ai.google.dev
- **Yapay Zeka Kullanım Beyanı:** Uygulama içinde Google Gemini API (`gemini-3.5-flash-lite`) canlı araç önerisi, filo analizi ve hasar notu özetleme özellikleri için entegre edilmiştir. Geliştirme sürecinde mimari planlama, kod iyileştirme ve dokümantasyon aşamalarında yapay zeka asistanından yararlanılmış, tüm çıktılar derleme ve çalışma zamanı testleriyle doğrulanmıştır.
