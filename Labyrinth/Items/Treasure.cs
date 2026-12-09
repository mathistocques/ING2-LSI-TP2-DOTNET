namespace Labyrinth.Items
{
    /// <summary>
    /// Valuable item to collect in the labyrinth.
    /// </summary>
    public class Treasure : ICollectable
    {
        /// <summary>
        /// Creates a treasure.
        /// </summary>
        /// <param name="name">Name of the treasure (e.g. "Rubis", "Couronne").</param>
        /// <param name="value">Value in gold coins, strictly positive.</param>
        /// <param name="rarity">Rarity of the treasure.</param>
        /// <exception cref="ArgumentException"><paramref name="name"/> is empty or <paramref name="value"/> is negative or zero.</exception>
        public Treasure(string name, int value, TreasureRarity rarity)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("The name of a treasure cannot be empty.", nameof(name));
            }
            if (value <= 0)
            {
                throw new ArgumentException("The value of a treasure must be strictly positive.", nameof(value));
            }
            Name = name;
            Value = value;
            Rarity = rarity;
        }

        /// <summary>
        /// Name of the treasure.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Value of the treasure in gold coins (strictly positive).
        /// </summary>
        public int Value { get; }

        /// <summary>
        /// Rarity of the treasure.
        /// </summary>
        public TreasureRarity Rarity { get; }

        /// <inheritdoc/>
        public override string ToString() => $"Treasure {Name} ({Rarity}, {Value} or)";
    }
}
