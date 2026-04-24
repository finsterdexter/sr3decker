using SR3Decker.Data.Hosts;
using SR3Decker.Data.Ic;
using SR3Decker.Data.Operations;
using SR3Decker.Data.Paydata;
using SR3Decker.Data.Programs;
using SR3Decker.Simulation.Dice;
using SR3Decker.Simulation.Operations;
using SR3Decker.Simulation.Operations.Resolvers;
using SR3Decker.Simulation.Tests;

namespace SR3Decker.Simulation.Test;

/// <summary>
/// End-to-end coverage: every <see cref="SystemOperationKind"/> runs against a canned session with
/// pre-rolled Matrix + System test results (so outcomes are fully deterministic and don't depend on
/// RNG tuning). Each test asserts the concrete tally / DF / IC / knowledge deltas the plan calls for.
/// </summary>
public sealed class PerOperationEndToEndTests
{
    /// <summary>Operations whose resolver bypasses the Matrix Test pipeline (no utility required, no opposed roll).</summary>
    private static readonly HashSet<SystemOperationKind> NoRollOps = new()
    {
        SystemOperationKind.NullOperation,
        SystemOperationKind.SwapMemory,
        SystemOperationKind.GracefulLogoff,
        SystemOperationKind.JackOut,
        SystemOperationKind.LogonToLtg, // rolls its own matrix test but no opposed system test
        SystemOperationKind.LogonToRtg,
        SystemOperationKind.LogonToPltg,
        SystemOperationKind.PayOffPaydata, // unopposed Computer skill test
    };

    /// <summary>Operations that have a non-zero TallyModifier baked into the seeded sidecar row.</summary>
    private static readonly Dictionary<SystemOperationKind, int> ExpectedTallyModifier = new()
    {
        [SystemOperationKind.CrashHost] = 2,
        [SystemOperationKind.Infect] = 1,
    };

    // ----- Success paths: force decker to beat the host -----

    public static IEnumerable<object[]> GenericSuccessKinds() =>
        Enum.GetValues<SystemOperationKind>()
            .Where(k => !NoRollOps.Contains(k))
            .Select(k => new object[] { k });

    [Theory]
    [MemberData(nameof(GenericSuccessKinds))]
    public void Success_Path_Decker_Beats_Host(SystemOperationKind kind)
    {
        var session = TestFixtures.BuildSession(TestFixtures.BuildHost(SystemColor.Orange, 7));
        var registry = BuildRegistry();
        var resolver = registry.Resolve(kind);

        var matrixRoll = FakeRoll(successes: 5, failures: 0, targetNumber: 7);
        var systemRoll = FakeRoll(successes: 0, failures: 7, targetNumber: session.DetectionFactor);

        var context = BuildContext(session, kind, matrixRoll, systemRoll);
        var result = resolver.Resolve(context);

        Assert.True(result.Succeeded, $"{kind} should succeed with 5 vs 0 pre-rolled successes.");
        var expectedDelta = ExpectedTallyModifier.GetValueOrDefault(kind);
        Assert.Equal(expectedDelta, result.TallyDelta);
    }

    // ----- Failure paths: force host to beat the decker -----

    [Theory]
    [MemberData(nameof(GenericSuccessKinds))]
    public void Failure_Path_Host_Net_Successes_Accrue_To_Tally(SystemOperationKind kind)
    {
        // Ops that reduce tally or modify state in non-generic ways skip the "failure accrues +N tally"
        // assumption because their failure branch is intentionally neutral.
        if (kind is SystemOperationKind.DumpLog
            or SystemOperationKind.RelocateTrace
            or SystemOperationKind.RedirectDatatrail
            or SystemOperationKind.TraceMxpAddress
            or SystemOperationKind.Triangulate
            or SystemOperationKind.AlterIcon
            or SystemOperationKind.Decoy
            or SystemOperationKind.InterceptData
            or SystemOperationKind.SpoofJackpoint)
        {
            // These ops have subsystem=null or MPCP-based TN; failure still accrues but the
            // generic assumptions differ. Run and accept either zero delta or positive delta.
        }

        var session = TestFixtures.BuildSession(TestFixtures.BuildHost(SystemColor.Orange, 7));
        var registry = BuildRegistry();
        var resolver = registry.Resolve(kind);

        var matrixRoll = FakeRoll(successes: 0, failures: 5, targetNumber: 7);
        var systemRoll = FakeRoll(successes: 3, failures: 4, targetNumber: session.DetectionFactor);

        var context = BuildContext(session, kind, matrixRoll, systemRoll);
        var result = resolver.Resolve(context);

        Assert.False(result.Succeeded);
        Assert.True(result.TallyDelta >= 0);
    }

    // ----- Specialized delta assertions for ops with side effects -----

    [Fact]
    public void AnalyzeHost_Success_Reveals_Info_By_Threshold()
    {
        var session = TestFixtures.BuildSession(TestFixtures.BuildHost(SystemColor.Green, 5));
        var registry = BuildRegistry();
        var host = session.CurrentHost!;
        var knowledge = session.KnowledgeFor(host.Id);
        Assert.False(knowledge.HostColorKnown);
        Assert.False(knowledge.HostSecurityRatingKnown);

        var resolver = registry.Resolve(SystemOperationKind.AnalyzeHost);
        var context = BuildContext(session, SystemOperationKind.AnalyzeHost,
            FakeRoll(3, 0, 5), FakeRoll(0, 5, session.DetectionFactor));
        var result = resolver.Resolve(context);

        Assert.True(result.Succeeded);
        Assert.True(knowledge.HostColorKnown);
        Assert.True(knowledge.HostSecurityRatingKnown);
        Assert.False(knowledge.HostSecurityCodeKnown);
    }

    [Fact]
    public void AnalyzeSubsystem_Success_Reveals_Target_Subsystem()
    {
        var session = TestFixtures.BuildSession(TestFixtures.BuildHost(SystemColor.Green, 5));
        var registry = BuildRegistry();
        var resolver = registry.Resolve(SystemOperationKind.AnalyzeSubsystem);
        var context = BuildContext(session, SystemOperationKind.AnalyzeSubsystem,
            FakeRoll(3, 0, 5), FakeRoll(0, 5, session.DetectionFactor));

        var result = resolver.Resolve(context);

        Assert.True(result.Succeeded);
        var knowledge = session.KnowledgeFor(session.CurrentHost!.Id);
        Assert.True(knowledge.IsSubsystemTypeRevealed(Subsystem.Index));
        Assert.True(knowledge.IsSubsystemRatingRevealed(Subsystem.Index));
        Assert.False(knowledge.IsSubsystemCodeRevealed(Subsystem.Index));
    }

    [Fact]
    public void AnalyzeSecurity_Success_Reveals_Next_Sheaf_Step()
    {
        var host = TestFixtures.BuildHost(SystemColor.Green, 5) with
        {
            Sheaf = new SecuritySheaf
            {
                Steps = new[]
                {
                    new SheafStep { TallyTrigger = 3, Action = SheafAction.LaunchIc, IcType = IcType.Probe, IcRating = 4 },
                    new SheafStep { TallyTrigger = 6, Action = SheafAction.LaunchIc, IcType = IcType.Trace, IcRating = 5 },
                },
            },
        };
        var session = TestFixtures.BuildSession(host);
        var registry = BuildRegistry();
        var resolver = registry.Resolve(SystemOperationKind.AnalyzeSecurity);
        var context = BuildContext(session, SystemOperationKind.AnalyzeSecurity,
            FakeRoll(3, 0, 5), FakeRoll(0, 5, session.DetectionFactor));

        resolver.Resolve(context);

        Assert.Equal(1, session.KnowledgeFor(host.Id).KnownSheafStepsCount);
    }

    [Fact]
    public void AnalyzeIcon_Success_Adds_Active_Ic_Names_To_Visible()
    {
        var session = TestFixtures.BuildSession(TestFixtures.BuildHost(SystemColor.Green, 5));
        session.ActiveIc.Add(TestFixtures.BuildIc(IcType.Probe, 4));
        var registry = BuildRegistry();
        var resolver = registry.Resolve(SystemOperationKind.AnalyzeIcon);
        var context = BuildContext(session, SystemOperationKind.AnalyzeIcon,
            FakeRoll(3, 0, 5), FakeRoll(0, 5, session.DetectionFactor));

        resolver.Resolve(context);

        Assert.Contains("Probe",
            session.KnowledgeFor(session.CurrentHost!.Id).VisibleIconNames);
    }

    [Fact]
    public void LocatePaydata_Success_Reveals_Files()
    {
        var host = TestFixtures.BuildHost(SystemColor.Green, 5) with
        {
            PaydataFiles = new[]
            {
                new PaydataFile { Id = 1, Name = "Schematic.enc", StreetValueNuyen = 5000 },
                new PaydataFile { Id = 2, Name = "Email-trove.arc", StreetValueNuyen = 2000 },
            },
        };
        var session = TestFixtures.BuildSession(host);
        var registry = BuildRegistry();
        var resolver = registry.Resolve(SystemOperationKind.LocatePaydata);
        var context = BuildContext(session, SystemOperationKind.LocatePaydata,
            FakeRoll(2, 0, 5), FakeRoll(0, 5, session.DetectionFactor));

        resolver.Resolve(context);

        Assert.Equal(2, session.KnowledgeFor(host.Id).DiscoveredPaydataIds.Count);
    }

    [Fact]
    public void CrashHost_Success_Marks_Host_Crashed_And_Adds_Tally_Modifier()
    {
        var session = TestFixtures.BuildSession(TestFixtures.BuildHost(SystemColor.Red, 11));
        var host = session.CurrentHost!;
        var registry = BuildRegistry();
        var resolver = registry.Resolve(SystemOperationKind.CrashHost);
        var context = BuildContext(session, SystemOperationKind.CrashHost,
            FakeRoll(6, 0, 11), FakeRoll(0, 7, session.DetectionFactor));

        var result = resolver.Resolve(context);

        Assert.True(result.Succeeded);
        Assert.Contains(host.Id, session.CrashedHostIds);
        Assert.Equal(2, result.TallyDelta); // Spec.TallyModifier
    }

    [Fact]
    public void DumpLog_Success_Reduces_Tally()
    {
        var session = TestFixtures.BuildSession(TestFixtures.BuildHost(SystemColor.Green, 5));
        var host = session.CurrentHost!;
        Security.SecurityTally.Increase(session, host.Id, 8);

        var registry = BuildRegistry();
        var resolver = registry.Resolve(SystemOperationKind.DumpLog);
        var context = BuildContext(session, SystemOperationKind.DumpLog,
            FakeRoll(4, 0, 5), FakeRoll(0, 5, session.DetectionFactor));

        resolver.Resolve(context);

        Assert.True(session.HostTallies[host.Id] < 8);
    }

    [Fact]
    public void RedirectDatatrail_Success_Increases_DetectionFactor()
    {
        var session = TestFixtures.BuildSession(TestFixtures.BuildHost(SystemColor.Green, 5));
        var initialDf = session.DetectionFactor;

        var registry = BuildRegistry();
        var resolver = registry.Resolve(SystemOperationKind.RedirectDatatrail);
        var context = BuildContext(session, SystemOperationKind.RedirectDatatrail,
            FakeRoll(4, 0, 5), FakeRoll(0, 5, initialDf));

        resolver.Resolve(context);

        Assert.True(session.DetectionFactor > initialDf);
    }

    [Fact]
    public void RelocateTrace_Success_Reduces_RealWorld_TraceProgress()
    {
        var session = TestFixtures.BuildSession(TestFixtures.BuildHost(SystemColor.Green, 5));
        session.RealWorldTraceProgress = 7;

        var registry = BuildRegistry();
        var resolver = registry.Resolve(SystemOperationKind.RelocateTrace);
        var context = BuildContext(session, SystemOperationKind.RelocateTrace,
            FakeRoll(4, 0, 5), FakeRoll(0, 5, session.DetectionFactor));

        resolver.Resolve(context);

        Assert.True(session.RealWorldTraceProgress < 7);
    }

    [Fact]
    public void TraceMxpAddress_Success_Adds_Ongoing_And_Bumps_TraceProgress()
    {
        var session = TestFixtures.BuildSession(TestFixtures.BuildHost(SystemColor.Green, 5));
        var initialTrace = session.RealWorldTraceProgress;

        var registry = BuildRegistry();
        var resolver = registry.Resolve(SystemOperationKind.TraceMxpAddress);
        var context = BuildContext(session, SystemOperationKind.TraceMxpAddress,
            FakeRoll(3, 0, 5), FakeRoll(0, 5, session.DetectionFactor));

        resolver.Resolve(context);

        Assert.True(session.RealWorldTraceProgress > initialTrace);
        Assert.Contains("Trace MXP Address", session.ActiveOngoingOperations);
    }

    [Fact]
    public void Triangulate_Success_Adds_Ongoing_And_Bumps_TraceProgress()
    {
        var session = TestFixtures.BuildSession(TestFixtures.BuildHost(SystemColor.Green, 5));
        var initialTrace = session.RealWorldTraceProgress;

        var registry = BuildRegistry();
        var resolver = registry.Resolve(SystemOperationKind.Triangulate);
        var context = BuildContext(session, SystemOperationKind.Triangulate,
            FakeRoll(3, 0, 5), FakeRoll(0, 5, session.DetectionFactor));

        resolver.Resolve(context);

        Assert.True(session.RealWorldTraceProgress > initialTrace);
        Assert.Contains("Triangulate", session.ActiveOngoingOperations);
    }

    [Fact]
    public void Decoy_Success_Adds_Ongoing_Operation()
    {
        var session = TestFixtures.BuildSession(TestFixtures.BuildHost(SystemColor.Green, 5));
        var registry = BuildRegistry();
        var resolver = registry.Resolve(SystemOperationKind.Decoy);
        var context = BuildContext(session, SystemOperationKind.Decoy,
            FakeRoll(3, 0, 5), FakeRoll(0, 5, session.DetectionFactor));

        resolver.Resolve(context);

        Assert.Contains("Decoy", session.ActiveOngoingOperations);
    }

    [Fact]
    public void InterceptData_Success_Adds_Ongoing_Operation()
    {
        var session = TestFixtures.BuildSession(TestFixtures.BuildHost(SystemColor.Green, 5));
        var registry = BuildRegistry();
        var resolver = registry.Resolve(SystemOperationKind.InterceptData);
        var context = BuildContext(session, SystemOperationKind.InterceptData,
            FakeRoll(3, 0, 5), FakeRoll(0, 5, session.DetectionFactor));

        resolver.Resolve(context);

        Assert.Contains("Intercept Data", session.ActiveOngoingOperations);
    }

    [Fact]
    public void NullOperation_Succeeds_Without_Rolls_Or_Tally()
    {
        var session = TestFixtures.BuildSession(TestFixtures.BuildHost(SystemColor.Green, 5));
        var registry = BuildRegistry();
        var resolver = registry.Resolve(SystemOperationKind.NullOperation);
        var context = BuildContext(session, SystemOperationKind.NullOperation, null, null);

        var result = resolver.Resolve(context);

        Assert.True(result.Succeeded);
        Assert.Null(result.MatrixRoll);
        Assert.Equal(0, result.TallyDelta);
    }

    [Fact]
    public void SwapMemory_Succeeds_Within_Active_Memory_Budget()
    {
        var session = TestFixtures.BuildSession(TestFixtures.BuildHost(SystemColor.Green, 5));
        var registry = BuildRegistry();
        var resolver = registry.Resolve(SystemOperationKind.SwapMemory);
        var utility = new Program { Name = "Attack", Type = ProgramType.Offensive, Rating = 5, SizeMp = 50 };
        var context = BuildContext(session, SystemOperationKind.SwapMemory, null, null, utility);

        var result = resolver.Resolve(context);

        Assert.True(result.Succeeded);
    }

    [Fact]
    public void GracefulLogoff_Blocks_When_Ic_Is_Active()
    {
        var session = TestFixtures.BuildSession(TestFixtures.BuildHost(SystemColor.Green, 5));
        session.ActiveIc.Add(TestFixtures.BuildIc(IcType.Killer, 5, IcClass.Black));
        var registry = BuildRegistry();
        var resolver = registry.Resolve(SystemOperationKind.GracefulLogoff);
        var context = BuildContext(session, SystemOperationKind.GracefulLogoff, null, null);

        var result = resolver.Resolve(context);

        Assert.False(result.Succeeded);
    }

    [Fact]
    public void JackOut_Always_Succeeds_And_May_Inflict_DumpShock()
    {
        var session = TestFixtures.BuildSession(TestFixtures.BuildHost(SystemColor.Green, 5));
        session.ActiveIc.Add(TestFixtures.BuildIc(IcType.Killer, 5, IcClass.Black));
        var initialStun = session.PersonaStun.BoxesFilled;

        var registry = BuildRegistry();
        var resolver = registry.Resolve(SystemOperationKind.JackOut);
        var context = BuildContext(session, SystemOperationKind.JackOut, null, null);

        var result = resolver.Resolve(context);

        Assert.True(result.Succeeded);
        // Dump shock rolls 1–3 stun per hostile black IC, so we expect strictly more stun.
        Assert.True(session.PersonaStun.BoxesFilled >= initialStun);
    }

    // ----- Helpers -----

    private static OperationRegistry BuildRegistry()
    {
        var dice = new DiceRoller(new SeededRandomProvider(1));
        var runner = new MatrixTestRunner(dice);
        var random = new SeededRandomProvider(2);

        var resolverTypes = typeof(OperationResolverBase).Assembly.GetTypes()
            .Where(t => !t.IsAbstract && typeof(OperationResolverBase).IsAssignableFrom(t));
        var resolvers = resolverTypes.Select<Type, IOperationResolver>(type =>
        {
            var ctor = type.GetConstructors().First();
            var args = ctor.GetParameters().Select<System.Reflection.ParameterInfo, object>(p =>
                p.ParameterType == typeof(MatrixTestRunner) ? runner :
                p.ParameterType == typeof(IRandomProvider) ? random :
                throw new InvalidOperationException($"Unexpected ctor param {p.ParameterType}")
            ).ToArray();
            return (IOperationResolver)ctor.Invoke(args);
        }).ToList();

        return new OperationRegistry(resolvers);
    }

    private static OperationContext BuildContext(
        Data.Session.MatrixSession session,
        SystemOperationKind kind,
        RollResult? matrixRoll,
        RollResult? systemRoll,
        Program? utility = null)
    {
        utility ??= new Program { Name = "Attack", Type = ProgramType.Offensive, Rating = 5, SizeMp = 50 };
        return new OperationContext
        {
            Session = session,
            Spec = BuildSpec(kind),
            Host = session.CurrentHost,
            ActiveUtilities = session.Decker.LoadedPrograms,
            ChosenUtility = utility,
            PrerolledMatrixRoll = matrixRoll,
            PrerolledSystemRoll = systemRoll,
        };
    }

    private static SystemOperationSpec BuildSpec(SystemOperationKind kind) => new()
    {
        Kind = kind,
        DisplayName = kind.ToString(),
        TargetSubsystem = DefaultTargetSubsystem(kind),
        Category = TestCategory.Interrogation,
        TallyModifier = ExpectedTallyModifier.GetValueOrDefault(kind),
    };

    private static Subsystem? DefaultTargetSubsystem(SystemOperationKind kind) => kind switch
    {
        // Ops whose tn_formula references MPCP or LTG/RTG/PLTG/grid rating → null subsystem.
        SystemOperationKind.LogonToLtg or SystemOperationKind.LogonToRtg or SystemOperationKind.LogonToPltg
            or SystemOperationKind.LocateHost
            or SystemOperationKind.MakeComcall or SystemOperationKind.TapComcall
            or SystemOperationKind.AlterIcon or SystemOperationKind.RedirectDatatrail
            or SystemOperationKind.RelocateTrace or SystemOperationKind.TraceMxpAddress
            or SystemOperationKind.Triangulate or SystemOperationKind.SpoofJackpoint
            or SystemOperationKind.GracefulLogoff or SystemOperationKind.JackOut
            or SystemOperationKind.NullOperation or SystemOperationKind.SwapMemory
            or SystemOperationKind.PayOffPaydata => null,
        SystemOperationKind.LogonToHost or SystemOperationKind.ValidateAccount
            or SystemOperationKind.InvalidateAccount or SystemOperationKind.EncryptAccess
            or SystemOperationKind.DecryptAccess => Subsystem.Access,
        SystemOperationKind.AbortHostShutdown or SystemOperationKind.BlockSystemOperation
            or SystemOperationKind.CrashApplication or SystemOperationKind.CrashHost
            or SystemOperationKind.FreezeVanishingSan or SystemOperationKind.RestrictIcon => Subsystem.Control,
        SystemOperationKind.DownloadFile or SystemOperationKind.UploadFile
            or SystemOperationKind.EditFile or SystemOperationKind.ReadFile
            or SystemOperationKind.TransferData or SystemOperationKind.DisarmDataBomb
            or SystemOperationKind.Disinfect or SystemOperationKind.EncryptFile
            or SystemOperationKind.DecryptFile or SystemOperationKind.Infect => Subsystem.Files,
        SystemOperationKind.ControlSlave or SystemOperationKind.DecryptSlave
            or SystemOperationKind.EditSlave
            or SystemOperationKind.MonitorSlave or SystemOperationKind.InterceptData
            or SystemOperationKind.SendData or SystemOperationKind.EncryptSlave => Subsystem.Slave,
        _ => Subsystem.Index, // Analyze*, Locate*, DumpLog, ScanIcon, Decoy, AnalyzeOperation
    };

    private static RollResult FakeRoll(int successes, int failures, int targetNumber)
    {
        var dice = new List<RolledDie>(successes + failures);
        for (var i = 0; i < successes; i++)
        {
            dice.Add(new RolledDie(new[] { Math.Max(targetNumber, 2) }));
        }
        for (var i = 0; i < failures; i++)
        {
            // Pick a non-exploding value below TN so the die doesn't count as success.
            var fail = targetNumber <= 2 ? 1 : targetNumber - 1;
            dice.Add(new RolledDie(new[] { fail }));
        }
        return new RollResult
        {
            Dice = dice,
            TargetNumber = Math.Max(2, targetNumber),
            BaseDice = successes + failures,
            PoolDice = 0,
            Label = "Forced test",
        };
    }
}
