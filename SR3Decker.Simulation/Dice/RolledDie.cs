namespace SR3Decker.Simulation.Dice;

/// <summary>
/// One die from an SR3 roll — the <see cref="RawRolls"/> list captures every d6 that was rolled
/// in the rule-of-sixes chain, and <see cref="FinalValue"/> is their sum.
/// </summary>
public sealed record RolledDie(IReadOnlyList<int> RawRolls)
{
    public int FinalValue => RawRolls.Sum();

    public bool Exploded => RawRolls.Count > 1;

    public bool ShowsOneOnInitialRoll => RawRolls.Count > 0 && RawRolls[0] == 1;

    public bool IsSuccess(int targetNumber) => FinalValue >= targetNumber;
}
