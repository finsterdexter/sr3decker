using SR3Decker.Data.Grids;
using SR3Decker.Data.Hosts;
using SR3Decker.Data.Operations;
using SR3Decker.Data.Programs;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Dice;

namespace SR3Decker.Simulation.Operations;

/// <summary>
/// Everything an operation resolver needs to know to run. Built by the session service
/// from the current session + the user's requested inputs (pool spend, program choice, …).
/// </summary>
public sealed record OperationContext
{
    public required MatrixSession Session { get; init; }
    public required SystemOperationSpec Spec { get; init; }
    public required Host? Host { get; init; }
    public required IReadOnlyList<Program> ActiveUtilities { get; init; }
    public int HackingPoolSpend { get; init; }
    public Program? ChosenUtility { get; init; }

    /// <summary>
    /// Target host supplied by the caller when the operation must resolve against a host not yet
    /// in the session path. Takes precedence over <see cref="Host"/>.
    /// </summary>
    public Host? TargetHost { get; init; }

    /// <summary>
    /// Target grid supplied by the caller for grid-logon operations when the grid is not yet in
    /// the session path. Takes precedence over <see cref="Session.CurrentGrid"/>.
    /// </summary>
    public Grid? TargetGrid { get; init; }

    /// <summary>If the Dice Roll Dialog already resolved the Matrix Test, reuse it here rather than re-rolling.</summary>
    public RollResult? PrerolledMatrixRoll { get; init; }

    /// <summary>Opposing host System Test result from the dialog — reused to avoid a second roll.</summary>
    public RollResult? PrerolledSystemRoll { get; init; }

    public SubsystemRating? TargetSubsystem =>
        Spec.TargetSubsystem is { } sub
            ? (TargetHost?.Subsystems.FirstOrDefault(s => s.Subsystem == sub)
               ?? Host?.Subsystems.FirstOrDefault(s => s.Subsystem == sub))
            : null;
}
