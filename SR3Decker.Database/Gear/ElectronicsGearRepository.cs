using Microsoft.Extensions.Options;
using SR3Decker.Data.Gear;
using SR3Decker.Database.Connection;

namespace SR3Decker.Database.Gear;

/// <summary>Cached singleton over <see cref="ReadElectronicsGearQueryHandler"/>.</summary>
public sealed class ElectronicsGearRepository
{
    public IReadOnlyList<ElectronicsGearEntry> All { get; }

    public ElectronicsGearRepository(IOptions<DatabaseOptions> options)
        : this(new DbConnectionFactory(options), new ReadElectronicsGearQueryHandler())
    {
    }

    internal ElectronicsGearRepository(IDbConnectionFactory factory, ReadElectronicsGearQueryHandler handler)
    {
        using var connection = factory.CreateConnection(DatabaseName.Sr3Gen);
        All = handler.HandleAsync(new ReadElectronicsGearQuery(), connection).GetAwaiter().GetResult();
    }

    public IEnumerable<ElectronicsGearEntry> ByGearId(int gearId) =>
        All.Where(e => e.GearId == gearId);

    public IEnumerable<ElectronicsGearEntry> ByType(string type) =>
        All.Where(e => string.Equals(e.Type, type, StringComparison.OrdinalIgnoreCase));

    public IEnumerable<string> DistinctTypes() =>
        All.Select(e => e.Type)
            .Where(t => !string.IsNullOrWhiteSpace(t))
            .Select(t => t!)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(t => t);
}
