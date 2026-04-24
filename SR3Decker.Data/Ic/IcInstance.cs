using SR3Decker.Data.Session;

namespace SR3Decker.Data.Ic;

/// <summary>A live IC construct active in a matrix session — mutable runtime state.</summary>
public sealed class IcInstance
{
    public required IcDefinition Definition { get; init; }
    public required int Rating { get; init; }
    public bool Crashed { get; set; }

    /// <summary>IC condition monitor — track size equals the IC rating (SR3 core p.226).</summary>
    public ConditionMonitor ConditionMonitor { get; init; } = new() { TrackSize = 10 };

    public string? Notes { get; set; }
}
