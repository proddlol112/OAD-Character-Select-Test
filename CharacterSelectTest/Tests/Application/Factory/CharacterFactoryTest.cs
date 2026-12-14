using CharacterSelectTest.Application.Factory;
using CharacterSelectTest.Domain.Character;
using CharacterSelectTest.Domain.Enum;

namespace CharacterSelectTest.Tests.Application.Factory;

/// <summary>Sprawdza tworzenie postaci przez fabrykę.</summary>
[TestClass]
public class CharacterFactoryTest
{
    /// <summary>Sprawdza, czy fabryka tworzy wybraną klasę z podaną nazwą.</summary>
    [TestMethod]
    [DataRow(CharacterClass.Warrior, typeof(Warrior))]
    [DataRow(CharacterClass.Mage, typeof(Mage))]
    [DataRow(CharacterClass.Rogue, typeof(Rogue))]
    public void Create_TworzyPostacWybranejKlasy(CharacterClass characterClass, Type expectedType)
    {
        var character = CharacterFactory.Create(characterClass, "Bohater");
        Assert.IsInstanceOfType(character, expectedType);
        Assert.AreEqual("Bohater", character.Name);
        Assert.AreEqual(characterClass, character.Class);
    }

    /// <summary>Sprawdza obsługę nieznanej klasy postaci.</summary>
    [TestMethod]
    public void Create_NieznanaKlasaZglaszaWyjatek()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => CharacterFactory.Create((CharacterClass)99));
    }
}

