namespace SR3Decker.Data.Grids;

/// <summary>
/// The physical access point where the decker enters the matrix (Matrix supp. p.30).
/// The value rating can drive Tortoise-mode TNs and detection modifiers.
/// </summary>
public sealed record Jackpoint
{
    public int Id { get; init; }
    public required string Name { get; init; }
    public required JackpointType Type { get; init; }
    public required int Value { get; init; }
    public required Grid Grid { get; init; }
    public string? Description { get; init; }
}
