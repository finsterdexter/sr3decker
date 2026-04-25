using SR3Decker.Data.Decker;
using SR3Decker.Data.Deck;
using SR3Decker.Data.Grids;
using SR3Decker.Data.Hosts;
using SR3Decker.Data.Ic;
using SR3Decker.Data.Programs;
using SR3Decker.Data.Session;

namespace SR3Decker.Simulation.Test;

internal static class TestFixtures
{
    public static Decker BuildDecker() => new()
    {
        Name = "Test",
        ComputerSkill = 6,
        Intelligence = 6,
        Reaction = 4,
        Willpower = 6,
        KarmaPoolMax = 1,
        CombatPoolMax = 5,
        Cyberdeck = new Cyberdeck
        {
            Name = "Test Deck",
            Mpcp = 8,
            Hardening = 4,
            ActiveMemory = 500,
            StorageMemory = 1000,
            IoSpeed = 240,
            ResponseIncrease = 1,
            IccmBiofeedbackFilter = false,
            PersonaBod = 6, PersonaEvasion = 6, PersonaMasking = 6, PersonaSensor = 6,
        },
        LoadedPrograms = new List<Program>
        {
            new() { Name = "Attack", Type = ProgramType.Offensive, Rating = 5, SizeMp = 50 },
            new() { Name = "Browse", Type = ProgramType.Operational, Rating = 4, SizeMp = 16 },
        },
    };

    public static Host BuildHost(SystemColor color = SystemColor.Green, int rating = 5) => new()
    {
        Id = 42,
        Name = $"Test {color}-{rating}",
        Color = color,
        SecurityRating = rating,
        Subsystems = new[]
        {
            new SubsystemRating(Subsystem.Access, color, rating),
            new SubsystemRating(Subsystem.Control, color, rating),
            new SubsystemRating(Subsystem.Index, color, rating),
            new SubsystemRating(Subsystem.Files, color, rating),
            new SubsystemRating(Subsystem.Slave, color, rating),
        },
    };

    public static Grid BuildGrid() => new()
    {
        Id = 1, Name = "Test LTG",
        Scope = GridScope.Ltg,
        Color = SystemColor.Green,
        SecurityRating = 4,
    };

    public static MatrixSession BuildSession(Host? host = null)
    {
        var session = new MatrixSession
        {
            Decker = BuildDecker(),
            HackingPoolRemaining = 12,
            CombatPoolRemaining = 5,
            DetectionFactor = 4,
        };
        session.Path.Add(new JackpointSegment(new Jackpoint
        {
            Id = 1, Name = "Jack", Type = JackpointType.Datajack, Value = 4, Grid = BuildGrid(),
        }) { EnteredAt = DateTimeOffset.Now });
        session.Path.Add(new GridSegment(BuildGrid()) { EnteredAt = DateTimeOffset.Now });
        if (host is not null)
        {
            session.Path.Add(new HostSegment(host) { EnteredAt = DateTimeOffset.Now });
        }
        return session;
    }

    public static IcInstance BuildIc(IcType type, int rating = 4, IcClass icClass = IcClass.White)
    {
        var ic = new IcInstance
        {
            Definition = new IcDefinition
            {
                Type = type,
                Class = icClass,
                DisplayName = type.ToString(),
                IsProactive = false,
            },
            Rating = rating,
        };
        ic.ConditionMonitor.TrackSize = rating;
        return ic;
    }
}
