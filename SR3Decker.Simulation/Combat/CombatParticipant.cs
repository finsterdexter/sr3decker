using SR3Decker.Data.Ic;
using SR3Decker.Data.Session;

namespace SR3Decker.Simulation.Combat;

/// <summary>
/// One actor in the cybercombat sequence — either the decker or a live IC instance.
/// The Initiative field is the current-pass value; it decrements by 10 each action phase
/// (SR3 core p.103–104).
/// </summary>
public sealed class CombatParticipant
{
    public required string Name { get; init; }
    public required bool IsDecker { get; init; }
    public IcInstance? Ic { get; init; }
    public int InitiativeRolled { get; set; }
    public int InitiativeRemaining { get; set; }
    public int CombatPoolRemaining { get; set; }
    public bool HasActedThisPhase { get; set; }
    public RollSnapshot? InitiativeRollSnapshot { get; set; }

    public override string ToString() =>
        IsDecker ? $"Decker ({Name})" : $"{Ic?.Definition.DisplayName ?? Name} r{Ic?.Rating ?? 0}";
}
