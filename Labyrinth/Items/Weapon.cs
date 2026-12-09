namespace Labyrinth.Items
{
    /// <summary>
    /// A collectable weapon that loses durability with use.
    /// </summary>
    public sealed class Weapon : ICollectable
    {
        /// <summary>
        /// Creates a weapon. A weapon with zero durability starts broken.
        /// </summary>
        /// <param name="name">The nonblank name of the weapon.</param>
        /// <param name="damage">The nonnegative damage dealt by the weapon.</param>
        /// <param name="durability">The nonnegative initial durability.</param>
        /// <param name="weight">The finite, nonnegative weight in kilograms.</param>
        /// <exception cref="ArgumentException">The name is blank.</exception>
        /// <exception cref="ArgumentOutOfRangeException">A number is negative or the weight is not finite.</exception>
        public Weapon(string name, int damage, int durability, double weight)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            ArgumentOutOfRangeException.ThrowIfNegative(damage);
            ArgumentOutOfRangeException.ThrowIfNegative(durability);
            if (!double.IsFinite(weight) || weight < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(weight), "Weapon weight must be finite and nonnegative.");
            }

            Name = name;
            Damage = damage;
            Durability = durability;
            Weight = weight;
        }

        /// <summary>Gets the name of the weapon.</summary>
        public string Name { get; }

        /// <summary>Gets the damage dealt by the weapon.</summary>
        public int Damage { get; }

        /// <summary>Gets the remaining durability.</summary>
        public int Durability { get; private set; }

        /// <summary>Gets the weight in kilograms.</summary>
        public double Weight { get; }

        /// <summary>Gets whether this weapon has no durability left.</summary>
        public bool IsBroken => Durability == 0;

        /// <summary>Uses the weapon and reduces its durability by one.</summary>
        /// <exception cref="InvalidOperationException">The weapon is broken.</exception>
        public void Use()
        {
            if (IsBroken)
            {
                throw new InvalidOperationException("The weapon is broken.");
            }

            Durability--;
        }

        /// <inheritdoc />
        public override string ToString() => $"Weapon {Name} ({Damage} dégâts, durabilité {Durability}, {Weight} kg)";
    }
}
