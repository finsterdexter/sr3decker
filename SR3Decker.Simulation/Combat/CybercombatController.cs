using SR3Decker.Data.Ic;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Dice;
using SR3Decker.Simulation.Ic;

namespace SR3Decker.Simulation.Combat;

/// <summary>
/// SR3 cybercombat sequencer (core p.222–226). Drives initiative rolls, action-phase passes
/// (init - 10 per action until all ≤ 0), combat-pool allocation, attack / defend resolution,
/// and per-turn IC behavior dispatch. Facade for the MatrixSessionService.
/// </summary>
public sealed class CybercombatController
{
    private readonly DiceRoller _dice;
    private readonly IcRuntime _icRuntime;

    public CybercombatController(DiceRoller dice, IcRuntime icRuntime)
    {
        _dice = dice;
        _icRuntime = icRuntime;
    }

    public CombatState? State { get; private set; }

    /// <summary>Build participant list from the session and roll everybody's initiative.</summary>
    public CombatState StartCombat(MatrixSession session)
    {
        var state = new CombatState();

        var (deckerInit, deckerRoll) = RollDeckerInitiative(session);
        var deckerPool = session.CombatPoolRemaining;
        state.Participants.Add(new CombatParticipant
        {
            Name = session.Decker.Name,
            IsDecker = true,
            InitiativeRolled = deckerInit,
            InitiativeRemaining = deckerInit,
            CombatPoolRemaining = deckerPool,
            InitiativeRollSnapshot = deckerRoll.ToSnapshot(),
        });

        foreach (var ic in session.ActiveIc.Where(i => !i.Crashed))
        {
            var (init, icRoll) = RollIcInitiative(ic);
            state.Participants.Add(new CombatParticipant
            {
                Name = ic.Definition.DisplayName,
                IsDecker = false,
                Ic = ic,
                InitiativeRolled = init,
                InitiativeRemaining = init,
                CombatPoolRemaining = 0,
                InitiativeRollSnapshot = icRoll.ToSnapshot(),
            });
        }

        state.CurrentActor = PickNextActor(state);
        State = state;
        return state;
    }

    public CombatParticipant? AdvanceToNextActor()
    {
        if (State is null) return null;

        if (State.CurrentActor is { } prev)
        {
            prev.InitiativeRemaining -= 10;
            prev.HasActedThisPhase = true;
        }

        var next = PickNextActor(State);
        if (next is null)
        {
            // Phase boundary — reset HasActedThisPhase; then check if any init > 0 remains.
            foreach (var p in State.Participants) p.HasActedThisPhase = false;
            next = PickNextActor(State);
        }

        State.CurrentActor = next;
        return next;
    }

    /// <summary>Decker attacks a specific IC with a utility at a given rating.</summary>
    public CombatAttackResult ResolveDeckerAttack(
        IcInstance target,
        int attackUtilityRating,
        int combatPoolSpend)
    {
        EnsureDeckerActor();
        var spend = ClampPoolSpend(combatPoolSpend);

        var attackDice = attackUtilityRating + spend;
        var attackRoll = _dice.Roll(
            totalDiceCount: attackDice,
            targetNumber: Math.Max(2, target.Rating),
            baseDice: attackUtilityRating,
            poolDice: spend,
            label: $"Attack {target.Definition.DisplayName}");

        var defenseRoll = _dice.Roll(
            totalDiceCount: target.Rating,
            targetNumber: Math.Max(2, attackUtilityRating),
            baseDice: target.Rating,
            label: $"{target.Definition.DisplayName} resists");

        var damage = Math.Max(0, attackRoll.Successes - defenseRoll.Successes);
        if (damage > 0)
        {
            target.ConditionMonitor.BoxesFilled += damage;
            if (target.ConditionMonitor.IsIncapacitated) target.Crashed = true;
        }

        return new CombatAttackResult
        {
            Summary = damage > 0
                ? $"Decker hits {target.Definition.DisplayName} for {damage} — IC {(target.Crashed ? "CRASHED" : "damaged")}."
                : $"Decker attack fails ({attackRoll.Successes} vs {defenseRoll.Successes}).",
            AttackRoll = attackRoll,
            DefenseRoll = defenseRoll,
            DamageDealt = damage,
            LogLevel = damage > 0 ? (target.Crashed ? LogLevel.Critical : LogLevel.Success) : LogLevel.Failure,
        };
    }

    /// <summary>Decker spends combat pool on a full defense (Matrix core p.226).</summary>
    public CombatAttackResult ResolveDeckerDefend(int combatPoolSpend)
    {
        EnsureDeckerActor();
        var spend = ClampPoolSpend(combatPoolSpend);

        // Defending banks pool as temporary masking this round — model as DF boost.
        if (State is null) throw new InvalidOperationException("Combat not started.");
        State.CurrentActor!.CombatPoolRemaining = Math.Max(0, State.CurrentActor.CombatPoolRemaining - spend);

        return new CombatAttackResult
        {
            Summary = $"Decker focuses defenses — {spend} combat pool dice banked to resist incoming attacks.",
            DamageDealt = 0,
            LogLevel = LogLevel.Info,
        };
    }

    /// <summary>Runs one IC's turn via its registered behavior.</summary>
    public IcActionResult ResolveIcTurn(MatrixSession session, IcInstance ic) =>
        _icRuntime.ExecuteTurn(ic, session);

    /// <summary>Called when the host's sheaf resets or the decker logs off.</summary>
    public void EndCombat()
    {
        State = null;
    }

    /// <summary>Start of a new combat turn — re-roll initiative, refresh decker's combat pool.</summary>
    public void EndRound(MatrixSession session)
    {
        if (State is null) return;
        State.RoundNumber++;
        foreach (var p in State.Participants)
        {
            p.HasActedThisPhase = false;
            var (init, roll) = p.IsDecker ? RollDeckerInitiative(session) : RollIcInitiative(p.Ic!);
            p.InitiativeRolled = init;
            p.InitiativeRemaining = init;
            p.InitiativeRollSnapshot = roll.ToSnapshot();
            if (p.IsDecker)
            {
                p.CombatPoolRemaining = session.Decker.CombatPoolMax;
                session.CombatPoolRemaining = session.Decker.CombatPoolMax;
                session.HackingPoolRemaining = session.Decker.HackingPoolMax;
            }
        }
        State.Participants.RemoveAll(p => !p.IsDecker && (p.Ic?.Crashed ?? true));
        State.CurrentActor = PickNextActor(State);
        if (State.CurrentActor is null) State.IsFinished = true;
    }

    private CombatParticipant? PickNextActor(CombatState state)
    {
        return state.ReadyThisPhase
            .OrderByDescending(p => p.InitiativeRemaining)
            .ThenByDescending(p => p.IsDecker)
            .FirstOrDefault();
    }

    private (int Initiative, RollResult Roll) RollDeckerInitiative(MatrixSession session)
    {
        // SR3 core p.223: Matrix init = Reaction + (1 + Response Increase) d6.
        var dice = 1 + session.Decker.Cyberdeck.ResponseIncrease;
        var roll = _dice.Roll(
            totalDiceCount: dice,
            targetNumber: 2,
            baseDice: dice,
            label: "Decker initiative");
        // Sum the raw faces, not successes.
        return (session.Decker.Reaction + roll.Dice.Sum(d => d.FinalValue), roll);
    }

    private (int Initiative, RollResult Roll) RollIcInitiative(IcInstance ic)
    {
        // Gray/Black IC roll more initiative dice (core p.226).
        var dice = ic.Definition.Class switch
        {
            IcClass.Black => 3,
            IcClass.Gray => 2,
            _ => 1,
        };
        var roll = _dice.Roll(
            totalDiceCount: dice,
            targetNumber: 2,
            baseDice: dice,
            label: $"{ic.Definition.DisplayName} initiative");
        return (ic.Rating + roll.Dice.Sum(d => d.FinalValue), roll);
    }

    private void EnsureDeckerActor()
    {
        if (State?.CurrentActor is null || !State.CurrentActor.IsDecker)
        {
            throw new InvalidOperationException("It's not the decker's turn.");
        }
    }

    private int ClampPoolSpend(int requested)
    {
        if (State?.CurrentActor is null) return 0;
        return Math.Clamp(requested, 0, State.CurrentActor.CombatPoolRemaining);
    }
}
