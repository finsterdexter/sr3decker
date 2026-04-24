using SR3Decker.Data.Session;
using SR3Decker.Simulation.Dice;

namespace SR3Decker.Simulation.Ic;

/// <summary>Result of one IC's turn — what it did, and any damage dealt to the decker or deck.</summary>
public sealed record IcActionResult
{
    public required string Summary { get; init; }
    public RollResult? Roll { get; init; }
    public int StunDamageDealt { get; init; }
    public int DeckDamageDealt { get; init; }
    public int TallyDelta { get; init; }
    public LogLevel LogLevel { get; init; } = LogLevel.Info;
}
