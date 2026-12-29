using System.Text;
using System.Text.Json;
using AracKiralama.AI.Models;
using AracKiralama.Entities.Models;

namespace AracKiralama.AI.Services;

/// <summary>
/// Google Gemini REST API üzerinden çalışan yapay zeka asistan servisi.
/// API anahtarı kesinlikle koda gömülmez; ortam değişkeni veya appsettings.json üzerinden verilir.
/// </summary>
public class GeminiAsistanService : IAIAsistanService
{
    private readonly HttpClient _httpClient;
    private readonly string? _apiKey;
    private readonly string _model;

    public bool YapilandirildiMi => !string.IsNullOrWhiteSpace(_apiKey);

    public GeminiAsistanService(string? apiKey = null, string model = "gemini-3.5-flash-lite", HttpClient? httpClient = null)
    {
        _apiKey = string.IsNullOrWhiteSpace(apiKey)
            ? Environment.GetEnvironmentVariable("GEMINI_API_KEY")
            : apiKey;
        _model = string.IsNullOrWhiteSpace(model) ? "gemini-3.5-flash-lite" : model;
        _httpClient = httpClient ?? new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
    }

    public async Task<string> AracOnerAsync(string musteriTalebi, List<Arac> musaitAraclar, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(musteriTalebi))
            return "Lütfen müşteri talebini kısaca yazın (örn. '4 kişilik aile, geniş bagaj, otomatik vites').";

        if (musaitAraclar.Count == 0)
            return "Şu anda müsait araç bulunmadığı için öneri üretilemedi.";

        var aracVerisi = musaitAraclar.Select(a => new
        {
            a.Plaka,
            Tip = a.AracTipiAdi,
            a.Marka,
            a.Model,
            a.Yil,
            Yakit = a.YakitTuru.ToString(),
            Vites = a.VitesTuru.ToString(),
            a.GunlukBazUcret,
            a.KoltukSayisi,
            a.BagajHacmiLt,
            Sube = a.Sube?.SubeAdi ?? "-"
        });

        var prompt = $"""
            Sen bir araç kiralama danışmanısın. Sadece aşağıdaki müsait araç listesinden seçim yaparak Türkçe ve kısa bir öneri sun.
            Müşteri talebi: "{musteriTalebi}"

            Müsait Araçlar (JSON):
            {JsonSerializer.Serialize(aracVerisi)}

            Yanıt formatı:
            - En uygun 1-2 araç (Plaka, Marka Model)
            - Kısa gerekçe (fiyat, bagaj, yakıt/vites uyumu)
            """;

        return await GenerateTextAsync(prompt, cancellationToken);
    }

    public async Task<string> FiloOzetiUretAsync(FiloOzetDto ozet, CancellationToken cancellationToken = default)
    {
        var prompt = $"""
            Sen bir filo yöneticisi asistanısın. Aşağıdaki özet verilere göre Türkçe, maddeli ve eyleme dönük kısa bir analiz yaz:
            {JsonSerializer.Serialize(ozet)}

            Öncelikli olarak: bakım yaklaşan araçlar, süresi yaklaşan belgeler ve gelir/bakım dengesi hakkında kısa tavsiyeler ver.
            """;

        return await GenerateTextAsync(prompt, cancellationToken);
    }

    public async Task<string> HasarNotuOzetleAsync(string hasarNotlari, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(hasarNotlari))
            return "Özetlenecek hasar veya teslim notu bulunmuyor.";

        var prompt = $"""
            Aşağıdaki araç teslim / hasar notlarını resmi bir rapor için en fazla 4 kısa madde halinde Türkçe özetle:
            "{hasarNotlari}"
            """;

        return await GenerateTextAsync(prompt, cancellationToken);
    }

    private async Task<string> GenerateTextAsync(string prompt, CancellationToken cancellationToken)
    {
        if (!YapilandirildiMi)
        {
            return "Gemini API anahtarı tanımlı değil. Lütfen 'GEMINI_API_KEY' ortam değişkenini veya appsettings.json içindeki 'GeminiApiKey' alanını ayarlayın.";
        }

        var endpoint = $"https://generativelanguage.googleapis.com/v1beta/models/{_model}:generateContent";
        var payload = new
        {
            contents = new[]
            {
                new
                {
                    parts = new[] { new { text = prompt } }
                }
            }
        };

        try
        {
            var json = JsonSerializer.Serialize(payload);
            using var request = new HttpRequestMessage(HttpMethod.Post, endpoint)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };
            request.Headers.Add("x-goog-api-key", _apiKey);
            using var response = await _httpClient.SendAsync(request, cancellationToken);
            var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                return $"Gemini API hatası ({(int)response.StatusCode}): İstek işlenemedi. API anahtarınızı ve bağlantınızı kontrol edin.";
            }

            using var doc = JsonDocument.Parse(responseBody);
            if (doc.RootElement.TryGetProperty("candidates", out var candidates) &&
                candidates.GetArrayLength() > 0)
            {
                var text = candidates[0]
                    .GetProperty("content")
                    .GetProperty("parts")[0]
                    .GetProperty("text")
                    .GetString();

                return string.IsNullOrWhiteSpace(text) ? "Modelden boş yanıt döndü." : text.Trim();
            }

            return "Model yanıtında beklenen metin alanı bulunamadı.";
        }
        catch (TaskCanceledException)
        {
            return "Yapay zeka servisi zaman aşımına uğradı. Lütfen tekrar deneyin.";
        }
        catch (HttpRequestException ex)
        {
            return $"İnternet bağlantısı veya API erişim hatası: {ex.Message}";
        }
        catch (Exception ex)
        {
            return $"Beklenmeyen yapay zeka hatası: {ex.Message}";
        }
    }
}
