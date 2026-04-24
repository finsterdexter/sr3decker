namespace SR3Decker.Simulation.Dice;

/// <summary>Thin wrapper over <see cref="Random.Shared"/> for production.</summary>
public sealed class DefaultRandomProvider : IRandomProvider
{
    public int Next(int minInclusive, int maxExclusive) => Random.Shared.Next(minInclusive, maxExclusive);
}
