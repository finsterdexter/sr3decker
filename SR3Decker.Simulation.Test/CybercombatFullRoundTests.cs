using SR3Decker.Data.Hosts;
using SR3Decker.Data.Ic;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Combat;
using SR3Decker.Simulation.Dice;
using SR3Decker.Simulation.Ic;

namespace SR3Decker.Simulation.Test;

/// <summary>
/// Full-round determinism: "Probe IC vs. decker" runs an entire initiative round end-to-end under
/// a seeded RNG. Same seed, same outcome — re-running the scenario twice must produce identical
/// final state. Covers the plan's Phase 3 verification: "full combat round resolves deterministically
/// with seeded RNG."
/// </summary>
public sealed class CybercombatFullRoundTests
{
    [Fact]
    public void Probe_Ic_Versus_Decker_Full_Round_Is_Deterministic()
    {
        // Run the same scenario twice with the same seed; final state must match bit-for-bit.
        var snapshot1 = RunFullRound(seed: 1234);
        var snapshot2 = RunFullRound(seed: 1234);

        Assert.Equal(snapshot1.RoundNumber, snapshot2.RoundNumber);
        Assert.Equal(snapshot1.PersonaStun, snapshot2.PersonaStun);
        Assert.Equal(snapshot1.DeckPhysical, snapshot2.DeckPhysical);
        Assert.Equal(snapshot1.CurrentTally, snapshot2.CurrentTally);
        Assert.Equal(snapshot1.IcConditionMonitor, snapshot2.IcConditionMonitor);
        Assert.Equal(snapshot1.IcCrashed, snapshot2.IcCrashed);
        Assert.Equal(snapshot1.CombatPoolRemaining, snapshot2.CombatPoolRemaining);
        Assert.Equal(snapshot1.InitiativeOrderAtRound2,
                     snapshot2.InitiativeOrderAtRound2);
    }

    [Fact]
    public void Full_Round_Advances_Round_Counter_And_Preserves_Invariants()
    {
        var snapshot = RunFullRound(seed: 9);

        // Round counter incremented by EndRound.
        Assert.Equal(2, snapshot.RoundNumber);

        // Damage tracks should be non-negative and bounded by track size.
        Assert.InRange(snapshot.PersonaStun, 0, 10);
        Assert.InRange(snapshot.DeckPhysical, 0, 10);

        // Tally monotonically non-negative.
        Assert.True(snapshot.CurrentTally >= 0);

        // IC is either active with a condition monitor ≥ 0 or crashed.
        Assert.True(snapshot.IcConditionMonitor >= 0);

        // Seeded init order must contain the decker — initiative re-rolled at EndRound, so the
        // ordering is the *new* round's order.
        Assert.NotEmpty(snapshot.InitiativeOrderAtRound2);
        Assert.Contains(snapshot.InitiativeOrderAtRound2, e => e.StartsWith("Decker"));
    }

    // ----- Scenario runner -----

    private record RoundSnapshot(
        int RoundNumber,
        int PersonaStun,
        int DeckPhysical,
        int CurrentTally,
        int IcConditionMonitor,
        bool IcCrashed,
        int CombatPoolRemaining,
        IReadOnlyList<string> InitiativeOrderAtRound2);

    private static RoundSnapshot RunFullRound(int seed)
    {
        var dice = new DiceRoller(new SeededRandomProvider(seed));
        var behaviorTypes = typeof(IcBehaviorBase).Assembly.GetTypes()
            .Where(t => !t.IsAbstract && typeof(IcBehaviorBase).IsAssignableFrom(t))
            .ToList();
        var behaviors = behaviorTypes
            .Select(t => (IIcBehavior)t.GetConstructors().First().Invoke(new object?[] { dice }))
            .ToList();
        var runtime = new IcRuntime(behaviors);
        var controller = new CybercombatController(dice, runtime);

        var session = TestFixtures.BuildSession(TestFixtures.BuildHost(SystemColor.Orange, 7));
        var probe = TestFixtures.BuildIc(IcType.Probe, rating: 5);
        session.ActiveIc.Add(probe);

        controller.StartCombat(session);
        var safety = 0;

        // Drain every action-phase pass in this round, then end round to re-roll initiative.
        while (controller.State?.CurrentActor is { } actor && safety++ < 50)
        {
            if (actor.IsDecker)
            {
                controller.ResolveDeckerAttack(probe,
                    attackUtilityRating: 5,
                    combatPoolSpend: Math.Min(2, actor.CombatPoolRemaining));
            }
            else if (actor.Ic is { Crashed: false } ic)
            {
                controller.ResolveIcTurn(session, ic);
            }
            controller.AdvanceToNextActor();
        }

        controller.EndRound(session);

        var round2Order = controller.State?.Participants
            .OrderByDescending(p => p.InitiativeRolled)
            .Select(p => p.ToString() ?? "")
            .ToList()
            ?? new List<string>();

        return new RoundSnapshot(
            RoundNumber: controller.State?.RoundNumber ?? 0,
            PersonaStun: session.PersonaStun.BoxesFilled,
            DeckPhysical: session.DeckPhysical.BoxesFilled,
            CurrentTally: session.CurrentTally,
            IcConditionMonitor: probe.ConditionMonitor.BoxesFilled,
            IcCrashed: probe.Crashed,
            CombatPoolRemaining: session.CombatPoolRemaining,
            InitiativeOrderAtRound2: round2Order);
    }
}
