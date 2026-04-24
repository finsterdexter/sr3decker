using SR3Decker.Data.Books;
using SR3Decker.Data.Combat;

namespace SR3Decker.Data.Ic;

/// <summary>Static definition of an IC construct — loaded from the DB.</summary>
public sealed record IcDefinition
{
    public int Id { get; init; }
    public required IcType Type { get; init; }
    public required IcClass Class { get; init; }
    public required string DisplayName { get; init; }
    public required bool IsProactive { get; init; }
    public bool IsHardened { get; init; }
    public DamageCode? DamageCode { get; init; }
    public BookReference? Source { get; init; }
    public string? Description { get; init; }
}
