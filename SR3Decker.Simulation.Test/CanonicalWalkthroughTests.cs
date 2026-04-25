using Microsoft.Extensions.DependencyInjection;
using SR3Decker.Data.Decker;
using SR3Decker.Data.Deck;
using SR3Decker.Data.Grids;
using SR3Decker.Data.Hosts;
using SR3Decker.Data.Ic;
using SR3Decker.Data.Operations;
using SR3Decker.Data.Programs;
using SR3Decker.Data.Session;
using SR3Decker.Database;
using SR3Decker.Database.Connection;
using SR3Decker.Database.Hosts;
using SR3Decker.Simulation.Dice;
using SR3Decker.Simulation.Session;

namespace SR3Decker.Simulation.Test;

/// <summary>
/// Drives the service-facade through the two canonical manual walkthroughs called out in the plan
/// (P5.V1, P5.V2). No UI — we bind the ViewModel-layer flow programmatically to prove the
/// session state machine produces the right visible transitions a human user would see.
/// </summary>
public sealed class CanonicalWalkthroughTests : IDisposable
{
    private readonly string _sidecarPath;
    private readonly ServiceProvider _sp;

    public CanonicalWalkthroughTests()
    {
        var baseDir = AppContext.BaseDirectory;
        _sidecarPath = Path.Combine(baseDir, $"sr3decker_walkthrough_{Guid.NewGuid():N}.db");

        var services = new ServiceCollection();
        services.Configure<DatabaseOptions>(o =>
        {
            o.Sr3GenDatabasePath = Path.Combine(baseDir, "data", "data_6d7b26801.db");
            o.Sr3DeckerDatabasePath = _sidecarPath;
        });
        services.AddSr3DeckerDatabase();
        services.AddSr3DeckerSimulation();
        services.AddSingleton<IRandomProvider>(_ => new SeededRandomProvider(1337));
        _sp = services.BuildServiceProvider();
    }

    /// <summary>
    /// Plan P5.V1 — canonical low-risk walkthrough: Jack in → Blue-4 host → Analyze → Locate →
    /// Download → Graceful Logoff. Verifies every stage emits a log entry and that the path
    /// ends clean (exited).
    /// </summary>
    [Fact]
    public void BlueFour_Walkthrough_Connects_Analyzes_Locates_Downloads_And_GracefullyLogsOff()
    {
        var service = _sp.GetRequiredService<IMatrixSessionService>();
        var hosts = _sp.GetRequiredService<HostTemplateRepository>();
        var sessionChangedCount = 0;
        service.SessionChanged += (_, _) => sessionChangedCount++;

        var blueHost = hosts.All
            .Where(h => h.Host.Color == SystemColor.Blue)
            .OrderBy(h => h.Host.SecurityRating)
            .First().Host;

        // Jack in.
        service.StartSession(BuildDecker(), BuildJackpoint(SystemColor.Green, 4));
        Assert.Contains(service.Session.Path, s => s is JackpointSegment);
        Assert.Contains(service.Session.Path, s => s is GridSegment g && g.ExitedAt is null);

        // Log on.
        service.LogOntoHost(blueHost);
        Assert.NotNull(service.Session.CurrentHost);
        Assert.Equal(blueHost.Id, service.Session.CurrentHost!.Id);

        // Analyze Host.
        var analyze = Utility("Analyze", ProgramType.Operational, 5);
        var analyzeResult = service.ExecuteOperation(new OperationRequest
        {
            Kind = SystemOperationKind.AnalyzeHost,
            Utility = analyze,
        });
        Assert.NotNull(analyzeResult.MatrixRoll);
        Assert.NotNull(analyzeResult.SystemRoll);

        // Locate File.
        var browse = Utility("Browse", ProgramType.Operational, 4);
        var locateResult = service.ExecuteOperation(new OperationRequest
        {
            Kind = SystemOperationKind.LocateFile,
            Utility = browse,
        });
        Assert.NotNull(locateResult.MatrixRoll);

        // Download File.
        var downloadResult = service.ExecuteOperation(new OperationRequest
        {
            Kind = SystemOperationKind.DownloadFile,
            Utility = browse,
        });
        Assert.NotNull(downloadResult.MatrixRoll);

        // Graceful Logoff — with correct tally rules IC may have spawned.
        var logoff = service.ExecuteOperation(new OperationRequest
        {
            Kind = SystemOperationKind.GracefulLogoff,
            Utility = browse,
        });
        if (!logoff.Succeeded)
        {
            // IC is active — jack out instead.
            var jackOut = service.ExecuteOperation(new OperationRequest
            {
                Kind = SystemOperationKind.JackOut,
                Utility = browse,
            });
            Assert.True(jackOut.Succeeded, jackOut.Summary);
        }

        // Now formally log off the host (UI button Log Off).
        service.LogOff(blueHost);

        // Post-conditions: the host segment is closed (ExitedAt set) and the decker's path
        // still reflects the jackpoint + grid. Every stage produced at least one log entry.
        var hostSeg = service.Session.Path.OfType<HostSegment>().Single(s => s.Host.Id == blueHost.Id);
        Assert.NotNull(hostSeg.ExitedAt);
        Assert.True(service.Session.Log.Count >= 6, $"Expected ≥6 log entries, got {service.Session.Log.Count}");
        Assert.Contains(service.Session.Log, l => l.Message.Contains("Jacked in"));
        Assert.Contains(service.Session.Log, l => l.Message.Contains("Logged on"));
        Assert.Contains(service.Session.Log, l => l.Message.Contains("Logged off"));

        // UI "status bar" binding surface: every mutation raised SessionChanged at least once.
        Assert.True(sessionChangedCount >= 6);
    }

    /// <summary>
    /// Plan P5.V2 — high-risk walkthrough: Red-10 host, run operations until the sheaf triggers
    /// Killer IC (or another proactive Black IC). Verifies sheaf runner → IC injection → combat
    /// start chain fires.
    /// </summary>
    [Fact]
    public void RedHost_Sheaf_Triggers_Black_Ic_And_Starts_Combat()
    {
        var service = _sp.GetRequiredService<IMatrixSessionService>();
        var hosts = _sp.GetRequiredService<HostTemplateRepository>();

        // Pick the highest-rating Red host available.
        var redHost = hosts.All
            .Where(h => h.Host.Color == SystemColor.Red)
            .OrderByDescending(h => h.Host.SecurityRating)
            .First().Host;

        service.StartSession(BuildDecker(), BuildJackpoint(SystemColor.Red, 9));
        service.LogOntoHost(redHost);

        var browse = Utility("Browse", ProgramType.Operational, 3);

        for (var i = 0; i < 12 && service.Session.ActiveIc.Count == 0; i++)
        {
            service.ExecuteOperation(new OperationRequest
            {
                Kind = SystemOperationKind.LocateFile,
                Utility = browse,
            });
        }

        Assert.NotEmpty(service.Session.ActiveIc);
        Assert.True(service.Session.PendingCybercombat, "Expected pending cybercombat after proactive IC spots decker.");
        service.AcknowledgeCybercombat();
        Assert.NotNull(service.Combat.State);
        Assert.Contains(service.Session.Log, l => l.Message.Contains("Sheaf step triggered"));
        Assert.Contains(service.Session.Log, l => l.Message.Contains("Cybercombat engaged"));
    }

    private static Program Utility(string name, ProgramType type, int rating) => new()
    {
        Id = 0, Name = name, Type = type, Rating = rating, SizeMp = rating * 5,
    };

    private static Decker BuildDecker() => new()
    {
        Name = "Walkthrough Decker",
        ComputerSkill = 6,
        Intelligence = 6,
        Reaction = 4,
        Willpower = 6,
        KarmaPoolMax = 3,
        CombatPoolMax = 6,
        Cyberdeck = new Cyberdeck
        {
            Id = 0, Name = "Test Deck",
            Mpcp = 8, Hardening = 4,
            ActiveMemory = 500, StorageMemory = 1000, IoSpeed = 240, ResponseIncrease = 1,
            PersonaBod = 6, PersonaEvasion = 6, PersonaMasking = 6, PersonaSensor = 6,
        },
    };

    private static Jackpoint BuildJackpoint(SystemColor color, int rating) => new()
    {
        Id = 1, Name = "Datajack", Type = JackpointType.Datajack, Value = 4,
        Grid = new Grid
        {
            Id = 1, Name = "Entry LTG", Scope = GridScope.Ltg,
            Color = color, SecurityRating = rating,
        },
    };

    public void Dispose()
    {
        _sp.Dispose();
        if (File.Exists(_sidecarPath)) File.Delete(_sidecarPath);
    }
}
