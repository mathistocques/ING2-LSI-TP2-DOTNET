using System.Collections.Specialized;
using System.Diagnostics.CodeAnalysis;

namespace Labyrinth.Items
{
    /// <summary>
    /// Inventory of collectable items for rooms and players.
    /// </summary>
    /// <param name="item">Optional initial item in the inventory.</param>
    public abstract class Inventory(IEnumerable<ICollectable>? items = null)
    {
        /// <summary>
        /// True if the room has an item, false otherwise.
        /// </summary>
        public bool HasItems => _items.Count > 0;

        /// <summary>
        /// Gets the types of the items in the inventory (empty if there is none).
        /// </summary>
        public IEnumerable<Type> ItemTypes => _items.Select(item => item.GetType());

        /// <summary>
        /// Places an item in the inventory, removing it from another one.
        /// </summary>
        /// <param name="from">The inventory from which the item is taken. The item is removed from this inventory.</param>
        /// <exception cref="InvalidOperationException">Thrown if the room already contains an item (check with <see cref="HasItem"/>).</exception>
        public void MoveItemFrom(Inventory from, int nth = 0)
        { 
            if (HasItems)
            {
                throw new InvalidOperationException("The Inventory is empty");
            }
            if (!from.HasItems)
            {
                throw new InvalidOperationException("No item to take from the source inventory");
            }
            if (nth < 0 || nth >= from._items.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(nth));
            }
            _items?.Add(from._items.ElementAt(nth));
            from._items.RemoveAt(nth);
        }

        protected List<ICollectable> _items = items?.ToList() ?? [];
    }
}
