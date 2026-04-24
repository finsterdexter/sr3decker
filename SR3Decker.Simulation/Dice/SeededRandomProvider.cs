namespace SR3Decker.Simulation.Dice;

/// <summary>Seeded <see cref="Random"/> wrapper for deterministic tests.</summary>
public sealed class SeededRandomProvider : IRandomProvider
{
    private readonly Random _random;

    public SeededRandomProvider(int seed) => _random = new Random(seed);

    public int Next(int minInclusive, int maxExclusive) => _random.Next(minInclusive, maxExclusive);
}
