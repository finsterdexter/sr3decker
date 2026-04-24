using SR3Decker.Data.Books;

namespace SR3Decker.Data.Frames;

/// <summary>One (FrameType, Rating) entry from the sr3gen DB. Matrix supp. p.88–91.</summary>
public sealed record FrameDefinition
{
    public required int Id { get; init; }
    public required FrameType Type { get; init; }
    public required string DisplayName { get; init; }
    public required int Rating { get; init; }
    public required int SizeMp { get; init; }
    public BookReference? Source { get; init; }
}
