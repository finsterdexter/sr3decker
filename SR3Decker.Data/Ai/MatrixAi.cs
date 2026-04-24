namespace SR3Decker.Data.Ai;

/// <summary>
/// Matrix supp. late chapter — a true Matrix-resident AI. Differs from an Agent/Frame in that
/// it has no deploying decker, free persona attributes, and may operate across multiple hosts.
/// </summary>
public sealed record MatrixAi
{
    public required string Name { get; init; }
    public required AiRating Rating { get; init; }
    public required int PersonaBod { get; init; }
    public required int PersonaEvasion { get; init; }
    public required int PersonaMasking { get; init; }
    public required int PersonaSensor { get; init; }
    public required IReadOnlyList<string> Capabilities { get; init; }
}

public enum AiRating
{
    SemiAutonomous,
    LimitedAutonomous,
    FullyAutonomous,
    Sapient,
}
