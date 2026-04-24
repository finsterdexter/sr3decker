namespace SR3Decker.Simulation.Tests;

/// <summary>
/// One SR3 System Test — the host's opposed roll against the decker's detection factor.
/// Net successes accrue to the host's security tally.
/// </summary>
public sealed record SystemTestRequest
{
    public required int HostSecurityRating { get; init; }
    public required int DeckerDetectionFactor { get; init; }
    public int ModifierDice { get; init; }
    public string? Label { get; init; }
}
