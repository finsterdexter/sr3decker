using Microsoft.Extensions.Options;
using SR3Decker.Data.Ic;
using SR3Decker.Database.Connection;

namespace SR3Decker.Database.Ic;

/// <summary>
/// Cached singleton over <see cref="ReadIcCatalogQueryHandler"/>. Backfills synthetic
/// <see cref="IcDefinition"/> entries for any <see cref="IcType"/> not represented by a
/// row in sr3gen's <c>decks</c> table — the SR3 rulebook defines IC types that sr3gen's
/// catalog doesn't cover (Barrier, Shield, Construct, Marker, …).
/// </summary>
public sealed class IcRepository
{
    public IReadOnlyList<IcDefinition> All { get; }

    public IcRepository(IOptions<DatabaseOptions> options)
        : this(new DbConnectionFactory(options), new ReadIcCatalogQueryHandler())
    {
    }

    internal IcRepository(IDbConnectionFactory factory, ReadIcCatalogQueryHandler handler)
    {
        using var connection = factory.CreateConnection(DatabaseName.Sr3Gen);
        var loaded = handler.HandleAsync(new ReadIcCatalogQuery(), connection).GetAwaiter().GetResult();
        All = BackfillMissingTypes(loaded);
    }

    private static IReadOnlyList<IcDefinition> BackfillMissingTypes(IReadOnlyList<IcDefinition> loaded)
    {
        var result = new List<IcDefinition>(loaded);
        var present = loaded.Select(ic => ic.Type).ToHashSet();
        foreach (var type in Enum.GetValues<IcType>())
        {
            if (present.Contains(type)) continue;
            result.Add(new IcDefinition
            {
                Type = type,
                Class = ClassifyByType(type),
                DisplayName = type.ToString(),
                IsProactive = IsProactiveByDefault(type),
                DamageCode = ReadIcCatalogQueryHandler.DefaultDamageCode(type),
                Description = $"Synthetic — no sr3gen catalog row for {type}.",
            });
        }
        return result.OrderBy(ic => ic.Type).ThenBy(ic => ic.DisplayName).ToList();
    }

    public IcDefinition? GetByType(IcType type) => All.FirstOrDefault(ic => ic.Type == type);
    public IEnumerable<IcDefinition> ByClass(IcClass icClass) => All.Where(ic => ic.Class == icClass);

    private static IcClass ClassifyByType(IcType type) => type switch
    {
        IcType.Probe or IcType.Scout or IcType.Barrier
            or IcType.Trace or IcType.TarBaby or IcType.Scramble => IcClass.White,
        IcType.Construct or IcType.ShieldIc or IcType.Crippler
            or IcType.Marker or IcType.TarPit or IcType.Pavlov or IcType.DataBomb => IcClass.Gray,
        _ => IcClass.Black,
    };

    private static bool IsProactiveByDefault(IcType type) => type switch
    {
        IcType.Killer or IcType.Ripper or IcType.Blaster or IcType.Sparky
            or IcType.Psychotropic or IcType.NonLethalBlack
            or IcType.TarPit or IcType.Crippler => true,
        _ => false,
    };
}
