using CharacterSelectTest.Domain.Character;
using CharacterSelectTest.Domain.Enum;

namespace CharacterSelectTest.Application.Factory;

/// <summary>Fabryka tworząca postać właściwego typu na podstawie wybranej klasy.</summary>
public static class CharacterFactory
{
    /// <summary>Tworzy postać wskazanej klasy.</summary>
    /// <param name="cls">Wybrana klasa postaci.</param>
    /// <param name="name">Opcjonalna nazwa postaci.</param>
    /// <returns>Obiekt konkretnej klasy postaci.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Gdy klasa nie jest obsługiwana.</exception>
    public static Domain.Entity.Character Create(CharacterClass cls, string? name)
    {
        return cls switch
        {
            CharacterClass.Warrior => new Warrior(name ?? "Warrior"),
            CharacterClass.Mage    => new Mage(name ?? "Mage"),
            CharacterClass.Rogue   => new Rogue(name ?? "Rogue"),
            _ => throw new ArgumentOutOfRangeException(nameof(cls), "Nieznana klasa postaci.")
        };
    }
}
