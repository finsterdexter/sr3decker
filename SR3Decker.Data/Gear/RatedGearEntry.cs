using SR3Decker.Data.Books;

namespace SR3Decker.Data.Gear;

/// <summary>
/// One row from sr3gen's <c>gear_rated</c> table joined to <c>gear</c> — a rating variant of a
/// rated-gear item (chemical seals, explosives, cyberware with Rating, etc.). Matrix-adjacent
/// gear such as encryption cards or pocket secretaries land here; sr3decker doesn't consume it
/// today but the repository exposes it for follow-on features that bridge decker gear into the
/// matrix layer.
/// </summary>
public sealed record RatedGearEntry
{
    public required int Id { get; init; }
    public required int GearId { get; init; }
    public required string GearName { get; init; }
    public string? GearCategoryTree { get; init; }
    /// <summary>Rating as stored — most rows are integer strings ("1", "6") but a few are free-form ("15D").</summary>
    public string? Rating { get; init; }
    /// <summary>Type classifier — values seen in sr3gen: empty, "Free Float", "Transient", "Free-Float".</summary>
    public string? RatingType { get; init; }
    public BookReference? Source { get; init; }
}
