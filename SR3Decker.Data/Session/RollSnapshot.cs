namespace SR3Decker.Data.Session;

/// <summary>
/// Immutable snapshot of one resolved SR3 dice roll — what the UI displays in the dice dialog
/// and appends to the log. Individual die values preserved so the "rule of sixes" explosion
/// chain can be rendered.
/// </summary>
public sealed record RollSnapshot
{
    public required string Label { get; init; }
    public required int TargetNumber { get; init; }
    public required IReadOnlyList<int> Dice { get; init; }
    public required int Successes { get; init; }
    public int Ones { get; init; }
    public int BaseDice { get; init; }
    public int PoolDice { get; init; }
    public bool IsOpposed { get; init; }
    public string? Note { get; init; }
}
