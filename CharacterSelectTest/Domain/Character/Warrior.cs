using CharacterSelectTest.Domain.Enum;

namespace CharacterSelectTest.Domain.Character;

/// <summary>Wytrzymała postać walcząca siłą fizyczną.</summary>
public sealed class Warrior : Entity.Character
{
    /// <summary>Tworzy wojownika o podanej nazwie i ustalonych statystykach.</summary>
    /// <param name="name">Nazwa wojownika.</param>
    public Warrior(string? name = null) : base(name, CharacterClass.Warrior)
    { Health = 120; Strength = 14; Intelligence = 6; Agility = 8; }

    /// <summary>Oblicza atak wojownika na podstawie siły.</summary>
    /// <returns>Wartość siły wojownika.</returns>
    public override int Attack() => Strength;
}
