using SR3Decker.Data.Session;

namespace SR3Decker.Simulation.Dice;

/// <summary>
/// Full result of a single SR3 test — the list of rolled dice plus aggregate counts.
/// UI consumes this to render the dice dialog and to write a <see cref="RollSnapshot"/>
/// into the session log.
/// </summary>
public sealed record RollResult
{
    public required IReadOnlyList<RolledDie> Dice { get; init; }
    public required int TargetNumber { get; init; }
    public int BaseDice { get; init; }
    public int PoolDice { get; init; }
    public string? Label { get; init; }

    public int Successes => Dice.Count(d => d.IsSuccess(TargetNumber));
    public int OnesOnInitialRoll => Dice.Count(d => d.ShowsOneOnInitialRoll);

    /// <summary>All dice rolled up a 1 on their initial face — a "Rule of One" critical failure.</summary>
    public bool IsCriticalFailure => Dice.Count > 0 && Dice.All(d => d.ShowsOneOnInitialRoll);

    public RollSnapshot ToSnapshot() => new()
    {
        Label = Label ?? "Roll",
        TargetNumber = TargetNumber,
        Dice = Dice.Select(d => d.FinalValue).ToList(),
        Successes = Successes,
        Ones = OnesOnInitialRoll,
        BaseDice = BaseDice,
        PoolDice = PoolDice,
    };
}
