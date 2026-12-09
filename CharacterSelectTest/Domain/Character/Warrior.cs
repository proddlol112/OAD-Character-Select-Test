using CharacterSelectTest.Domain.Enum;

namespace CharacterSelectTest.Domain.Character;

/// <summary>Postać wojownika, której atak wykorzystuje siłę.</summary>
public sealed class Warrior : Entity.Character
{
    /// <summary>Tworzy wojownika o podanej nazwie.</summary>
    /// <param name="name">Nazwa postaci.</param>
    public Warrior(string name) : base(name, CharacterClass.Warrior)
    {
        Health = 120;
        Strength = 14;
        Intelligence = 6;
        Agility = 8;
    }

    /// <summary>Oblicza fizyczne obrażenia na podstawie siły.</summary>
    /// <returns>Dwukrotność siły wojownika.</returns>
    public override int Attack() => Strength * 2;
}
