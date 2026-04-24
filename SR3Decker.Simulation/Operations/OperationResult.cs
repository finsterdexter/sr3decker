using SR3Decker.Data.Session;
using SR3Decker.Simulation.Dice;
using SR3Decker.Simulation.Security;

namespace SR3Decker.Simulation.Operations;

/// <summary>Outcome of running one system operation — rolls, tally delta, any sheaf events.</summary>
public sealed record OperationResult
{
    public required bool Succeeded { get; init; }
    public required string Summary { get; init; }
    public RollResult? MatrixRoll { get; init; }
    public RollResult? SystemRoll { get; init; }
    public int TallyDelta { get; init; }
    public IReadOnlyList<SheafEvent> SheafEvents { get; init; } = Array.Empty<SheafEvent>();
    public LogLevel LogLevel { get; init; } = LogLevel.Info;
}
