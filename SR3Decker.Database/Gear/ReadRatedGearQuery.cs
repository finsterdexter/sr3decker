using System.Data;
using Dapper;
using SR3Decker.Data.Gear;

namespace SR3Decker.Database.Gear;

/// <summary>Reads the full <c>gear_rated ⋈ gear</c> join.</summary>
public sealed record ReadRatedGearQuery : IQuery<IReadOnlyList<RatedGearEntry>>;

public sealed class ReadRatedGearQueryHandler
    : IQueryHandler<ReadRatedGearQuery, IReadOnlyList<RatedGearEntry>>
{
    private const string Sql = """
        SELECT gr.id           AS id,
               gr.gear_id      AS gear_id,
               g.name          AS gear_name,
               g.category_tree AS gear_category_tree,
               gr.rating       AS rating,
               gr.type         AS rating_type,
               g.book_page     AS book_page
        FROM gear_rated gr
        JOIN gear g ON g.id = gr.gear_id
        ORDER BY g.category_tree, g.name, gr.rating;
        """;

    public async Task<IReadOnlyList<RatedGearEntry>> HandleAsync(
        ReadRatedGearQuery query,
        IDbConnection connection,
        IDbTransaction? transaction = null)
    {
        var rows = await connection.QueryAsync<RatedGearRow>(Sql, transaction: transaction);

        var result = new List<RatedGearEntry>();
        foreach (var row in rows)
        {
            if (string.IsNullOrWhiteSpace(row.gear_name)) continue;
            result.Add(new RatedGearEntry
            {
                Id = row.id,
                GearId = row.gear_id,
                GearName = row.gear_name,
                GearCategoryTree = row.gear_category_tree,
                Rating = string.IsNullOrWhiteSpace(row.rating) ? null : row.rating,
                RatingType = string.IsNullOrWhiteSpace(row.rating_type) ? null : row.rating_type,
                Source = BookReferenceParser.TryParse(row.book_page),
            });
        }
        return result;
    }

    private sealed class RatedGearRow
    {
        public int id { get; set; }
        public int gear_id { get; set; }
        public string? gear_name { get; set; }
        public string? gear_category_tree { get; set; }
        public string? rating { get; set; }
        public string? rating_type { get; set; }
        public string? book_page { get; set; }
    }
}
