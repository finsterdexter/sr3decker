using SR3Decker.Data.Decker;
using SR3Decker.Data.Deck;
using SR3Decker.Data.Hosts;
using SR3Decker.Data.Ic;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Security;

namespace SR3Decker.Simulation.Test;

public sealed class SecuritySheafRunnerTests
{
    [Fact]
    public void Crossing_A_Threshold_Triggers_Exactly_That_Step()
    {
        var host = BuildTestHost();
        var session = BuildTestSession();
        var runner = new SecuritySheafRunner();

        var events = runner.Evaluate(session, host, oldTally: 0, newTally: 4);

        Assert.Single(events);
        Assert.Equal(SheafAction.LaunchIc, events[0].Step.Action);
        Assert.Equal(IcType.Probe, events[0].Step.IcType);
        Assert.Single(session.ActiveIc);
        Assert.Equal(IcType.Probe, session.ActiveIc[0].Definition.Type);
    }

    [Fact]
    public void Jumping_Past_Multiple_Thresholds_Triggers_Each_In_Order()
    {
        var host = BuildTestHost();
        var session = BuildTestSession();
        var runner = new SecuritySheafRunner();

        var events = runner.Evaluate(session, host, oldTally: 0, newTally: 10);

        Assert.Equal(2, events.Count);
        Assert.Equal(3, events[0].Step.TallyTrigger);
        Assert.Equal(8, events[1].Step.TallyTrigger);
        Assert.Equal(2, session.ActiveIc.Count);
    }

    [Fact]
    public void Threshold_Not_Reached_Triggers_Nothing()
    {
        var host = BuildTestHost();
        var session = BuildTestSession();
        var runner = new SecuritySheafRunner();

        var events = runner.Evaluate(session, host, oldTally: 0, newTally: 2);

        Assert.Empty(events);
        Assert.Empty(session.ActiveIc);
    }

    private static Host BuildTestHost() => new()
    {
        Id = 1,
        Name = "Test Host",
        Color = SystemColor.Green,
        SecurityRating = 5,
        Sheaf = new SecuritySheaf
        {
            Steps = new[]
            {
                new SheafStep { TallyTrigger = 3, Action = SheafAction.LaunchIc, IcType = IcType.Probe, IcRating = 4 },
                new SheafStep { TallyTrigger = 8, Action = SheafAction.LaunchIc, IcType = IcType.Trace, IcRating = 5 },
                new SheafStep { TallyTrigger = 15, Action = SheafAction.ActiveAlert },
            },
        },
    };

    private static MatrixSession BuildTestSession() => new()
    {
        Decker = new Decker
        {
            Name = "Test",
            ComputerSkill = 5,
            Intelligence = 5,
            Reaction = 5,
            Willpower = 5,
            Cyberdeck = new Cyberdeck
            {
                Name = "Test Deck",
                Mpcp = 5,
                PersonaBod = 5, PersonaEvasion = 5, PersonaMasking = 5, PersonaSensor = 5,
            },
        },
    };
}
