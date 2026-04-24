namespace SR3Decker.Simulation.Dice;

/// <summary>Abstracts the RNG so tests can supply seeded or scripted sequences.</summary>
public interface IRandomProvider
{
    /// <summary>Returns an int in [minInclusive, maxExclusive). Same contract as <see cref="Random.Next(int,int)"/>.</summary>
    int Next(int minInclusive, int maxExclusive);
}
