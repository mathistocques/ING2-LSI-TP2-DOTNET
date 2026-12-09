using System.Globalization;

namespace Labyrinth.Items
{
    /// <summary>
    /// Offensive equipment, more or less worn.
    /// </summary>
    public class Weapon : ICollectable
    {
        /// <summary>
        /// Creates a weapon.
        /// </summary>
        /// <param name="name">Name of the weapon.</param>
        /// <param name="damage">Damage dealt by the weapon, strictly positive.</param>
        /// <param name="durability">Remaining durability, 0 for a broken weapon.</param>
        /// <param name="weight">Weight in kg, strictly positive.</param>
        /// <exception cref="ArgumentException"><paramref name="name"/> is empty.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="damage"/> or <paramref name="weight"/> is not strictly positive, or <paramref name="durability"/> is negative.</exception>
        public Weapon(string name, int damage, int durability, double weight)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("The name of a weapon cannot be empty.", nameof(name));
            }
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(damage);
            ArgumentOutOfRangeException.ThrowIfNegative(durability);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(weight);
            Name = name;
            Damage = damage;
            Durability = durability;
            Weight = weight;
        }

        /// <summary>
        /// Name of the weapon.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Damage dealt by the weapon.
        /// </summary>
        public int Damage { get; }

        /// <summary>
        /// Remaining durability of the weapon.
        /// </summary>
        public int Durability { get; private set; }

        /// <summary>
        /// Weight of the weapon in kg.
        /// </summary>
        public double Weight { get; }

        /// <summary>
        /// True if the weapon is broken (no durability left), false otherwise.
        /// </summary>
        public bool IsBroken => Durability == 0;

        /// <summary>
        /// Uses the weapon, reducing its durability by 1.
        /// </summary>
        /// <exception cref="InvalidOperationException">The weapon is broken (check with <see cref="IsBroken"/>).</exception>
        public void Use()
        {
            if (IsBroken)
            {
                throw new InvalidOperationException("The weapon is broken.");
            }
            Durability--;
        }

        /// <inheritdoc/>
        public override string ToString() =>
            string.Create(CultureInfo.InvariantCulture, $"Weapon {Name} ({Damage} dégâts, durabilité {Durability}, {Weight} kg)");
    }
}
