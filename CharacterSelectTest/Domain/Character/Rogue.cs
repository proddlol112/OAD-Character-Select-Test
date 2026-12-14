using CharacterSelectTest.Domain.Enum;

namespace CharacterSelectTest.Domain.Character;

/// <summary>Postać łotrzyka, która wykorzystuje zręczność do wzmacniania ataku.</summary>
public sealed class Rogue : Entity.Character
{
    /// <summary>Tworzy łotrzyka o podanej nazwie i ustalonych statystykach.</summary>
    /// <param name="name">Nazwa łotrzyka.</param>
    public Rogue(string? name = null) : base(name, CharacterClass.Rogue)
    { Health = 95; Strength = 9; Intelligence = 8; Agility = 15; }

    /// <summary>Oblicza atak łotrzyka na podstawie zręczności.</summary>
    /// <returns>Zręczność łotrzyka pomnożona przez dwa.</returns>
    public override int Attack() => Agility * 2;
}
