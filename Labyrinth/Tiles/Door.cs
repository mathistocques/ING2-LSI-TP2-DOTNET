using Labyrinth.Items;

namespace Labyrinth.Tiles
{
    /// <summary>
    /// A door tile in the labyrinth either locked with no key or opened with key (no "closed and unlocked" state).
    /// </summary>
    public class Door : Tile
    {
        public Door() =>
            LocalInventory.MoveItemFrom(new MyInventory(_key));

        public override bool IsTraversable => IsOpened;

        /// <summary>
        /// True if the door is opened, false if closed and locked.
        /// </summary>
        public bool IsOpened => !IsLocked;

        /// <summary>
        /// True if the door is locked, false if unlocked and opened.
        /// </summary>
        public bool IsLocked => !LocalInventory.HasItems; // A key in the door

        /// <summary>
        /// Opens the door with the provided key.
        /// </summary>
        /// <param name="keySource">Inventory containing the key to try.</param>
        /// <param name="nth">Index of the key to try in <paramref name="keySource"/> (the first item by default).</param>
        /// <returns>True if the key opens the door, false otherwise.</returns>
        /// <remarks>The key is removed from the inventory only if it opens the door, otherwise it is put back at the end.</remarks>
        /// <exception cref="InvalidOperationException">The door is already opened (check with <see cref="IsOpened"/>) or <paramref name="keySource"/> is empty.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="nth"/> is not a valid index in <paramref name="keySource"/>.</exception>
        public bool Open(Inventory keySource, int nth = 0)
        {
            if (IsOpened)
            {
                throw new InvalidOperationException("Door is already unlocked.");
            }
            LocalInventory.MoveItemFrom(keySource, nth);
            if (LocalInventory.Items.First() != _key)
            {
                keySource.MoveItemFrom(LocalInventory);
            }
            return IsOpened;
        }

        /// <summary>
        /// Lock the door and removes the key.
        /// </summary>
        /// <exception cref="InvalidOperationException">The door is already closed (check with <see cref="IsLocked"/>).</exception>
        public void LockAndTakeKey(Inventory whereKeyGoes)
        {
            if (IsLocked)
            {
                throw new InvalidOperationException("Door is already locked.");
            }
            whereKeyGoes.MoveItemFrom(LocalInventory);
        }

        private readonly Key _key = new Key();
    }
}