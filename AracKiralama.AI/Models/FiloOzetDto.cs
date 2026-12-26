using AracKiralama.Entities.Enums;

namespace AracKiralama.AI.Models;

public class FiloOzetDto
{
    public int ToplamArac { get; set; }
    public Dictionary<AracDurumu, int> DurumDagilimi { get; set; } = new();
    public List<string> BakimYaklasanPlakalar { get; set; } = new();
    public List<string> BelgesiYaklasanUyarilar { get; set; } = new();
    public decimal ToplamKiraGeliri { get; set; }
    public decimal ToplamBakimMaliyeti { get; set; }
}
