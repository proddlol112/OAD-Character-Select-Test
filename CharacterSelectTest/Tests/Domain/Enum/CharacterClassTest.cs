using CharacterSelectTest.Domain.Enum;

namespace CharacterSelectTest.Tests.Domain.Enum;

/// <summary>Sprawdza listę klas postaci dostępnych w grze.</summary>
[TestClass]
public class CharacterClassTest
{
    /// <summary>Potwierdza, że enum zawiera wojownika, maga i łotrzyka.</summary>
    [TestMethod]
    public void Enum_ZawieraTrzyDostepneKlasyPostaci()
    {
        CollectionAssert.AreEqual(
            new[] { CharacterClass.Warrior, CharacterClass.Mage, CharacterClass.Rogue },
            System.Enum.GetValues<CharacterClass>());
    }
}
