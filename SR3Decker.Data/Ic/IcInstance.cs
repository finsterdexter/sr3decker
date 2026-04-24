namespace SR3Decker.Data.Ic;

/// <summary>A live IC construct active in a matrix session — mutable runtime state.</summary>
public sealed class IcInstance
{
    public required IcDefinition Definition { get; init; }
    public required int Rating { get; init; }
    public bool Crashed { get; set; }
    public int ConditionMonitor { get; set; }
    public string? Notes { get; set; }
}
