namespace Labyrinth.Items
{
    /// <summary>
    /// Concrete inventory for collectable items.
    /// </summary>
    /// <param name="item">Optional initial item in the inventory.</param>
    public class MyInventory(ICollectable? item = null) : Inventory(item);
}
