using SR3Decker.Data.Grids;
using SR3Decker.Data.Hosts;
using SR3Decker.Data.Ic;

namespace SR3Decker.Data.Session;

/// <summary>
/// Live state of a matrix run — mutable. The MatrixSessionService facade wraps this
/// and fires SessionChanged on every mutation for the UI to rebind from.
/// Collections use { get; init; } so System.Text.Json deserialization can replace them with
/// restored values on session load.
/// </summary>
public sealed class MatrixSession
{
    public required Decker.Decker Decker { get; init; }

    public List<PathSegment> Path { get; init; } = new();
    public Dictionary<int, int> HostTallies { get; init; } = new();
    public Dictionary<int, int> GridTallies { get; init; } = new();
    public Dictionary<int, HostKnowledge> HostKnowledge { get; init; } = new();
    public HashSet<int> CrashedHostIds { get; init; } = new();
    public List<IcInstance> ActiveIc { get; init; } = new();
    public List<LogEntry> Log { get; init; } = new();
    public List<string> ActiveOngoingOperations { get; init; } = new();

    public HostKnowledge KnowledgeFor(int hostId)
    {
        if (!HostKnowledge.TryGetValue(hostId, out var k))
        {
            k = new HostKnowledge();
            HostKnowledge[hostId] = k;
        }
        return k;
    }

    public int HackingPoolRemaining { get; set; }
    public int CombatPoolRemaining { get; set; }
    public int KarmaPoolRemaining { get; set; }

    public ConditionMonitor PersonaStun { get; init; } = new();
    public ConditionMonitor DeckPhysical { get; init; } = new();

    public int DetectionFactor { get; set; }

    /// <summary>Trace-to-real-world accumulation from Triangulate / Trace MXP Address ops.</summary>
    public int RealWorldTraceProgress { get; set; }

    /// <summary>True when proactive IC has spotted the decker and is waiting for user acknowledgment.</summary>
    public bool PendingCybercombat { get; set; }

    /// <summary>IC instances that triggered the pending cybercombat state.</summary>
    public List<IcInstance> PendingCombatIc { get; init; } = new();

    public Host? CurrentHost => Path.OfType<HostSegment>().LastOrDefault(seg => seg.ExitedAt is null)?.Host;
    public Grid? CurrentGrid => Path.OfType<GridSegment>().LastOrDefault(seg => seg.ExitedAt is null)?.Grid;
    public int CurrentTally => CurrentHost is { } h && HostTallies.TryGetValue(h.Id, out var ht) ? ht
        : CurrentGrid is { } g && GridTallies.TryGetValue(g.Id, out var gt) ? gt
        : 0;

    public MatrixLocation CurrentLocation => CurrentHost is not null ? MatrixLocation.Host
        : CurrentGrid is not null ? MatrixLocation.Grid
        : MatrixLocation.Offline;
}
