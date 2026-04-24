using SR3Decker.Data.Worms;

namespace SR3Decker.Simulation.Worms;

/// <summary>
/// Matrix supp. p.92 — an active worm infecting a host. Worms persist between sessions and
/// tick each "matrix day" (the caller controls the tick cadence). Tracks host-id + days alive.
/// </summary>
public sealed class WormInfection
{
    public required WormDefinition Definition { get; init; }
    public required int HostId { get; init; }
    public int DaysSinceDeployment { get; set; }
    public bool Eradicated { get; set; }

    /// <summary>Ringworm/Spawnworm replicate; Tapeworm exfiltrates slowly; Crashworm degrades the host.</summary>
    public WormEffect CurrentEffect() => Definition.Type switch
    {
        WormType.Crashworm => WormEffect.ReduceHostSecurity,
        WormType.Dataworm => WormEffect.CorruptFiles,
        WormType.Deathworm => WormEffect.CorruptAndShutdown,
        WormType.Ringworm => WormEffect.Replicate,
        WormType.Spawnworm => WormEffect.SpawnAgents,
        WormType.Tapeworm => WormEffect.Exfiltrate,
        _ => WormEffect.None,
    };
}

public enum WormEffect
{
    None,
    ReduceHostSecurity,
    CorruptFiles,
    CorruptAndShutdown,
    Replicate,
    SpawnAgents,
    Exfiltrate,
}
