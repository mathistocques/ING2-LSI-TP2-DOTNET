namespace Labyrinth.Items
{
    /// <summary>
    /// Consumable item with various effects.
    /// </summary>
    public class Potion : ICollectable
    {
        /// <summary>
        /// Creates a potion.
        /// </summary>
        /// <param name="kind">Kind of effect of the potion.</param>
        /// <param name="power">Power of the potion, between 1 and 10.</param>
        /// <param name="doses">Initial number of doses, at least 1.</param>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="power"/> is not between 1 and 10, or <paramref name="doses"/> is lower than 1.</exception>
        public Potion(PotionKind kind, int power, int doses = 1)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(power, 1);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(power, 10);
            ArgumentOutOfRangeException.ThrowIfLessThan(doses, 1);
            Kind = kind;
            Power = power;
            Doses = doses;
        }

        /// <summary>
        /// Kind of effect of the potion.
        /// </summary>
        public PotionKind Kind { get; }

        /// <summary>
        /// Power of the potion, between 1 and 10.
        /// </summary>
        public int Power { get; }

        /// <summary>
        /// Number of remaining doses.
        /// </summary>
        public int Doses { get; set; }

        /// <summary>
        /// True if the potion is harmful (only for <see cref="PotionKind.Poison"/>), false otherwise.
        /// </summary>
        public bool IsHarmful => Kind == PotionKind.Poison;

        /// <summary>
        /// Consumes one dose of the potion.
        /// </summary>
        /// <exception cref="InvalidOperationException">No dose left (check with <see cref="Doses"/>).</exception>
        public void Drink()
        {
            if (Doses <= 0)
            {
                throw new InvalidOperationException("The potion has no dose left.");
            }
            Doses--;
        }

        /// <inheritdoc/>
        public override string ToString() => $"Potion {Kind} (puissance {Power}, {Doses} dose(s))";
    }
}
