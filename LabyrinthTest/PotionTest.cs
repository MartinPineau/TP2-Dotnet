using Labyrinth.Items;

namespace LabyrinthTest;

public class PotionTest
{
    [TestCase(PotionKind.Healing, false)]
    [TestCase(PotionKind.Poison, true)]
    public void ConstructorSetsThePotionProperties(PotionKind kind, bool isHarmful)
    {
        var potion = new Potion(kind, 5, 2);

        using var all = Assert.EnterMultipleScope();
        Assert.That(potion.Kind, Is.EqualTo(kind));
        Assert.That(potion.Power, Is.EqualTo(5));
        Assert.That(potion.Doses, Is.EqualTo(2));
        Assert.That(potion.IsHarmful, Is.EqualTo(isHarmful));
    }

    [TestCase(0, 2)]
    [TestCase(11, 2)]
    [TestCase(5, 0)]
    public void ConstructorRejectsInvalidPowerOrDoseCount(int power, int doses)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Potion(PotionKind.Healing, power, doses));
    }

    [Test]
    public void DrinkConsumesOneDose()
    {
        var potion = new Potion(PotionKind.Healing, 5, 2);

        potion.Drink();

        Assert.That(potion.Doses, Is.EqualTo(1));
    }

    [Test]
    public void DrinkThrowsWhenThePotionIsEmpty()
    {
        var potion = new Potion(PotionKind.Healing, 5, 1) { Doses = 0 };

        Assert.Throws<InvalidOperationException>(potion.Drink);
    }
}
