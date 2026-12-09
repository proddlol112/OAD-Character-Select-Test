using CharacterSelectTest.Domain.Enum;

namespace CharacterSelectTest.Tests.Domain.Enum;

/// <summary>Testy wartości i reprezentacji klas postaci.</summary>
[TestClass]
public class CharacterClassTest
{
    /// <summary>Sprawdza, że enum zawiera trzy obsługiwane klasy.</summary>
    /// <returns>Brak.</returns>
    [TestMethod]
    public void ContainsAllSupportedClasses()
    {
        CollectionAssert.AreEqual(
            new[] { CharacterClass.Warrior, CharacterClass.Mage, CharacterClass.Rogue },
            System.Enum.GetValues<CharacterClass>());
    }
}
