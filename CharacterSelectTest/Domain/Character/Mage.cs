using CharacterSelectTest.Domain.Enum;

namespace CharacterSelectTest.Domain.Character;

/// <summary>Postać maga, której atak wykorzystuje inteligencję.</summary>
public sealed class Mage : Entity.Character
{
    /// <summary>Tworzy maga o podanej nazwie.</summary>
    /// <param name="name">Nazwa postaci.</param>
    public Mage(string name) : base(name, CharacterClass.Mage)
    {
        Health = 80;
        Strength = 4;
        Intelligence = 16;
        Agility = 10;
    }

    /// <summary>Oblicza magiczne obrażenia na podstawie inteligencji.</summary>
    /// <returns>Dwukrotność inteligencji maga.</returns>
    public override int Attack() => Intelligence * 2;
}
