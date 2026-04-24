namespace SR3Decker.Simulation.Dice;

/// <summary>
/// Plays back a predefined sequence of raw die values (1–6) for tests that need exact outcomes.
/// The provider returns the sequenced value whenever the requested range is [1,7); otherwise
/// it falls through to modular arithmetic over the range.
/// </summary>
public sealed class ScriptedRandomProvider : IRandomProvider
{
    private readonly int[] _sequence;
    private int _cursor;

    public ScriptedRandomProvider(params int[] sequence)
    {
        if (sequence.Length == 0)
        {
            throw new ArgumentException("Sequence must be non-empty.", nameof(sequence));
        }
        _sequence = sequence;
    }

    public int Next(int minInclusive, int maxExclusive)
    {
        var next = _sequence[_cursor];
        _cursor = (_cursor + 1) % _sequence.Length;

        if (minInclusive == 1 && maxExclusive == 7)
        {
            return next;
        }

        var range = maxExclusive - minInclusive;
        return minInclusive + Math.Abs(next) % Math.Max(1, range);
    }
}
