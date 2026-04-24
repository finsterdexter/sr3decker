using SR3Decker.Data.Session;
using SR3Decker.Simulation.Dice;

namespace SR3Decker.Simulation.Combat;

/// <summary>Outcome of one decker-side combat action (attack / defend / evade).</summary>
public sealed record CombatAttackResult
{
    public required string Summary { get; init; }
    public RollResult? AttackRoll { get; init; }
    public RollResult? DefenseRoll { get; init; }
    public int DamageDealt { get; init; }
    public LogLevel LogLevel { get; init; } = LogLevel.Info;
}
