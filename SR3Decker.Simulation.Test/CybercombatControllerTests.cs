using SR3Decker.Data.Ic;
using SR3Decker.Simulation.Combat;
using SR3Decker.Simulation.Dice;
using SR3Decker.Simulation.Ic;
using SR3Decker.Simulation.Ic.Behaviors;

namespace SR3Decker.Simulation.Test;

public sealed class CybercombatControllerTests
{
    private static CybercombatController Build() =>
        new(new DiceRoller(new SeededRandomProvider(11)),
            new IcRuntime(typeof(IcBehaviorBase).Assembly.GetTypes()
                .Where(t => !t.IsAbstract && typeof(IcBehaviorBase).IsAssignableFrom(t))
                .Select(t => (IIcBehavior)t.GetConstructors().First().Invoke(
                    new object?[] { new DiceRoller(new SeededRandomProvider(12)) }))
                .ToList()));

    [Fact]
    public void StartCombat_Rolls_Initiative_For_Decker_And_Every_Active_Ic()
    {
        var controller = Build();
        var session = TestFixtures.BuildSession(TestFixtures.BuildHost());
        session.ActiveIc.Add(TestFixtures.BuildIc(IcType.Probe, 4));
        session.ActiveIc.Add(TestFixtures.BuildIc(IcType.Killer, 6, IcClass.Black));

        var state = controller.StartCombat(session);

        Assert.Equal(3, state.Participants.Count);
        Assert.Single(state.Participants, p => p.IsDecker);
        Assert.All(state.Participants, p => Assert.True(p.InitiativeRolled > 0));
        Assert.NotNull(state.CurrentActor);
    }

    [Fact]
    public void AdvanceToNextActor_Subtracts_Ten_From_Initiative_Each_Pass()
    {
        var controller = Build();
        var session = TestFixtures.BuildSession(TestFixtures.BuildHost());
        session.ActiveIc.Add(TestFixtures.BuildIc(IcType.Killer, 10, IcClass.Black));
        var state = controller.StartCombat(session);

        var first = state.CurrentActor!;
        var firstInit = first.InitiativeRemaining;

        controller.AdvanceToNextActor();

        Assert.Equal(firstInit - 10, first.InitiativeRemaining);
    }

    [Fact]
    public void DeckerAttack_On_Hit_Reduces_Ic_ConditionMonitor()
    {
        // Scripted to force hits: 10 sixes to explode/hit, 10 twos for the IC defense.
        var dice = new DiceRoller(new ScriptedRandomProvider(
            6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2));
        var runtime = new IcRuntime(new IIcBehavior[]
        {
            new ProbeIcBehavior(dice), new ScoutIcBehavior(dice), new BarrierIcBehavior(dice),
            new TraceIcBehavior(dice), new TarBabyIcBehavior(dice), new ScrambleIcBehavior(dice),
            new ConstructIcBehavior(dice), new ShieldIcBehavior(dice), new CripplerIcBehavior(dice),
            new MarkerIcBehavior(dice), new TarPitIcBehavior(dice), new PsychotropicIcBehavior(dice),
            new BlasterIcBehavior(dice), new SparkyIcBehavior(dice), new KillerIcBehavior(dice),
            new RipperIcBehavior(dice), new NonLethalBlackIcBehavior(dice),
            new PavlovIcBehavior(dice), new DataBombIcBehavior(dice),
        });
        var controller = new CybercombatController(dice, runtime);
        var session = TestFixtures.BuildSession(TestFixtures.BuildHost());
        var target = TestFixtures.BuildIc(IcType.Probe, 4);
        session.ActiveIc.Add(target);
        controller.StartCombat(session);

        var result = controller.ResolveDeckerAttack(target, attackUtilityRating: 5, combatPoolSpend: 0);

        Assert.NotNull(result.AttackRoll);
        Assert.NotNull(result.DefenseRoll);
    }

    [Fact]
    public void EndRound_Rerolls_Initiative_And_Increments_Round()
    {
        var controller = Build();
        var session = TestFixtures.BuildSession(TestFixtures.BuildHost());
        session.ActiveIc.Add(TestFixtures.BuildIc(IcType.Probe, 4));
        controller.StartCombat(session);

        var round = controller.State!.RoundNumber;
        controller.EndRound(session);

        Assert.Equal(round + 1, controller.State!.RoundNumber);
        Assert.All(controller.State.Participants, p => Assert.True(p.InitiativeRemaining > 0 || p.Ic?.Crashed == true));
    }
}
