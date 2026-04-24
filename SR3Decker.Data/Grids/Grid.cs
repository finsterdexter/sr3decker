using SR3Decker.Data.Hosts;

namespace SR3Decker.Data.Grids;

/// <summary>A matrix grid (LTG/RTG/PLTG) — SR3 core p.202–203.</summary>
public sealed record Grid
{
    public int Id { get; init; }
    public required string Name { get; init; }
    public required GridScope Scope { get; init; }
    public required SystemColor Color { get; init; }
    public required int SecurityRating { get; init; }
    public GridConnectionType ConnectionType { get; init; } = GridConnectionType.Wirecom;
}
