using CharacterSelectTest.Domain.Enum;

namespace CharacterSelectTest.Domain.Entity;

/// <summary>Reprezentuje bazowe cechy i zachowanie każdej postaci w grze.</summary>
public abstract class Character
{
    /// <summary>Pobiera lub ustawia nazwę postaci.</summary>
    public string Name { get; set; }
    /// <summary>Pobiera klasę postaci.</summary>
    public CharacterClass Class { get; }
    /// <summary>Pobiera aktualną liczbę punktów życia.</summary>
    public int Health { get; protected set; }
    /// <summary>Pobiera siłę postaci.</summary>
    public int Strength { get; protected set; }
    /// <summary>Pobiera inteligencję postaci.</summary>
    public int Intelligence { get; protected set; }
    /// <summary>Pobiera zręczność postaci.</summary>
    public int Agility { get; protected set; }

    /// <summary>Tworzy postać o podanej nazwie i klasie.</summary>
    /// <param name="name">Nazwa postaci; pusta wartość oznacza nazwę klasy.</param>
    /// <param name="characterClass">Klasa tworzonej postaci.</param>
    protected Character(string? name, CharacterClass characterClass)
    {
        Name = string.IsNullOrWhiteSpace(name) ? GetPolishClassName(characterClass) : name.Trim();
        Class = characterClass;
    }

    /// <summary>Oblicza bazową siłę ataku postaci.</summary>
    /// <returns>Wartość ataku równą sile postaci.</returns>
    public virtual int Attack() => Strength;

    /// <summary>Zmniejsza punkty życia postaci o otrzymane obrażenia.</summary>
    /// <param name="damage">Nieujemna liczba otrzymanych obrażeń.</param>
    /// <exception cref="ArgumentOutOfRangeException">Wartość obrażeń jest ujemna.</exception>
    public void TakeDamage(int damage)
    {
        if (damage < 0) throw new ArgumentOutOfRangeException(nameof(damage), "Obrażenia nie mogą być ujemne.");
        Health = Math.Max(0, Health - damage);
    }

    private static string GetPolishClassName(CharacterClass characterClass) => characterClass switch
    {
        CharacterClass.Warrior => "Wojownik",
        CharacterClass.Mage => "Mag",
        CharacterClass.Rogue => "Łotrzyk",
        _ => characterClass.ToString()
    };

    /// <summary>Wypisuje po polsku nazwę, klasę i statystyki postaci.</summary>
    public virtual void Describe()
    {
        Console.WriteLine($"[{GetPolishClassName(Class)}] {Name}");
        Console.WriteLine($"  Punkty życia: {Health}");
        Console.WriteLine($"  Siła: {Strength}  Inteligencja: {Intelligence}  Zręczność: {Agility}");
    }
}

