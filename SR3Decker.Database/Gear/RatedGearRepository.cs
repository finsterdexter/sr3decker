using Microsoft.Extensions.Options;
using SR3Decker.Data.Gear;
using SR3Decker.Database.Connection;

namespace SR3Decker.Database.Gear;

/// <summary>Cached singleton over <see cref="ReadRatedGearQueryHandler"/>.</summary>
public sealed class RatedGearRepository
{
    public IReadOnlyList<RatedGearEntry> All { get; }

    public RatedGearRepository(IOptions<DatabaseOptions> options)
        : this(new DbConnectionFactory(options), new ReadRatedGearQueryHandler())
    {
    }

    internal RatedGearRepository(IDbConnectionFactory factory, ReadRatedGearQueryHandler handler)
    {
        using var connection = factory.CreateConnection(DatabaseName.Sr3Gen);
        All = handler.HandleAsync(new ReadRatedGearQuery(), connection).GetAwaiter().GetResult();
    }

    public IEnumerable<RatedGearEntry> ByGearId(int gearId) =>
        All.Where(r => r.GearId == gearId);

    public IEnumerable<RatedGearEntry> ByGearName(string gearName) =>
        All.Where(r => r.GearName.Contains(gearName, StringComparison.OrdinalIgnoreCase));
}
