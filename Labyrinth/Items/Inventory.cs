namespace Labyrinth.Items
{
    /// <summary>
    /// Inventory of collectable items for rooms and players.
    /// </summary>
    /// <param name="item">Optional initial item in the inventory.</param>
    public abstract class Inventory(ICollectable? item = null)
    {
        /// <summary>
        /// True if the inventory contains at least one item, false otherwise.
        /// </summary>
        public bool HasItems => _items.Count > 0;

        /// <summary>
        /// Gets the types of the items in the inventory (empty if there is none).
        /// </summary>
        public IEnumerable<Type> ItemTypes => _items.Select(item => item.GetType());

        /// <summary>
        /// Moves the nth item of another inventory into this one.
        /// </summary>
        /// <param name="from">The inventory from which the item is taken. The item is removed from <paramref name="from"/>.</param>
        /// <param name="nth">Index of the item to take in <paramref name="from"/> (the first one by default).</param>
        /// <exception cref="InvalidOperationException">Thrown if <paramref name="from"/> is empty (check with <see cref="HasItems"/>).</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="nth"/> is not a valid index in <paramref name="from"/>.</exception>
        public void MoveItemFrom(Inventory from, int nth = 0)
        {
            if (!from.HasItems)
            {
                throw new InvalidOperationException("No item to take from the source inventory");
            }
            if (nth < 0 || nth >= from._items.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(nth));
            }
            _items.Add(from._items.ElementAt(nth));
            from._items.RemoveAt(nth);
        }

        protected readonly List<ICollectable> _items = item is null ? [] : [item];
    }
}
