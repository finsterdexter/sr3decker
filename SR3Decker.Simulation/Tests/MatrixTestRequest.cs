namespace SR3Decker.Simulation.Tests;

/// <summary>One SR3 Matrix Test — the decker's roll (program + pool) against a TN.</summary>
public sealed record MatrixTestRequest
{
    public required int ProgramRating { get; init; }
    public required int TargetNumber { get; init; }
    public int HackingPoolSpend { get; init; }
    public int ModifierDice { get; init; }
    public string? Label { get; init; }

    public int TotalDice => ProgramRating + HackingPoolSpend + ModifierDice;
}
