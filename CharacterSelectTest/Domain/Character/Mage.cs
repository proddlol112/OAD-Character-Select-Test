using CharacterSelectTest.Domain.Enum;

namespace CharacterSelectTest.Domain.Character;

/// <summary>Postać maga, która wykorzystuje inteligencję do wzmacniania ataku.</summary>
public sealed class Mage : Entity.Character
{
    /// <summary>Tworzy maga o podanej nazwie i ustalonych statystykach.</summary>
    /// <param name="name">Nazwa maga.</param>
    public Mage(string? name = null) : base(name, CharacterClass.Mage)
    { Health = 80; Strength = 4; Intelligence = 16; Agility = 10; }

    /// <summary>Oblicza atak maga na podstawie inteligencji.</summary>
    /// <returns>Inteligencja maga pomnożona przez dwa.</returns>
    public override int Attack() => Intelligence * 2;
}
