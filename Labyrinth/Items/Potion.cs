namespace Labyrinth.Items
{
    /// <summary>
    /// A collectable potion with a limited number of doses.
    /// </summary>
    public sealed class Potion : ICollectable
    {
        private int _doses;

        /// <summary>
        /// Creates a potion with at least one dose.
        /// </summary>
        /// <param name="kind">The effect of the potion.</param>
        /// <param name="power">The power of the effect, from 1 to 10 inclusive.</param>
        /// <param name="doses">The initial number of doses.</param>
        /// <exception cref="ArgumentOutOfRangeException">The kind is undefined, the power is outside the range, or the dose count is below one.</exception>
        public Potion(PotionKind kind, int power, int doses)
        {
            if (!Enum.IsDefined(kind))
            {
                throw new ArgumentOutOfRangeException(nameof(kind));
            }
            if (power is < 1 or > 10)
            {
                throw new ArgumentOutOfRangeException(nameof(power), "Potion power must be between 1 and 10.");
            }
            ArgumentOutOfRangeException.ThrowIfLessThan(doses, 1);

            Kind = kind;
            Power = power;
            _doses = doses;
        }

        /// <summary>Gets the effect of this potion.</summary>
        public PotionKind Kind { get; }

        /// <summary>Gets the power of the effect.</summary>
        public int Power { get; }

        /// <summary>Gets or sets the nonnegative number of remaining doses.</summary>
        /// <exception cref="ArgumentOutOfRangeException">The new dose count is negative.</exception>
        public int Doses
        {
            get => _doses;
            set
            {
                ArgumentOutOfRangeException.ThrowIfNegative(value);
                _doses = value;
            }
        }

        /// <summary>Gets whether this potion is poisonous.</summary>
        public bool IsHarmful => Kind == PotionKind.Poison;

        /// <summary>Consumes one dose of the potion.</summary>
        /// <exception cref="InvalidOperationException">The potion has no doses left.</exception>
        public void Drink()
        {
            if (Doses == 0)
            {
                throw new InvalidOperationException("The potion has no doses left.");
            }

            Doses--;
        }

        /// <inheritdoc />
        public override string ToString() => $"Potion {Kind} (puissance {Power}, doses restantes {Doses})";
    }
}
