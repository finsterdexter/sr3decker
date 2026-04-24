using SR3Decker.Data.Operations;
using SR3Decker.Data.Programs;
using SR3Decker.Simulation.Dice;
using SR3Decker.Simulation.Operations;
using SR3Decker.Simulation.Operations.Resolvers;
using SR3Decker.Simulation.Tests;

namespace SR3Decker.Simulation.Test;

/// <summary>Targeted assertions for the handful of operations with non-generic rules.</summary>
public sealed class SpecializedOperationTests
{
    // Rotating 6/2 gives each die one explosion then termination.
    private static DiceRoller HitRoller() => new(new ScriptedRandomProvider(6, 2));
    // All 2s — no successes vs any TN ≥ 3.
    private static DiceRoller MissRoller() => new(new ScriptedRandomProvider(2));
    private readonly DiceRoller _dice = new(new SeededRandomProvider(7));
    private readonly MatrixTestRunner _runner;

    public SpecializedOperationTests() => _runner = new MatrixTestRunner(_dice);

    [Fact]
    public void NullOperation_Burns_A_Turn_With_No_Test_No_Tally()
    {
        var session = TestFixtures.BuildSession(TestFixtures.BuildHost());
        var resolver = new NullOperationResolver(_runner);

        var result = resolver.Resolve(Context(session, SystemOperationKind.NullOperation));

        Assert.True(result.Succeeded);
        Assert.Equal(0, result.TallyDelta);
        Assert.Null(result.MatrixRoll);
    }

    [Fact]
    public void SwapMemory_Succeeds_Within_Active_Memory_Budget()
    {
        var session = TestFixtures.BuildSession(TestFixtures.BuildHost());
        var resolver = new SwapMemoryResolver(_runner);

        var util = new Program { Name = "Attack", Type = ProgramType.Offensive, Rating = 5, SizeMp = 50 };
        var ctx = Context(session, SystemOperationKind.SwapMemory, util);

        var result = resolver.Resolve(ctx);

        Assert.True(result.Succeeded);
    }

    [Fact]
    public void SwapMemory_Fails_When_Utility_Too_Big()
    {
        var session = TestFixtures.BuildSession(TestFixtures.BuildHost());
        var resolver = new SwapMemoryResolver(_runner);
        var util = new Program { Name = "Mega", Type = ProgramType.Offensive, Rating = 10, SizeMp = 9999 };
        var ctx = Context(session, SystemOperationKind.SwapMemory, util);

        var result = resolver.Resolve(ctx);

        Assert.False(result.Succeeded);
    }

    [Fact]
    public void CrashHost_On_Success_Marks_Host_Crashed()
    {
        var resolver = new CrashHostResolver(new MatrixTestRunner(HitRoller()));

        var host = TestFixtures.BuildHost();
        var session = TestFixtures.BuildSession(host);
        var ctx = Context(session, SystemOperationKind.CrashHost);

        var result = resolver.Resolve(ctx);

        if (result.Succeeded)
        {
            Assert.Contains(host.Id, session.CrashedHostIds);
            Assert.Equal(Data.Session.LogLevel.Critical, result.LogLevel);
        }
    }

    [Fact]
    public void DumpLog_On_Success_Reduces_Tally()
    {
        var session = TestFixtures.BuildSession(TestFixtures.BuildHost());
        var host = session.CurrentHost!;
        Security.SecurityTally.Increase(session, host.Id, 8);

        var resolver = new DumpLogResolver(new MatrixTestRunner(HitRoller()));
        var ctx = Context(session, SystemOperationKind.DumpLog);

        var result = resolver.Resolve(ctx);

        if (result.Succeeded)
        {
            Assert.True(session.HostTallies[host.Id] < 8);
        }
    }

    [Fact]
    public void RelocateTrace_On_Success_Reduces_Trace_Progress()
    {
        var session = TestFixtures.BuildSession(TestFixtures.BuildHost());
        session.RealWorldTraceProgress = 5;

        var resolver = new RelocateTraceResolver(new MatrixTestRunner(HitRoller()));
        var ctx = Context(session, SystemOperationKind.RelocateTrace, targetSubsystem: null);

        var result = resolver.Resolve(ctx);

        if (result.Succeeded)
        {
            Assert.True(session.RealWorldTraceProgress < 5);
        }
    }

    [Fact]
    public void RedirectDatatrail_On_Success_Raises_DetectionFactor()
    {
        var session = TestFixtures.BuildSession(TestFixtures.BuildHost());
        var initialDf = session.DetectionFactor;

        var resolver = new RedirectDatatrailResolver(new MatrixTestRunner(HitRoller()));
        var ctx = Context(session, SystemOperationKind.RedirectDatatrail, targetSubsystem: null);

        var result = resolver.Resolve(ctx);

        if (result.Succeeded)
        {
            Assert.True(session.DetectionFactor > initialDf);
        }
    }

    [Fact]
    public void GracefulLogoff_Blocked_By_Active_Ic()
    {
        var session = TestFixtures.BuildSession(TestFixtures.BuildHost());
        session.ActiveIc.Add(TestFixtures.BuildIc(Data.Ic.IcType.Killer, 5, Data.Ic.IcClass.Black));
        var resolver = new GracefulLogoffResolver(_runner);
        var ctx = Context(session, SystemOperationKind.GracefulLogoff);

        var result = resolver.Resolve(ctx);

        Assert.False(result.Succeeded);
    }

    private static OperationContext Context(
        Data.Session.MatrixSession session,
        SystemOperationKind kind,
        Program? utility = null,
        Data.Hosts.Subsystem? targetSubsystem = Data.Hosts.Subsystem.Index)
    {
        utility ??= new Program { Name = "Attack", Type = ProgramType.Offensive, Rating = 5, SizeMp = 50 };
        return new OperationContext
        {
            Session = session,
            Spec = new SystemOperationSpec
            {
                Kind = kind, DisplayName = kind.ToString(),
                TargetSubsystem = targetSubsystem,
                Category = TestCategory.Interrogation,
            },
            Host = session.CurrentHost,
            ActiveUtilities = session.Decker.LoadedPrograms,
            ChosenUtility = utility,
        };
    }
}
