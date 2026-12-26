using AracKiralama.AI.Models;
using AracKiralama.Entities.Models;

namespace AracKiralama.AI.Services;

public interface IAIAsistanService
{
    bool YapilandirildiMi { get; }
    Task<string> AracOnerAsync(string musteriTalebi, List<Arac> musaitAraclar, CancellationToken cancellationToken = default);
    Task<string> FiloOzetiUretAsync(FiloOzetDto ozet, CancellationToken cancellationToken = default);
    Task<string> HasarNotuOzetleAsync(string hasarNotlari, CancellationToken cancellationToken = default);
}
