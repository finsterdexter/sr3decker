using System.Data;
using Dapper;
using SR3Decker.Data.Deck;

namespace SR3Decker.Database.Decks;

/// <summary>Reads every row under the <c>Cyberdeck system additions</c> category tree.</summary>
public sealed record ReadCyberdeckAdditionsQuery : IQuery<IReadOnlyList<CyberdeckAddition>>;

public sealed class ReadCyberdeckAdditionsQueryHandler
    : IQueryHandler<ReadCyberdeckAdditionsQuery, IReadOnlyList<CyberdeckAddition>>
{
    private const string CategoryPrefix = "Cyberdeck system additions";

    private const string Sql = """
        SELECT id, name, category_tree, BookPage AS book_page,
               Availability AS availability, Cost AS cost, StreetIndex AS street_index
        FROM decks
        WHERE category_tree LIKE 'Cyberdeck system additions%'
        ORDER BY category_tree, name;
        """;

    public async Task<IReadOnlyList<CyberdeckAddition>> HandleAsync(
        ReadCyberdeckAdditionsQuery query,
        IDbConnection connection,
        IDbTransaction? transaction = null)
    {
        var rows = await connection.QueryAsync<AdditionRow>(Sql, transaction: transaction);

        var result = new List<CyberdeckAddition>();
        foreach (var row in rows)
        {
            if (row.name is null || row.category_tree is null) continue;

            _ = TryParseInt(row.cost, out var cost);
            _ = TryParseDecimal(row.street_index, out var streetIndex);

            result.Add(new CyberdeckAddition
            {
                Id = row.id,
                Name = row.name,
                CategoryTree = row.category_tree,
                Category = ExtractTopLevelCategory(row.category_tree),
                Availability = string.IsNullOrWhiteSpace(row.availability) ? null : row.availability,
                Cost = cost,
                StreetIndex = streetIndex,
                Source = BookReferenceParser.TryParse(row.book_page),
            });
        }
        return result;
    }

    /// <summary>
    /// From "Cyberdeck system additions > X > Y" return "X". Matches the top-level category just
    /// under "Cyberdeck system additions". Falls back to empty string for malformed rows.
    /// </summary>
    private static string ExtractTopLevelCategory(string categoryTree)
    {
        var afterPrefix = categoryTree.StartsWith(CategoryPrefix, StringComparison.Ordinal)
            ? categoryTree[CategoryPrefix.Length..].TrimStart(' ', '>')
            : categoryTree;
        var firstSep = afterPrefix.IndexOf(" > ", StringComparison.Ordinal);
        return firstSep < 0 ? afterPrefix.Trim() : afterPrefix[..firstSep].Trim();
    }

    private static bool TryParseInt(string? text, out int value)
    {
        if (string.IsNullOrWhiteSpace(text) || text.StartsWith("?"))
        {
            value = 0;
            return false;
        }
        return int.TryParse(text, out value);
    }

    private static bool TryParseDecimal(string? text, out decimal value)
    {
        if (string.IsNullOrWhiteSpace(text) || text.StartsWith("?"))
        {
            value = 0m;
            return false;
        }
        return decimal.TryParse(text, System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture, out value);
    }

    private sealed class AdditionRow
    {
        public int id { get; set; }
        public string? name { get; set; }
        public string? category_tree { get; set; }
        public string? book_page { get; set; }
        public string? availability { get; set; }
        public string? cost { get; set; }
        public string? street_index { get; set; }
    }
}
