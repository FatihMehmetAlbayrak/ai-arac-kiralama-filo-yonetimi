namespace AracKiralama.Entities.Models;

public class Sube
{
    public int Id { get; set; }

    private string _subeAdi = string.Empty;
    public string SubeAdi
    {
        get => _subeAdi;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Şube adı boş olamaz.");
            _subeAdi = value.Trim();
        }
    }

    public string Sehir { get; set; } = string.Empty;
    public string Telefon { get; set; } = string.Empty;

    public ICollection<Arac> Araclar { get; set; } = new List<Arac>();

    public override string ToString() => $"{SubeAdi} ({Sehir})";
}
