namespace SR3Decker.Data.Session;

/// <summary>A single entry in the session log — the Log tab renders these.</summary>
public sealed record LogEntry
{
    public required DateTimeOffset Timestamp { get; init; }
    public required LogLevel Level { get; init; }
    public required string Message { get; init; }
    public RollSnapshot? Roll { get; init; }
    public string? Category { get; init; }
}
