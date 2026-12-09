using Labyrinth.Items;

namespace LabyrinthTest;

public class InventoryQueries
{
    private readonly Inventory _inventory = CreateInventory(
        new Treasure("Rubis", 180, TreasureRarity.Rare),
        new Treasure("Idole", 300, TreasureRarity.Legendary),
        new Treasure("Rubis", 40, TreasureRarity.Common),
        new Treasure("Couronne", 500, TreasureRarity.Legendary),
        new Treasure("Ambre", 100, TreasureRarity.Common),
        new Potion(PotionKind.Healing, 5, 2),
        new Potion(PotionKind.Strength, 8, 1),
        new Potion(PotionKind.Speed, 6, 3),
        new Potion(PotionKind.Poison, 9, 4),
        new Weapon("Dague", 16, 8, 1.2),
        new Weapon("Épée", 9, 0, 3.5),
        new Weapon("Masse", 16, 3, 5.0),
        new Key(),
        new Key());

    // Filtering

    [Test]
    public void OfTypeReturnsAllTreasures()
    {
        var treasures = _inventory.Items.OfType<Treasure>();

        Assert.That(treasures.Select(treasure => treasure.Value),
            Is.EqualTo(new[] { 180, 300, 40, 500, 100 }));
    }

    [Test]
    public void FiltersTreasuresWorthMoreThanOneHundredGold()
    {
        var treasures = _inventory.Items.OfType<Treasure>()
            .Where(treasure => treasure.Value > 100);

        Assert.That(treasures.Select(treasure => treasure.Value),
            Is.EquivalentTo(new[] { 180, 300, 500 }));
    }

    [Test]
    public void FiltersIntactWeaponsLighterThanFiveKilograms()
    {
        var weapons = _inventory.Items.OfType<Weapon>()
            .Where(weapon => !weapon.IsBroken && weapon.Weight < 5);

        Assert.That(weapons.Select(weapon => weapon.Name), Is.EqualTo(new[] { "Dague" }));
    }

    [Test]
    public void FiltersBeneficialPotionsWithAtLeastTwoDoses()
    {
        var potions = _inventory.Items.OfType<Potion>()
            .Where(potion => !potion.IsHarmful && potion.Doses >= 2);

        Assert.That(potions.Select(potion => potion.Kind),
            Is.EquivalentTo(new[] { PotionKind.Healing, PotionKind.Speed }));
    }

    // Projection

    [Test]
    public void ProjectsAllTreasureNames()
    {
        var names = _inventory.Items.OfType<Treasure>()
            .Select(treasure => treasure.Name)
            .ToList();

        Assert.That(names, Is.EqualTo(new[] { "Rubis", "Idole", "Rubis", "Couronne", "Ambre" }));
    }

    [Test]
    public void ProjectsLegendaryTreasureNamesAndValues()
    {
        var treasures = _inventory.Items.OfType<Treasure>()
            .Where(treasure => treasure.Rarity == TreasureRarity.Legendary)
            .Select(treasure => new { treasure.Name, treasure.Value })
            .ToList();

        Assert.That(treasures, Is.EqualTo(new[]
        {
            new { Name = "Idole", Value = 300 },
            new { Name = "Couronne", Value = 500 }
        }));
    }

    [Test]
    public void FlattensItemsFromSeveralInventories()
    {
        var key = new Key();
        var treasure = new Treasure("Ambre", 100, TreasureRarity.Common);
        var potion = new Potion(PotionKind.Healing, 5, 2);
        List<Inventory> inventories = [CreateInventory(key, treasure), CreateInventory(potion)];

        var items = inventories.SelectMany(inventory => inventory.Items).ToList();

        Assert.That(items, Is.EqualTo(new ICollectable[] { key, treasure, potion }));
    }

    [Test]
    public void ProjectsDistinctItemTypesAsNames()
    {
        var typeNames = _inventory.ItemTypes.Distinct()
            .Select(type => type.Name)
            .ToList();

        Assert.That(typeNames,
            Is.EquivalentTo(new[] { nameof(Treasure), nameof(Potion), nameof(Weapon), nameof(Key) }));
    }

    // Sorting

    [Test]
    public void OrdersTreasuresByDescendingValue()
    {
        var treasures = _inventory.Items.OfType<Treasure>()
            .OrderByDescending(treasure => treasure.Value);

        Assert.That(treasures.Select(treasure => treasure.Value),
            Is.EqualTo(new[] { 500, 300, 180, 100, 40 }));
    }

    [Test]
    public void OrdersTreasuresByRarityThenName()
    {
        var treasures = _inventory.Items.OfType<Treasure>()
            .OrderBy(treasure => treasure.Rarity)
            .ThenBy(treasure => treasure.Name);

        Assert.That(treasures.Select(treasure => (treasure.Rarity, treasure.Name)), Is.EqualTo(new[]
        {
            (TreasureRarity.Common, "Ambre"),
            (TreasureRarity.Common, "Rubis"),
            (TreasureRarity.Rare, "Rubis"),
            (TreasureRarity.Legendary, "Couronne"),
            (TreasureRarity.Legendary, "Idole")
        }));
    }

    [Test]
    public void OrdersWeaponsByDescendingDamageThenAscendingDurability()
    {
        var weapons = _inventory.Items.OfType<Weapon>()
            .OrderByDescending(weapon => weapon.Damage)
            .ThenBy(weapon => weapon.Durability);

        Assert.That(weapons.Select(weapon => weapon.Name),
            Is.EqualTo(new[] { "Masse", "Dague", "Épée" }));
    }

    [Test]
    public void TakesTheThreeMostValuableTreasures()
    {
        var treasures = _inventory.Items.OfType<Treasure>()
            .OrderByDescending(treasure => treasure.Value)
            .Take(3);

        Assert.That(treasures.Select(treasure => treasure.Value),
            Is.EqualTo(new[] { 500, 300, 180 }));
    }

    [Test]
    public void FindsTheSecondLightestWeapon()
    {
        var weapon = _inventory.Items.OfType<Weapon>()
            .OrderBy(item => item.Weight)
            .Skip(1)
            .First();

        Assert.That(weapon.Name, Is.EqualTo("Épée"));
    }

    // Aggregation

    [Test]
    public void CountsTreasuresPotionsAndWeapons()
    {
        var treasureCount = _inventory.Items.OfType<Treasure>().Count();
        var potionCount = _inventory.Items.OfType<Potion>().Count();
        var weaponCount = _inventory.Items.OfType<Weapon>().Count();

        Assert.That((treasureCount, potionCount, weaponCount), Is.EqualTo((5, 4, 3)));
    }

    [Test]
    public void SumsTheValueOfAllTreasures()
    {
        var total = _inventory.Items.OfType<Treasure>().Sum(treasure => treasure.Value);

        Assert.That(total, Is.EqualTo(1120));
    }

    [TestCase(true, 70.0)]
    [TestCase(false, null)]
    public void AveragesCommonTreasureValues(bool hasCommonTreasures, double? expected)
    {
        var inventory = hasCommonTreasures
            ? _inventory
            : CreateInventory(new Treasure("Idole", 300, TreasureRarity.Legendary));

        var average = inventory.Items.OfType<Treasure>()
            .Where(treasure => treasure.Rarity == TreasureRarity.Common)
            .Average(treasure => (double?)treasure.Value);

        Assert.That(average, Is.EqualTo(expected));
    }

    [Test]
    public void FindsTheHeaviestWeightAndTheLeastWornWeapon()
    {
        var weapons = _inventory.Items.OfType<Weapon>();

        var heaviestWeight = weapons.Max(weapon => weapon.Weight);
        var leastWornWeapon = weapons.MaxBy(weapon => weapon.Durability);

        using var all = Assert.EnterMultipleScope();
        Assert.That(heaviestWeight, Is.EqualTo(5.0));
        Assert.That(leastWornWeapon?.Name, Is.EqualTo("Dague"));
    }

    [Test]
    public void SumsTheDosesOfBeneficialPotions()
    {
        var doses = _inventory.Items.OfType<Potion>()
            .Where(potion => !potion.IsHarmful)
            .Sum(potion => potion.Doses);

        Assert.That(doses, Is.EqualTo(6));
    }

    [Test]
    public void AggregatesTreasureNamesIntoACommaSeparatedString()
    {
        var names = _inventory.Items.OfType<Treasure>()
            .Select(treasure => treasure.Name);

        var joinedNames = names.Aggregate(string.Empty,
            (text, name) => text.Length == 0 ? name : $"{text}, {name}");

        Assert.That(joinedNames, Is.EqualTo(string.Join(", ", names)));
    }

    // Grouping

    [Test]
    public void GroupsAndDisplaysTreasureCountsByRarity()
    {
        var counts = _inventory.Items.OfType<Treasure>()
            .GroupBy(treasure => treasure.Rarity)
            .Select(group => (Rarity: group.Key, Count: group.Count()))
            .ToList();

        foreach (var (rarity, count) in counts)
        {
            TestContext.Out.WriteLine($"{rarity} ({count})");
        }

        Assert.That(counts, Is.EquivalentTo(new[]
        {
            (TreasureRarity.Common, 2),
            (TreasureRarity.Rare, 1),
            (TreasureRarity.Legendary, 2)
        }));
    }

    [Test]
    public void FindsTheMaximumPotionPowerByKind()
    {
        var maxPowers = _inventory.Items.OfType<Potion>()
            .ToLookup(potion => potion.Kind)
            .Select(group => (Kind: group.Key, Power: group.Max(potion => potion.Power)));

        Assert.That(maxPowers, Is.EquivalentTo(new[]
        {
            (PotionKind.Healing, 5),
            (PotionKind.Strength, 8),
            (PotionKind.Speed, 6),
            (PotionKind.Poison, 9)
        }));
    }

    [Test]
    public void CreatesADictionaryOfItemCountsByType()
    {
        var counts = _inventory.Items.GroupBy(item => item.GetType())
            .ToDictionary(group => group.Key, group => group.Count());

        Assert.That(counts, Is.EqualTo(new Dictionary<Type, int>
        {
            [typeof(Treasure)] = 5,
            [typeof(Potion)] = 4,
            [typeof(Weapon)] = 3,
            [typeof(Key)] = 2
        }));
    }

    [Test]
    public void KeepsTreasureNamesThatAppearMoreThanOnce()
    {
        var duplicateNames = _inventory.Items.OfType<Treasure>()
            .GroupBy(treasure => treasure.Name)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key);

        Assert.That(duplicateNames, Is.EqualTo(new[] { "Rubis" }));
    }

    [Test]
    public void OrdersTreasureValueTotalsByDescendingValue()
    {
        var totals = _inventory.Items.OfType<Treasure>()
            .GroupBy(treasure => treasure.Rarity)
            .Select(group => (Rarity: group.Key, Value: group.Sum(treasure => treasure.Value)))
            .OrderByDescending(total => total.Value);

        Assert.That(totals, Is.EqualTo(new[]
        {
            (TreasureRarity.Legendary, 800),
            (TreasureRarity.Rare, 180),
            (TreasureRarity.Common, 140)
        }));
    }

    private static Inventory CreateInventory(params ICollectable[] items)
    {
        var inventory = new MyInventory();
        foreach (var item in items)
        {
            inventory.MoveItemFrom(new MyInventory(item));
        }
        return inventory;
    }
}
