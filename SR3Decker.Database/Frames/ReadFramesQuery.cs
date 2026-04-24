using System.Data;
using Dapper;
using SR3Decker.Data.Frames;
using SR3Decker.Database.Connection;

namespace SR3Decker.Database.Frames;

/// <summary>
/// Reads Frames from sr3gen's <c>decks</c> table where <c>category_tree LIKE 'Programs > Frames > %'</c>.
/// Matrix supp. p.88 — Dumb Frames, Smart Frames, Agents.
/// </summary>
public sealed record ReadFramesQuery : IQuery<IReadOnlyList<FrameDefinition>>;

public sealed class ReadFramesQueryHandler
    : IQueryHandler<ReadFramesQuery, IReadOnlyList<FrameDefinition>>
{
    private const string Sql = """
        SELECT id, name, category_tree, BookPage AS book_page
        FROM decks
        WHERE category_tree LIKE 'Programs > Frames > %'
        ORDER BY category_tree, name;
        """;

    public async Task<IReadOnlyList<FrameDefinition>> HandleAsync(
        ReadFramesQuery query, IDbConnection connection, IDbTransaction? transaction = null)
    {
        var rows = await connection.QueryAsync<FrameRow>(Sql, transaction: transaction);

        var result = new List<FrameDefinition>();
        foreach (var row in rows)
        {
            if (row.name is null || row.category_tree is null) continue;

            var type = ClassifyType(row.category_tree);
            if (type is null) continue;

            var (baseName, rating) = RatedNameParser.Parse(row.name);
            if (rating <= 0) continue;

            result.Add(new FrameDefinition
            {
                Id = row.id,
                Type = type.Value,
                DisplayName = baseName,
                Rating = rating,
                // Matrix supp. p.89: frames are Rating^2 × 5.
                SizeMp = rating * rating * 5,
                Source = BookReferenceParser.TryParse(row.book_page),
            });
        }
        return result;
    }

    private static FrameType? ClassifyType(string categoryTree)
    {
        if (categoryTree.Contains("Dumb Frames", StringComparison.Ordinal)) return FrameType.DumbFrame;
        if (categoryTree.Contains("Smart Frames", StringComparison.Ordinal)) return FrameType.SmartFrame;
        if (categoryTree.Contains("Agents", StringComparison.Ordinal)) return FrameType.Agent;
        return null;
    }

    private sealed class FrameRow
    {
        public int id { get; set; }
        public string? name { get; set; }
        public string? category_tree { get; set; }
        public string? book_page { get; set; }
    }
}
