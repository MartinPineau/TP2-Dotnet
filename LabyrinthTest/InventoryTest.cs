using Labyrinth.Items;

namespace LabyrinthTest;

public class InventoryTest
{
    [Test]
    public void MoveItemFromAppendsTheSelectedItemAndRemovesItFromTheSource()
    {
        var firstItem = new Key();
        var secondItem = new Key();
        var existingItem = new Key();
        var source = new MyInventory(firstItem);
        source.MoveItemFrom(new MyInventory(secondItem));
        var destination = new MyInventory(existingItem);

        destination.MoveItemFrom(source, nth: 1);

        using var all = Assert.EnterMultipleScope();
        Assert.That(source.Items, Is.EqualTo(new[] { firstItem }));
        Assert.That(destination.Items, Is.EqualTo(new[] { existingItem, secondItem }));
    }

    [Test]
    public void SwapItemsExchangesTheEntireContentsOfBothInventories()
    {
        var firstItem = new Key();
        var secondItem = new Key();
        var otherItem = new Key();
        var first = new MyInventory(firstItem);
        first.MoveItemFrom(new MyInventory(secondItem));
        var second = new MyInventory(otherItem);

        first.SwapItems(second);

        using var all = Assert.EnterMultipleScope();
        Assert.That(first.Items, Is.EqualTo(new[] { otherItem }));
        Assert.That(second.Items, Is.EqualTo(new[] { firstItem, secondItem }));
    }
}
