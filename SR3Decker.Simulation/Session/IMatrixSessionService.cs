using SR3Decker.Data.Decker;
using SR3Decker.Data.Grids;
using SR3Decker.Data.Hosts;
using SR3Decker.Data.Ic;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Combat;
using SR3Decker.Simulation.Operations;

namespace SR3Decker.Simulation.Session;

/// <summary>
/// Facade over the live matrix session. Mutation methods raise <see cref="SessionChanged"/>;
/// UI view-models subscribe once and rebind their state on each notification.
/// </summary>
public interface IMatrixSessionService
{
    MatrixSession Session { get; }
    bool IsActive { get; }
    CybercombatController Combat { get; }
    event EventHandler? SessionChanged;

    void StartSession(Decker decker, Jackpoint jackpoint);
    void RestoreSession(MatrixSession snapshot);
    void TraverseGrid(Grid grid);
    void LogOntoHost(Host host);

    // Pool allocation affordances — exposed in the status bar.
    void RefreshHackingPool();
    void RefreshCombatPool();
    void RefreshKarmaPool();
    void LogOff(Host? exitHost = null);
    OperationResult ExecuteOperation(OperationRequest request);

    // GM tools
    void ReplaceCurrentHostSheaf(SecuritySheaf newSheaf);
    IcInstance InjectIc(IcType type, int rating);
    void AdjustTally(int delta);

    // Cybercombat
    CombatState StartCombat();
    IcActionResultBatch ResolveIcTurn();
    CombatAttackResult DeckerAttack(IcInstance target, int attackUtilityRating, int combatPoolSpend);
    CombatAttackResult DeckerDefend(int combatPoolSpend);
    CombatParticipant? AdvanceCombatActor();
    void EndCombatRound();

    /// <summary>Attack a spotted IC outside of turn-based cybercombat (single opposed roll).</summary>
    CombatAttackResult SurgicalAttack(IcInstance target, int attackUtilityRating, int combatPoolSpend);

    /// <summary>Acknowledge pending cybercombat, roll initiative, and return the combat state.</summary>
    CombatState AcknowledgeCybercombat();
}

/// <summary>Groups the IC action results from one round for easier UI display.</summary>
public sealed record IcActionResultBatch(IReadOnlyList<(IcInstance Ic, Ic.IcActionResult Result)> Results);
