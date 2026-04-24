using SR3Decker.Data.Grids;
using SR3Decker.Data.Hosts;

namespace SR3Decker.Avalonia.Services.Scenarios;

/// <summary>
/// A bundled sample scenario — everything needed to jump the player straight into a host from
/// the Connect tab's "Load scenario" affordance. Each scenario bundles a jackpoint preset, an
/// entry LTG spec, and the target host.
/// </summary>
public sealed record MatrixScenario
{
    public required string Name { get; init; }
    public required string Description { get; init; }
    public required Host Host { get; init; }
    public required string EntryLtgName { get; init; }
    public required SystemColor EntryLtgColor { get; init; }
    public required int EntryLtgRating { get; init; }
    public required string DefaultJackpointName { get; init; }
    public required JackpointType DefaultJackpointType { get; init; }
    public required int DefaultJackpointValue { get; init; }
}
