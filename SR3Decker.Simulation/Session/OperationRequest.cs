using SR3Decker.Data.Grids;
using SR3Decker.Data.Hosts;
using SR3Decker.Data.Operations;
using SR3Decker.Data.Programs;
using SR3Decker.Simulation.Dice;

namespace SR3Decker.Simulation.Session;

/// <summary>User-facing intent to run an operation — fed into <see cref="IMatrixSessionService"/>.</summary>
public sealed record OperationRequest
{
    public required SystemOperationKind Kind { get; init; }
    public Program? Utility { get; init; }
    public int HackingPoolSpend { get; init; }
    public IReadOnlyList<Program> ActiveUtilities { get; init; } = Array.Empty<Program>();

    /// <summary>
    /// Optional target host for operations that need to resolve against a host not yet in the
    /// session path (e.g. <see cref="SystemOperationKind.LogonToHost"/> from the Connect tab).
    /// </summary>
    public Host? TargetHost { get; init; }

    /// <summary>
    /// Optional target grid for grid-logon operations (e.g. <see cref="SystemOperationKind.LogonToLtg"/>)
    /// when the grid is not yet in the session path.
    /// </summary>
    public Grid? TargetGrid { get; init; }

    /// <summary>
    /// Optional Matrix Test result rolled by the Dice Roll Dialog. If provided, the operation
    /// resolver reuses it instead of rolling fresh — the dialog becomes the canonical roll.
    /// </summary>
    public RollResult? PrerolledMatrixRoll { get; init; }

    /// <summary>Optional opposing System Test — pre-rolled by the dialog for the same reason.</summary>
    public RollResult? PrerolledSystemRoll { get; init; }

    /// <summary>
    /// True if the dice dialog burned a karma-pool point to re-roll 1s on the matrix test.
    /// The session service deducts 1 karma pool remaining when this is set.
    /// </summary>
    public bool KarmaRerolledOnes { get; init; }
}
