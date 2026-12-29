using System.IO;
using System.Text.Json;
using AracKiralama.AI.Services;
using AracKiralama.Business.Services;
using AracKiralama.DataAccess.Context;
using AracKiralama.DataAccess.Seed;
using AracKiralama.Entities.Models;

namespace AracKiralama.UI.Infrastructure;

/// <summary>
/// Masaüstü uygulaması genelinde kullanılan veritabanı ve iş katmanı servislerini tek noktadan yönetir.
/// </summary>
public sealed class AppServices : IDisposable
{
    public AracKiralamaDbContext Context { get; }
    public string DatabasePath { get; }
    public IAuthService Auth { get; }
    public IAracService Arac { get; }
    public IMusteriService Musteri { get; }
    public IKiralamaService Kiralama { get; }
    public IBakimService Bakim { get; }
    public IOdemeService Odeme { get; }
    public IBelgeUyarisiService Belge { get; }
    public ISubeService Sube { get; }
    public IAiSorguService AiSorgu { get; }
    public IKullaniciService Kullanici { get; }
    public FiloDashboardService Dashboard { get; }
    public IAIAsistanService Ai { get; }

    public Kullanici? AktifKullanici { get; set; }

    public AppServices()
    {
        DatabasePath = Path.Combine(AppContext.BaseDirectory, "arackiralama.db");
        Context = new AracKiralamaDbContext(DatabasePath);
        DbInitializer.Initialize(Context);

        Auth = new AuthService(Context);
        Arac = new AracService(Context);
        Musteri = new MusteriService(Context);
        Kiralama = new KiralamaService(Context);
        Bakim = new BakimService(Context);
        Odeme = new OdemeService(Context);
        Belge = new BelgeUyarisiService(Context);
        Sube = new SubeService(Context);
        AiSorgu = new AiSorguService(Context);
        Kullanici = new KullaniciService(Context);
        Dashboard = new FiloDashboardService(Context);

        var (apiKey, model) = LoadGeminiConfig();
        Ai = new GeminiAsistanService(apiKey, model);
    }

    private static (string? apiKey, string model) LoadGeminiConfig()
    {
        var apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
        var model = Environment.GetEnvironmentVariable("GEMINI_MODEL") ?? "gemini-3.5-flash-lite";

        var candidates = new[]
        {
            Path.Combine(AppContext.BaseDirectory, "appsettings.json"),
            Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json")
        };

        foreach (var path in candidates)
        {
            if (!File.Exists(path)) continue;
            try
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(path));
                if (string.IsNullOrWhiteSpace(apiKey) && doc.RootElement.TryGetProperty("GeminiApiKey", out var k))
                    apiKey = k.GetString();
                if (doc.RootElement.TryGetProperty("GeminiModel", out var m) && !string.IsNullOrWhiteSpace(m.GetString()))
                    model = m.GetString()!;
                break;
            }
            catch
            {
                // Ignore malformed optional config file
            }
        }

        return (apiKey, model);
    }

    public void Dispose() => Context.Dispose();
}
