namespace SR3Decker.Simulation.Combat;

/// <summary>
/// Live cybercombat state — mutable. The controller owns one of these per active combat.
/// Reset on <see cref="CybercombatController.EndCombat"/>.
/// </summary>
public sealed class CombatState
{
    public List<CombatParticipant> Participants { get; } = new();
    public int RoundNumber { get; set; } = 1;
    public CombatParticipant? CurrentActor { get; set; }
    public bool IsFinished { get; set; }

    public IEnumerable<CombatParticipant> ReadyThisPhase =>
        Participants.Where(p => p.InitiativeRemaining > 0 && !p.HasActedThisPhase);
}
