using SR3Decker.Simulation.Dice;

namespace SR3Decker.Avalonia.ViewModels.Dialogs;

/// <summary>
/// Inputs for the Dice Roll Dialog — constructed by the HostTab before executing an operation.
/// The dialog rolls both the decker's Matrix Test and the host's opposed System Test so the
/// player sees the full exchange, including the resulting tally delta.
/// </summary>
public sealed record DiceRollRequest
{
    public required string OperationLabel { get; init; }
    public required int BaseDice { get; init; }
    public required int TargetNumber { get; init; }
    public required int MaxPoolSpend { get; init; }
    public string? Description { get; init; }
    public int DefaultPoolSpend { get; init; }

    /// <summary>Host security rating — used to size the opposing System Test roll.</summary>
    public int HostSecurityRating { get; init; }
    /// <summary>Decker's current detection factor — the TN the host rolls against.</summary>
    public int DetectionFactor { get; init; } = 2;
    /// <summary>Flat tally bonus baked into the operation (e.g. Crash Host +2).</summary>
    public int TallyModifierFromOperation { get; init; }
}

/// <summary>User's chosen pre-roll settings + the resolved rolls — returned by the dialog.</summary>
public sealed record DiceRollOutcome
{
    public required bool Accepted { get; init; }
    public int PoolSpend { get; init; }
    public bool RerollOnes { get; init; }
    public RollResult? RolledResult { get; init; }
    public RollResult? OpposingSystemRoll { get; init; }
    public int TallyDelta { get; init; }
}
