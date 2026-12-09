using Labyrinth.Items;

namespace LabyrinthTest;

public class TreasureTest
{
    [Test]
    public void ConstructorSetsTheTreasureProperties()
    {
        var treasure = new Treasure("Rubis", 250, TreasureRarity.Rare);

        using var all = Assert.EnterMultipleScope();
        Assert.That(treasure.Name, Is.EqualTo("Rubis"));
        Assert.That(treasure.Value, Is.EqualTo(250));
        Assert.That(treasure.Rarity, Is.EqualTo(TreasureRarity.Rare));
        Assert.That(treasure.ToString(), Is.EqualTo("Treasure Rubis (Rare, 250 or)"));
    }

    [TestCase("", 250)]
    [TestCase("Rubis", 0)]
    [TestCase("Rubis", -1)]
    public void ConstructorRejectsInvalidNameOrValue(string name, int value)
    {
        Assert.Throws<ArgumentException>(() => new Treasure(name, value, TreasureRarity.Rare));
    }
}
