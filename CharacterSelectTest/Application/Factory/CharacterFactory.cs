using CharacterSelectTest.Domain.Character;
using CharacterSelectTest.Domain.Enum;

namespace CharacterSelectTest.Application.Factory;

/// <summary>Tworzy postacie odpowiednie dla wybranej klasy.</summary>
public static class CharacterFactory
{
    /// <summary>Tworzy postać wybranej klasy z opcjonalną nazwą.</summary>
    /// <param name="characterClass">Klasa postaci do utworzenia.</param>
    /// <param name="name">Nazwa postaci; gdy jej brak, zostanie użyta nazwa klasy.</param>
    /// <returns>Nowa postać o statystykach przypisanych do wybranej klasy.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Klasa nie jest obsługiwana.</exception>
    public static Domain.Entity.Character Create(CharacterClass characterClass, string? name = null) => characterClass switch
    {
        CharacterClass.Warrior => new Warrior(name),
        CharacterClass.Mage => new Mage(name),
        CharacterClass.Rogue => new Rogue(name),
        _ => throw new ArgumentOutOfRangeException(nameof(characterClass), "Nieznana klasa postaci.")
    };
}
