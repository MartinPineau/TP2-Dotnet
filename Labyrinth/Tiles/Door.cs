using Labyrinth.Items;

namespace Labyrinth.Tiles
{
    /// <summary>
    /// A door tile in the labyrinth either locked with no key or opened with key (no "closed and unlocked" state).
    /// </summary>
    public class Door : Tile
    {
        public Door() =>
            _keyInventory = new MyInventory(_key);

        public override bool IsTraversable => IsOpened;

        /// <summary>
        /// True if the door is opened, false if closed and locked.
        /// </summary>
        public bool IsOpened => !IsLocked;

        /// <summary>
        /// True if the door is locked, false if unlocked and opened.
        /// </summary>
        public bool IsLocked => !_keyInventory.HasItems;

        /// <summary>
        /// Tries to open the door with the first item in the provided inventory.
        /// </summary>
        /// <param name="keySource">Inventory containing the item to try.</param>
        /// <returns>True if the first item is the matching key, false otherwise.</returns>
        /// <remarks>The matching key is removed from the source inventory and stays in the door.</remarks>
        /// <exception cref="InvalidOperationException">The door is already open or the source inventory is empty.</exception>
        public bool Open(Inventory keySource)
        {
            if (IsOpened)
            {
                throw new InvalidOperationException("Door is already unlocked.");
            }
            ArgumentNullException.ThrowIfNull(keySource);
            if (keySource.Items.First() != _key)
            {
                return false;
            }

            _keyInventory.MoveItemFrom(keySource);
            return true;
        }

        /// <summary>
        /// Locks the door and moves its key to the provided inventory.
        /// </summary>
        /// <param name="whereKeyGoes">Inventory that receives the key.</param>
        /// <exception cref="InvalidOperationException">The door is already closed (check with <see cref="IsLocked"/>).</exception>
        public void LockAndTakeKey(Inventory whereKeyGoes)
        {
            if (IsLocked)
            {
                throw new InvalidOperationException("Door is already locked.");
            }
            whereKeyGoes.MoveItemFrom(_keyInventory);
        }

        private readonly Key _key = new();
        private readonly Inventory _keyInventory;
    }
}