using System.Text.Json.Serialization;
using SR3Decker.Data.Hosts;

namespace SR3Decker.Data.Grids;

/// <summary>One hop in the decker's matrix navigation path. Either a jackpoint, grid, or host.</summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "$kind")]
[JsonDerivedType(typeof(JackpointSegment), typeDiscriminator: "jackpoint")]
[JsonDerivedType(typeof(GridSegment), typeDiscriminator: "grid")]
[JsonDerivedType(typeof(HostSegment), typeDiscriminator: "host")]
public abstract record PathSegment
{
    public required DateTimeOffset EnteredAt { get; init; }
    public DateTimeOffset? ExitedAt { get; init; }
}

public sealed record JackpointSegment(Jackpoint Jackpoint) : PathSegment;

public sealed record GridSegment(Grid Grid) : PathSegment;

public sealed record HostSegment(Host Host) : PathSegment;
