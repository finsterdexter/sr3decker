using System.Data;
using Dapper;
using SR3Decker.Data.Worms;
using SR3Decker.Database.Connection;

namespace SR3Decker.Database.Worms;

/// <summary>
/// Reads Worms from sr3gen's <c>decks</c> table where <c>category_tree LIKE 'Programs > Worms > %'</c>.
/// Matrix supp. p.92–94 — Crashworm, Dataworm, Deathworm, Ringworm, Spawnworm, Tapeworm.
/// </summary>
public sealed record ReadWormsQuery : IQuery<IReadOnlyList<WormDefinition>>;

public sealed class ReadWormsQueryHandler
    : IQueryHandler<ReadWormsQuery, IReadOnlyList<WormDefinition>>
{
    private const string Sql = """
        SELECT id, name, category_tree, BookPage AS book_page
        FROM decks
        WHERE category_tree LIKE 'Programs > Worms > %'
        ORDER BY category_tree, name;
        """;

    public async Task<IReadOnlyList<WormDefinition>> HandleAsync(
        ReadWormsQuery query, IDbConnection connection, IDbTransaction? transaction = null)
    {
        var rows = await connection.QueryAsync<WormRow>(Sql, transaction: transaction);

        var result = new List<WormDefinition>();
        foreach (var row in rows)
        {
            if (row.name is null || row.category_tree is null) continue;

            var type = ClassifyType(row.category_tree);
            if (type is null) continue;

            var (baseName, rating) = RatedNameParser.Parse(row.name);
            if (rating <= 0) continue;

            result.Add(new WormDefinition
            {
                Id = row.id,
                Type = type.Value,
                DisplayName = baseName,
                Rating = rating,
                // Matrix supp. p.92: worms are Rating^2 × 3.
                SizeMp = rating * rating * 3,
                Source = BookReferenceParser.TryParse(row.book_page),
            });
        }
        return result;
    }

    private static WormType? ClassifyType(string categoryTree)
    {
        if (categoryTree.Contains("Crashworm", StringComparison.Ordinal)) return WormType.Crashworm;
        if (categoryTree.Contains("Dataworm", StringComparison.Ordinal)) return WormType.Dataworm;
        if (categoryTree.Contains("Deathworm", StringComparison.Ordinal)) return WormType.Deathworm;
        if (categoryTree.Contains("Ringworm", StringComparison.Ordinal)) return WormType.Ringworm;
        if (categoryTree.Contains("Spawnworm", StringComparison.Ordinal)) return WormType.Spawnworm;
        if (categoryTree.Contains("Tapeworm", StringComparison.Ordinal)) return WormType.Tapeworm;
        return null;
    }

    private sealed class WormRow
    {
        public int id { get; set; }
        public string? name { get; set; }
        public string? category_tree { get; set; }
        public string? book_page { get; set; }
    }
}
