using SR3Decker.Data.Books;

namespace SR3Decker.Data.Worms;

/// <summary>One (WormType, Rating) entry from the sr3gen DB. Matrix supp. p.92–94.</summary>
public sealed record WormDefinition
{
    public required int Id { get; init; }
    public required WormType Type { get; init; }
    public required string DisplayName { get; init; }
    public required int Rating { get; init; }
    public required int SizeMp { get; init; }
    public BookReference? Source { get; init; }
}
