namespace AracKiralama.Entities.Exceptions;

public class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
    public DomainException(string message, Exception innerException) : base(message, innerException) { }
}

public class AracMusaitDegilException : DomainException
{
    public AracMusaitDegilException(string plaka, string mevcutDurum)
        : base($"'{plaka}' plakalı araç şu anda kiralanamaz. Mevcut durum: {mevcutDurum}.") { }
}

public class TarihCakismaException : DomainException
{
    public TarihCakismaException(string plaka, DateTime baslangic, DateTime bitis)
        : base($"'{plaka}' plakalı araç {baslangic:dd.MM.yyyy} - {bitis:dd.MM.yyyy} tarihleri arasında başka bir kiralama ile çakışıyor.") { }
}

public class GecersizIslemException : DomainException
{
    public GecersizIslemException(string message) : base(message) { }
}
