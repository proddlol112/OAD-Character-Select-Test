using CharacterSelectTest.Domain.Enum;

namespace CharacterSelectTest.Domain.Character;

/// <summary>Postać łotrzyka, którego atak wykorzystuje zręczność.</summary>
public sealed class Rogue : Entity.Character
{
    /// <summary>Tworzy łotrzyka o podanej nazwie.</summary>
    /// <param name="name">Nazwa postaci.</param>
    public Rogue(string name) : base(name, CharacterClass.Rogue)
    {
        Health = 95;
        Strength = 9;
        Intelligence = 8;
        Agility = 15;
    }

    /// <summary>Oblicza obrażenia łotrzyka na podstawie zręczności.</summary>
    /// <returns>Dwukrotność zręczności łotrzyka.</returns>
    public override int Attack() => Agility * 2;
}
