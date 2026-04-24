using SR3Decker.Data.Frames;
using SR3Decker.Data.Worms;
using SR3Decker.Simulation.Dice;
using SR3Decker.Simulation.Frames;
using SR3Decker.Simulation.Worms;

namespace SR3Decker.Simulation.Test;

/// <summary>
/// Plan P7.2 — Frames / Agents runtime + Worms runtime. Uses seeded RNG for determinism.
/// </summary>
public sealed class FrameAndWormRuntimeTests
{
    private static DiceRoller Roller(int seed) =>
        new(new SeededRandomProvider(seed));

    [Fact]
    public void DumbFrame_Has_Zero_TaskingPool_While_Agent_Gets_DoubleRating()
    {
        var dumb = BuildFrame(FrameType.DumbFrame, rating: 5);
        var smart = BuildFrame(FrameType.SmartFrame, rating: 5);
        var agent = BuildFrame(FrameType.Agent, rating: 5);

        Assert.Equal(0, dumb.TaskingPool);
        Assert.Equal(5, smart.TaskingPool);
        Assert.Equal(10, agent.TaskingPool);
    }

    [Fact]
    public void FrameController_Crashes_Frame_When_CumulativeDamage_Reaches_Rating()
    {
        var controller = new FrameController(Roller(1));
        var frame = BuildFrame(FrameType.SmartFrame, rating: 4);

        Assert.False(controller.TakeDamage(frame, 2));
        Assert.False(frame.Crashed);
        Assert.True(controller.TakeDamage(frame, 2));
        Assert.True(frame.Crashed);
    }

    [Fact]
    public void FrameController_Refuses_To_Act_After_Crash()
    {
        var controller = new FrameController(Roller(2));
        var frame = BuildFrame(FrameType.Agent, rating: 5);
        controller.TakeDamage(frame, 5);

        var result = controller.RunTurn(frame, SessionFor(), objectiveTn: 4);

        Assert.False(result.Succeeded);
        Assert.Contains("crashed", result.Summary);
        Assert.Null(result.Roll);
    }

    [Fact]
    public void WormInfection_Maps_WormType_To_Effect()
    {
        Assert.Equal(WormEffect.ReduceHostSecurity, BuildInfection(WormType.Crashworm).CurrentEffect());
        Assert.Equal(WormEffect.CorruptFiles, BuildInfection(WormType.Dataworm).CurrentEffect());
        Assert.Equal(WormEffect.CorruptAndShutdown, BuildInfection(WormType.Deathworm).CurrentEffect());
        Assert.Equal(WormEffect.Replicate, BuildInfection(WormType.Ringworm).CurrentEffect());
        Assert.Equal(WormEffect.SpawnAgents, BuildInfection(WormType.Spawnworm).CurrentEffect());
        Assert.Equal(WormEffect.Exfiltrate, BuildInfection(WormType.Tapeworm).CurrentEffect());
    }

    [Fact]
    public void WormRunner_Advances_Days_And_Applies_Effect_On_Success()
    {
        var runner = new WormRunner(Roller(3));
        var infection = BuildInfection(WormType.Dataworm, rating: 6);

        var tick = runner.Tick(infection, hostSecurityRating: 4);

        Assert.Equal(1, infection.DaysSinceDeployment);
        Assert.NotNull(tick.Roll);
        Assert.InRange(tick.Successes, 0, 12);
    }

    [Fact]
    public void WormRunner_Reports_None_For_Eradicated_Worms()
    {
        var runner = new WormRunner(Roller(4));
        var infection = BuildInfection(WormType.Deathworm, rating: 5);
        infection.Eradicated = true;

        var tick = runner.Tick(infection, hostSecurityRating: 6);

        Assert.Equal(WormEffect.None, tick.Effect);
        Assert.Null(tick.Roll);
    }

    private static FrameInstance BuildFrame(FrameType type, int rating) => new()
    {
        Definition = new FrameDefinition
        {
            Id = 1, Type = type, DisplayName = $"{type} r{rating}", Rating = rating,
            SizeMp = rating * rating * 5,
        },
        PilotObjective = "Locate paydata",
    };

    private static WormInfection BuildInfection(WormType type, int rating = 5) => new()
    {
        Definition = new WormDefinition
        {
            Id = 1, Type = type, DisplayName = $"{type} r{rating}",
            Rating = rating, SizeMp = rating * rating * 3,
        },
        HostId = 99,
    };

    private static Data.Session.MatrixSession SessionFor() =>
        TestFixtures.BuildSession();
}
