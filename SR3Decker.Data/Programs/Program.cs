using SR3Decker.Data.Books;

namespace SR3Decker.Data.Programs;

/// <summary>
/// A utility as loaded by a decker at a specific rating (SR3 core p.220).
/// Size in megapulses is normally (Rating² × multiplier) per ProgramType;
/// we store the computed value so DB rows with custom sizes can pass through unchanged.
/// </summary>
public sealed record Program
{
    public int Id { get; init; }
    public required string Name { get; init; }
    public required ProgramType Type { get; init; }
    public required int Rating { get; init; }
    public int SizeMp { get; init; }

    public IReadOnlyList<ProgramOption> Options { get; init; } = Array.Empty<ProgramOption>();

    public BookReference? Source { get; init; }

    public string? Description { get; init; }
}
