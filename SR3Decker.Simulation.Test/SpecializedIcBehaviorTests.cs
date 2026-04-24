using SR3Decker.Data.Ic;
using SR3Decker.Simulation.Dice;
using SR3Decker.Simulation.Ic.Behaviors;

namespace SR3Decker.Simulation.Test;

/// <summary>Verify distinct behaviors for the IC types the rulebook treats specially.</summary>
public sealed class SpecializedIcBehaviorTests
{
    private static DiceRoller HitRoller() =>
        new(new ScriptedRandomProvider(6, 6, 6, 6, 6, 6, 6, 6, 6, 6));

    [Fact]
    public void BlasterIc_Damages_Deck_Not_Persona()
    {
        var session = TestFixtures.BuildSession(TestFixtures.BuildHost());
        var ic = TestFixtures.BuildIc(IcType.Blaster, 5, IcClass.Black);

        var result = new BlasterIcBehavior(HitRoller()).ExecuteTurn(ic, session);

        Assert.True(result.DeckDamageDealt > 0);
        Assert.Equal(0, result.StunDamageDealt);
    }

    [Fact]
    public void KillerIc_Damages_Persona_Stun()
    {
        var session = TestFixtures.BuildSession(TestFixtures.BuildHost());
        var ic = TestFixtures.BuildIc(IcType.Killer, 5, IcClass.Black);

        var result = new KillerIcBehavior(HitRoller()).ExecuteTurn(ic, session);

        Assert.True(result.StunDamageDealt > 0);
        Assert.Equal(0, result.DeckDamageDealt);
    }

    [Fact]
    public void SparkyIc_Damages_Both()
    {
        var session = TestFixtures.BuildSession(TestFixtures.BuildHost());
        var ic = TestFixtures.BuildIc(IcType.Sparky, 5, IcClass.Black);

        var result = new SparkyIcBehavior(HitRoller()).ExecuteTurn(ic, session);

        Assert.True(result.DeckDamageDealt > 0);
        Assert.True(result.StunDamageDealt > 0);
    }

    [Fact]
    public void TarBabyIc_Drains_Hacking_Pool_On_Hit()
    {
        var session = TestFixtures.BuildSession(TestFixtures.BuildHost());
        session.HackingPoolRemaining = 10;
        var ic = TestFixtures.BuildIc(IcType.TarBaby, 5);

        var result = new TarBabyIcBehavior(HitRoller()).ExecuteTurn(ic, session);

        if (result.Roll?.Successes > 0)
        {
            Assert.True(session.HackingPoolRemaining < 10);
        }
    }

    [Fact]
    public void TraceIc_Pushes_Real_World_Trace_Progress()
    {
        var session = TestFixtures.BuildSession(TestFixtures.BuildHost());
        var ic = TestFixtures.BuildIc(IcType.Trace, 5);

        var result = new TraceIcBehavior(HitRoller()).ExecuteTurn(ic, session);

        if (result.Roll?.Successes > 0)
        {
            Assert.True(session.RealWorldTraceProgress > 0);
        }
    }

    [Fact]
    public void DataBombIc_Detonates_And_Crashes_Self()
    {
        var session = TestFixtures.BuildSession(TestFixtures.BuildHost());
        var ic = TestFixtures.BuildIc(IcType.DataBomb, 6, IcClass.Gray);

        var result = new DataBombIcBehavior(HitRoller()).ExecuteTurn(ic, session);

        Assert.True(ic.Crashed);
        Assert.True(result.DeckDamageDealt > 0);
    }

    [Fact]
    public void ShieldIc_Does_No_Damage_But_Buffs_Defenses()
    {
        var session = TestFixtures.BuildSession(TestFixtures.BuildHost());
        var ic = TestFixtures.BuildIc(IcType.ShieldIc, 5, IcClass.Gray);

        var result = new ShieldIcBehavior(HitRoller()).ExecuteTurn(ic, session);

        Assert.Equal(0, result.StunDamageDealt);
        Assert.Equal(0, result.DeckDamageDealt);
        Assert.Contains("Shield", session.ActiveOngoingOperations[0]);
    }
}
