using CharacterSelectTest.Application.Factory;
using CharacterSelectTest.Domain.Character;
using CharacterSelectTest.Domain.Enum;

namespace CharacterSelectTest.Tests.Application.Factory;

/// <summary>Testy tworzenia postaci przez fabrykę.</summary>
[TestClass]
public class CharacterFactoryTest
{
    /// <summary>Sprawdza, czy fabryka tworzy prawidłowy typ i zachowuje nazwę.</summary>
    /// <returns>Brak.</returns>
    [TestMethod]
    public void CreateReturnsSelectedCharacterAndName()
    {
        Assert.IsInstanceOfType<Warrior>(CharacterFactory.Create(CharacterClass.Warrior, "A"));
        Assert.IsInstanceOfType<Mage>(CharacterFactory.Create(CharacterClass.Mage, "B"));
        Assert.IsInstanceOfType<Rogue>(CharacterFactory.Create(CharacterClass.Rogue, "C"));
        Assert.AreEqual("A", CharacterFactory.Create(CharacterClass.Warrior, "A").Name);
    }

    /// <summary>Sprawdza domyślną nazwę, jeśli nie podano jej w fabryce.</summary>
    /// <returns>Brak.</returns>
    [TestMethod]
    public void CreateUsesClassNameWhenNameIsNull()
    {
        Assert.AreEqual("Mage", CharacterFactory.Create(CharacterClass.Mage, null).Name);
    }

    /// <summary>Sprawdza odrzucenie nieznanej wartości klasy.</summary>
    /// <returns>Brak.</returns>
    [TestMethod]
    public void CreateRejectsUnknownClass()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(
            () => CharacterFactory.Create((CharacterClass)99, "Unknown"));
    }
}
