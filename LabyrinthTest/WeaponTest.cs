using Labyrinth.Items;

namespace LabyrinthTest;

public class WeaponTest
{
    [Test]
    public void ConstructorSetsTheWeaponProperties()
    {
        var weapon = new Weapon("Épée", 12, 3, 2.5);

        using var all = Assert.EnterMultipleScope();
        Assert.That(weapon.Name, Is.EqualTo("Épée"));
        Assert.That(weapon.Damage, Is.EqualTo(12));
        Assert.That(weapon.Durability, Is.EqualTo(3));
        Assert.That(weapon.Weight, Is.EqualTo(2.5));
        Assert.That(weapon.IsBroken, Is.False);
    }

    [Test]
    public void ConstructorRejectsAnEmptyName()
    {
        Assert.Throws<ArgumentException>(() => new Weapon("", 12, 3, 2.5));
    }

    [TestCase(-1, 3, 2.5)]
    [TestCase(12, -1, 2.5)]
    [TestCase(12, 3, -1.0)]
    public void ConstructorRejectsNegativeStatistics(int damage, int durability, double weight)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Weapon("Épée", damage, durability, weight));
    }

    [TestCase(2, 1, false)]
    [TestCase(1, 0, true)]
    public void UseReducesDurabilityByOne(int durability, int remaining, bool isBroken)
    {
        var weapon = new Weapon("Épée", 12, durability, 2.5);

        weapon.Use();

        using var all = Assert.EnterMultipleScope();
        Assert.That(weapon.Durability, Is.EqualTo(remaining));
        Assert.That(weapon.IsBroken, Is.EqualTo(isBroken));
    }

    [Test]
    public void UseThrowsWhenTheWeaponIsBroken()
    {
        var weapon = new Weapon("Épée", 12, 0, 2.5);

        Assert.Throws<InvalidOperationException>(weapon.Use);
    }
}
