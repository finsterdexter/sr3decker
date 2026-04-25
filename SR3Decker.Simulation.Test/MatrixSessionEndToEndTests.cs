using Microsoft.Extensions.DependencyInjection;
using SR3Decker.Data.Decker;
using SR3Decker.Data.Deck;
using SR3Decker.Data.Grids;
using SR3Decker.Data.Operations;
using SR3Decker.Data.Programs;
using SR3Decker.Database;
using SR3Decker.Database.Connection;
using SR3Decker.Database.Hosts;
using SR3Decker.Simulation.Dice;
using SR3Decker.Simulation.Session;

namespace SR3Decker.Simulation.Test;

/// <summary>
/// Exercises the full happy path: connect → grid → host → run a canned set of operations,
/// with seeded RNG so the outcome is deterministic.
/// </summary>
public sealed class MatrixSessionEndToEndTests : IDisposable
{
    private readonly string _sidecarPath;
    private readonly ServiceProvider _sp;

    public MatrixSessionEndToEndTests()
    {
        var baseDir = AppContext.BaseDirectory;
        _sidecarPath = Path.Combine(baseDir, $"sr3decker_e2e_{Guid.NewGuid():N}.db");

        var services = new ServiceCollection();
        services.Configure<DatabaseOptions>(o =>
        {
            o.Sr3GenDatabasePath = Path.Combine(baseDir, "data", "data_6d7b26801.db");
            o.Sr3DeckerDatabasePath = _sidecarPath;
        });
        services.AddSr3DeckerDatabase();
        services.AddSr3DeckerSimulation();

        // Swap the RNG for a seeded one so operation outcomes are deterministic.
        services.AddSingleton<IRandomProvider>(_ => new SeededRandomProvider(42));

        _sp = services.BuildServiceProvider();
    }

    [Fact]
    public void StartSession_Populates_Path_And_Detection_Factor()
    {
        var service = _sp.GetRequiredService<IMatrixSessionService>();

        service.StartSession(BuildDecker(), BuildJackpoint());

        Assert.Equal(2, service.Session.Path.Count);
        Assert.IsType<JackpointSegment>(service.Session.Path[0]);
        Assert.IsType<GridSegment>(service.Session.Path[1]);
        Assert.True(service.Session.DetectionFactor >= 2);
        Assert.Equal(service.Session.Decker.HackingPoolMax, service.Session.HackingPoolRemaining);
    }

    [Fact]
    public void LogOnToHost_Then_AnalyzeHost_Runs_Rolls_And_Logs()
    {
        var service = _sp.GetRequiredService<IMatrixSessionService>();
        var hosts = _sp.GetRequiredService<HostTemplateRepository>();
        var blueHost = hosts.All.First(t => t.Host.Color == Data.Hosts.SystemColor.Blue).Host;

        service.StartSession(BuildDecker(), BuildJackpoint());
        service.LogOntoHost(blueHost);

        var analyze = new Program
        {
            Id = 0, Name = "Analyze", Type = ProgramType.Operational,
            Rating = 5, SizeMp = 25,
        };
        var result = service.ExecuteOperation(new OperationRequest
        {
            Kind = SystemOperationKind.AnalyzeHost,
            Utility = analyze,
        });

        Assert.NotNull(result.MatrixRoll);
        Assert.NotNull(result.SystemRoll);
        Assert.NotEmpty(service.Session.Log);
    }

    [Fact]
    public void Running_Operations_Eventually_Trips_A_Sheaf_Step_On_RedHost()
    {
        var service = _sp.GetRequiredService<IMatrixSessionService>();
        var hosts = _sp.GetRequiredService<HostTemplateRepository>();
        var redHost = hosts.All.First(t => t.Host.Color == Data.Hosts.SystemColor.Red).Host;

        service.StartSession(BuildDecker(), BuildJackpoint());
        service.LogOntoHost(redHost);

        var browse = new Program
        {
            Id = 0, Name = "Browse", Type = ProgramType.Operational,
            Rating = 3, SizeMp = 9,
        };

        // Rating 3 vs a Red-11 subsystem — the host will accumulate tally fast.
        for (var i = 0; i < 10; i++)
        {
            service.ExecuteOperation(new OperationRequest
            {
                Kind = SystemOperationKind.LocateFile,
                Utility = browse,
            });
            if (service.Session.ActiveIc.Count > 0) break;
        }

        Assert.NotEmpty(service.Session.ActiveIc);
    }

    private static Decker BuildDecker() => new()
    {
        Name = "Test Decker",
        ComputerSkill = 6,
        Intelligence = 6,
        Reaction = 4,
        Willpower = 6,
        KarmaPoolMax = 1,
        CombatPoolMax = 5,
        Cyberdeck = new Cyberdeck
        {
            Id = 0,
            Name = "Test Deck",
            Mpcp = 8,
            Hardening = 4,
            ActiveMemory = 500,
            StorageMemory = 1000,
            IoSpeed = 240,
            ResponseIncrease = 1,
            PersonaBod = 6,
            PersonaEvasion = 6,
            PersonaMasking = 6,
            PersonaSensor = 6,
        },
    };

    private static Jackpoint BuildJackpoint() => new()
    {
        Id = 1,
        Name = "Datajack",
        Type = JackpointType.Datajack,
        Value = 4,
        Grid = new Grid
        {
            Id = 1,
            Name = "Seattle LTG",
            Scope = GridScope.Ltg,
            Color = Data.Hosts.SystemColor.Green,
            SecurityRating = 4,
        },
    };

    public void Dispose()
    {
        _sp.Dispose();
        if (File.Exists(_sidecarPath)) File.Delete(_sidecarPath);
    }
}
