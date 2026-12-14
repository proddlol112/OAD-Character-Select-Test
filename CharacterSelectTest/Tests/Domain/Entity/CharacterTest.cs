using CharacterSelectTest.Domain.Character;
using CharacterSelectTest.Domain.Enum;

namespace CharacterSelectTest.Tests.Domain.Character;

/// <summary>Sprawdza nazwy, statystyki, ataki i obrażenia postaci.</summary>
[TestClass]
public class CharacterTest
{
    /// <summary>Sprawdza polską nazwę domyślną dla pustej nazwy postaci.</summary>
    [TestMethod]
    public void Konstruktor_UstawiaNazweDomyslnaDlaPustejNazwy()
    {
        var mage = new Mage("  ");
        Assert.AreEqual("Mag", mage.Name);
    }

    /// <summary>Sprawdza usuwanie białych znaków z nazwy postaci.</summary>
    [TestMethod]
    public void Konstruktor_PrzycinaBialeZnakiNazwy()
    {
        var mage = new Mage("  Gandalf  ");
        Assert.AreEqual("Gandalf", mage.Name);
    }

    /// <summary>Sprawdza statystyki początkowe każdej klasy.</summary>
    [TestMethod]
    [DataRow(typeof(Warrior), 120, 14)]
    [DataRow(typeof(Mage), 80, 4)]
    [DataRow(typeof(Rogue), 95, 9)]
    public void Postac_MaOczekiwaneStatystyki(Type type, int health, int strength)
    {
        var character = (global::CharacterSelectTest.Domain.Entity.Character)Activator.CreateInstance(type, "Test")!;
        Assert.AreEqual(health, character.Health);
        Assert.AreEqual(strength, character.Strength);
    }

    /// <summary>Sprawdza obliczanie ataku zgodnie z klasą postaci.</summary>
    [TestMethod]
    public void Atak_ZalezyOdKlasyPostaci()
    {
        Assert.AreEqual(14, new Warrior().Attack());
        Assert.AreEqual(32, new Mage().Attack());
        Assert.AreEqual(30, new Rogue().Attack());
    }

    /// <summary>Sprawdza zmniejszanie punktów życia i dolną granicę równą zero.</summary>
    [TestMethod]
    public void OtrzymanieObrazen_ZmniejszaPunktyZyciaDoZera()
    {
        var warrior = new Warrior();
        warrior.TakeDamage(30);
        Assert.AreEqual(90, warrior.Health);
        warrior.TakeDamage(500);
        Assert.AreEqual(0, warrior.Health);
    }

    /// <summary>Sprawdza odrzucanie ujemnych obrażeń.</summary>
    [TestMethod]
    public void OtrzymanieUjemnychObrazen_ZglaszaWyjatek()
    {
        var warrior = new Warrior();
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => warrior.TakeDamage(-1));
    }
}


