using System.Data;
using Dapper;
using SR3Decker.Data.Ic;

namespace SR3Decker.Database.Ic;

/// <summary>Reads IC rows from sr3gen's <c>decks</c> table. Each (IC type, rating) is one row.</summary>
public sealed record ReadIcCatalogQuery : IQuery<IReadOnlyList<IcDefinition>>;

public sealed class ReadIcCatalogQueryHandler
    : IQueryHandler<ReadIcCatalogQuery, IReadOnlyList<IcDefinition>>
{
    private const string Sql = """
        SELECT id, name, category_tree, BookPage AS book_page
        FROM decks
        WHERE category_tree LIKE 'Programs > IC > %'
        ORDER BY category_tree, name;
        """;

    public async Task<IReadOnlyList<IcDefinition>> HandleAsync(
        ReadIcCatalogQuery query, IDbConnection connection, IDbTransaction? transaction = null)
    {
        var rows = await connection.QueryAsync<IcRow>(Sql, transaction: transaction);

        var result = new List<IcDefinition>();
        foreach (var row in rows)
        {
            if (row.name is null || row.category_tree is null) continue;

            var (displayName, _) = RatedNameParser.Parse(row.name);
            var trailingLabel = GetTrailingCategory(row.category_tree);
            var type = MapIcType(trailingLabel, displayName);
            var icClass = ClassifyByType(type);

            result.Add(new IcDefinition
            {
                Id = row.id,
                Type = type,
                Class = icClass,
                DisplayName = displayName,
                IsProactive = IsProactiveByDefault(type),
                DamageCode = DefaultDamageCode(type),
                Source = BookReferenceParser.TryParse(row.book_page),
            });
        }
        // One entry per unique (Type, DisplayName); the rating is applied at IcInstance construction.
        return result
            .GroupBy(ic => (ic.Type, ic.DisplayName))
            .Select(g => g.First())
            .ToList();
    }

    private static string GetTrailingCategory(string categoryTree)
    {
        var lastSep = categoryTree.LastIndexOf(" > ", StringComparison.Ordinal);
        return lastSep < 0 ? categoryTree : categoryTree[(lastSep + 3)..];
    }

    // Categorizes by the 3rd segment ("Black", "Blaster", "Probe", …) falling back to name hints.
    private static IcType MapIcType(string trailing, string displayName)
    {
        var label = trailing.Trim();
        var lowerName = displayName.ToLowerInvariant();

        return label switch
        {
            "Probe" => IcType.Probe,
            "Scout" => IcType.Scout,
            "Trace" => IcType.Trace,
            "Scramble" => IcType.Scramble,
            "Tar Baby" => IcType.TarBaby,
            "Tar Pit" => IcType.TarPit,
            "Crippler" => IcType.Crippler,
            "Ripper" => IcType.Ripper,
            "Killer" => IcType.Killer,
            "Blaster" => IcType.Blaster,
            "Sparky" => IcType.Sparky,
            "Pavlov" => IcType.Pavlov,
            "Data Bomb" => IcType.DataBomb,
            "Black" when lowerName.Contains("non-lethal") || lowerName.Contains("nonlethal") => IcType.NonLethalBlack,
            "Black" when lowerName.Contains("psycho") => IcType.Psychotropic,
            "Black" when lowerName.Contains("cerebro") => IcType.Psychotropic,
            "Black" => IcType.Killer,
            _ => IcType.Probe,
        };
    }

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

    internal static Data.Combat.DamageCode? DefaultDamageCode(IcType type) => type switch
    {
        IcType.Killer => Data.Combat.DamageCode.Medium,
        IcType.Blaster => Data.Combat.DamageCode.Medium,
        IcType.Sparky => Data.Combat.DamageCode.Serious,
        IcType.Ripper => Data.Combat.DamageCode.Serious,
        IcType.NonLethalBlack => Data.Combat.DamageCode.Serious,
        IcType.Psychotropic => Data.Combat.DamageCode.Deadly,
        _ => null,
    };

    private sealed class IcRow
    {
        public int id { get; set; }
        public string? name { get; set; }
        public string? category_tree { get; set; }
        public string? book_page { get; set; }
    }
}
