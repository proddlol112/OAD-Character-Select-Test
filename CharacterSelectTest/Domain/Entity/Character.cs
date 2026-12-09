using CharacterSelectTest.Domain.Enum;

namespace CharacterSelectTest.Domain.Entity;

/// <summary>Klasa bazowa opisująca wspólne cechy i zachowania postaci.</summary>
public abstract class Character
{
    /// <summary>Nazwa postaci; pusta wartość przyjmuje nazwę klasy.</summary>
    public string Name { get; set; }
    /// <summary>Klasa wybranej postaci.</summary>
    public CharacterClass Class { get; }
    /// <summary>Aktualne punkty życia postaci.</summary>
    public int Health { get; protected set; }
    /// <summary>Siła postaci.</summary>
    public int Strength { get; protected set; }
    /// <summary>Inteligencja postaci.</summary>
    public int Intelligence { get; protected set; }
    /// <summary>Zręczność postaci.</summary>
    public int Agility { get; protected set; }

    /// <summary>Tworzy postać o podanej nazwie i klasie.</summary>
    /// <param name="name">Nazwa postaci; pusta wartość użyje nazwy klasy.</param>
    /// <param name="class">Klasa postaci.</param>
    protected Character(string name, CharacterClass @class)
    {
        Name = string.IsNullOrWhiteSpace(name) ? @class.ToString() : name.Trim();
        Class = @class;
    }

    /// <summary>Zwraca obrażenia zadawane przez zwykły atak postaci.</summary>
    /// <returns>Liczba punktów obrażeń.</returns>
    public abstract int Attack();

    /// <summary>Zmniejsza punkty życia o podaną liczbę obrażeń.</summary>
    /// <param name="damage">Nieujemna liczba otrzymanych obrażeń.</param>
    /// <returns>Brak.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Gdy obrażenia są ujemne.</exception>
    public void TakeDamage(int damage)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(damage);
        Health = Math.Max(0, Health - damage);
    }

    /// <summary>Wyświetla nazwę, klasę i statystyki postaci w konsoli.</summary>
    /// <returns>Brak.</returns>
    public virtual void Describe()
    {
        Console.WriteLine($"[{Class}] {Name}");
        Console.WriteLine($"  HP: {Health}");
        Console.WriteLine($"  STR: {Strength}  INT: {Intelligence}  AGI: {Agility}");
    }
}
