namespace Labyrinth.Items
{
    /// <summary>
    /// A valuable item that can be collected in the labyrinth.
    /// </summary>
    public sealed class Treasure : ICollectable
    {
        /// <summary>
        /// Creates a treasure with a name, a value in gold and a rarity.
        /// </summary>
        /// <param name="name">The nonblank name of the treasure.</param>
        /// <param name="value">The strictly positive value in gold coins.</param>
        /// <param name="rarity">The rarity of the treasure.</param>
        /// <exception cref="ArgumentException">The name is blank or the value is not positive.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The rarity is undefined.</exception>
        public Treasure(string name, int value, TreasureRarity rarity)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            if (value <= 0)
            {
                throw new ArgumentException("The treasure value must be positive.", nameof(value));
            }
            if (!Enum.IsDefined(rarity))
            {
                throw new ArgumentOutOfRangeException(nameof(rarity));
            }

            Name = name;
            Value = value;
            Rarity = rarity;
        }

        /// <summary>Gets the name of the treasure.</summary>
        public string Name { get; }

        /// <summary>Gets the value in gold coins.</summary>
        public int Value { get; }

        /// <summary>Gets the rarity of the treasure.</summary>
        public TreasureRarity Rarity { get; }

        /// <inheritdoc />
        public override string ToString() => $"Treasure {Name} ({Rarity}, {Value} or)";
    }
}
