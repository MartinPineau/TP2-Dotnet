namespace Labyrinth.Items
{
    /// <summary>
    /// Inventory of collectable items for rooms and players.
    /// </summary>
    /// <param name="item">Optional initial item in the inventory.</param>
    public abstract class Inventory(ICollectable? item = null)
    {
        /// <summary>
        /// True if the inventory contains at least one item.
        /// </summary>
        public bool HasItems => _items.Count > 0;

        /// <summary>
        /// Enumerates the items in inventory order.
        /// </summary>
        public IEnumerable<ICollectable> Items
        {
            get
            {
                foreach (var item in _items)
                {
                    yield return item;
                }
            }
        }

        /// <summary>
        /// Enumerates the type of each item in inventory order.
        /// </summary>
        public IEnumerable<Type> ItemTypes => Items.Select(item => item.GetType());

        /// <summary>
        /// Removes a selected item from the source inventory and appends it to this inventory.
        /// Moving an item to its own inventory leaves the items in place.
        /// </summary>
        /// <param name="from">The inventory to take the item from.</param>
        /// <param name="nth">The zero-based index of the item to move.</param>
        /// <exception cref="InvalidOperationException">The source inventory is empty.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The index is outside the nonempty source inventory.</exception>
        public void MoveItemFrom(Inventory from, int nth = 0)
        {
            ArgumentNullException.ThrowIfNull(from);
            if (!from.HasItems)
            {
                throw new InvalidOperationException("No item to take from the source inventory.");
            }

            var item = from._items[nth];
            if (ReferenceEquals(this, from))
            {
                return;
            }

            _items.Add(item);
            from._items.RemoveAt(nth);
        }

        /// <summary>
        /// Appends all items from another inventory and empties the source.
        /// </summary>
        /// <param name="from">The inventory to take the items from.</param>
        internal void MoveAllItemsFrom(Inventory from)
        {
            if (ReferenceEquals(this, from))
            {
                return;
            }

            _items.AddRange(from._items);
            from._items.Clear();
        }

        private readonly List<ICollectable> _items = item is null ? [] : [item];
    }
}
