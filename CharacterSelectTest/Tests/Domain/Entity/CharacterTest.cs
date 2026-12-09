using CharacterSelectTest.Domain.Character;

namespace CharacterSelectTest.Tests.Domain.Entity;

/// <summary>Testy wspólnych zachowań i statystyk postaci.</summary>
[TestClass]
public class CharacterTest
{
    /// <summary>Sprawdza podstawowe statystyki wszystkich klas postaci.</summary>
    /// <returns>Brak.</returns>
    [TestMethod]
    public void CharactersHaveExpectedBaseStatistics()
    {
        var warrior = new Warrior("Aragorn");
        var mage = new Mage("Gandalf");
        var rogue = new Rogue("Bilbo");

        Assert.AreEqual(120, warrior.Health);
        Assert.AreEqual(14, warrior.Strength);
        Assert.AreEqual(80, mage.Health);
        Assert.AreEqual(16, mage.Intelligence);
        Assert.AreEqual(95, rogue.Health);
        Assert.AreEqual(15, rogue.Agility);
    }

    /// <summary>Sprawdza, że atak wybiera statystykę właściwą dla klasy.</summary>
    /// <returns>Brak.</returns>
    [TestMethod]
    public void AttackUsesClassSpecificStatistic()
    {
        Assert.AreEqual(28, new Warrior("W").Attack());
        Assert.AreEqual(32, new Mage("M").Attack());
        Assert.AreEqual(30, new Rogue("R").Attack());
    }

    /// <summary>Sprawdza obniżenie zdrowia i ochronę przed wartością ujemną.</summary>
    /// <returns>Brak.</returns>
    [TestMethod]
    public void TakeDamageReducesHealthButNeverBelowZero()
    {
        var character = new Warrior("W");

        character.TakeDamage(30);
        Assert.AreEqual(90, character.Health);

        character.TakeDamage(500);
        Assert.AreEqual(0, character.Health);
    }

    /// <summary>Sprawdza odrzucenie ujemnych obrażeń.</summary>
    /// <returns>Brak.</returns>
    [TestMethod]
    public void TakeDamageRejectsNegativeDamage()
    {
        var character = new Mage("M");

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => character.TakeDamage(-1));
        Assert.AreEqual(80, character.Health);
    }

    /// <summary>Sprawdza, że brak nazwy zastępuje się nazwą klasy.</summary>
    /// <returns>Brak.</returns>
    [TestMethod]
    public void BlankNameFallsBackToClassName()
    {
        Assert.AreEqual("Mage", new Mage("  ").Name);
    }
}
