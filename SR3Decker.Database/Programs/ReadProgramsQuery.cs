using System.Data;
using Dapper;
using SR3Decker.Data.Programs;

namespace SR3Decker.Database.Programs;

/// <summary>
/// Reads every operational/special/offensive/defensive utility from the sr3gen <c>decks</c> table.
/// Each (utility, rating) combination is a row; the query flattens them into <see cref="Program"/> records.
/// </summary>
public sealed record ReadProgramsQuery : IQuery<IReadOnlyList<Program>>;

public sealed class ReadProgramsQueryHandler
    : IQueryHandler<ReadProgramsQuery, IReadOnlyList<Program>>
{
    private const string Sql = """
        SELECT id, name, category_tree, BookPage AS book_page
        FROM decks
        WHERE category_tree LIKE 'Programs > Operational Utilities%'
           OR category_tree LIKE 'Programs > Special Utilities%'
           OR category_tree LIKE 'Programs > Offensive Utilities%'
           OR category_tree LIKE 'Programs > Defensive Utilities%'
        ORDER BY category_tree, name;
        """;

    public async Task<IReadOnlyList<Program>> HandleAsync(
        ReadProgramsQuery query, IDbConnection connection, IDbTransaction? transaction = null)
    {
        var rows = await connection.QueryAsync<ProgramRow>(Sql, transaction: transaction);

        var result = new List<Program>();
        foreach (var row in rows)
        {
            if (row.name is null || row.category_tree is null) continue;

            var type = ClassifyType(row.category_tree);
            var (baseName, rating) = RatedNameParser.Parse(row.name);
            if (rating <= 0) continue;

            result.Add(new Program
            {
                Id = row.id,
                Name = baseName,
                Type = type,
                Rating = rating,
                SizeMp = ComputeSize(type, rating),
                Source = BookReferenceParser.TryParse(row.book_page),
            });
        }
        return result;
    }

    private static ProgramType ClassifyType(string categoryTree) => categoryTree switch
    {
        var c when c.StartsWith("Programs > Operational", StringComparison.Ordinal) => ProgramType.Operational,
        var c when c.StartsWith("Programs > Special", StringComparison.Ordinal) => ProgramType.Special,
        var c when c.StartsWith("Programs > Offensive", StringComparison.Ordinal) => ProgramType.Offensive,
        var c when c.StartsWith("Programs > Defensive", StringComparison.Ordinal) => ProgramType.Defensive,
        _ => ProgramType.Operational,
    };

    // Matrix supp. p.76: Size = Rating^2 × multiplier. Offensive/Defensive are heavier.
    private static int ComputeSize(ProgramType type, int rating)
    {
        var multiplier = type switch
        {
            ProgramType.Offensive => 2,
            ProgramType.Defensive => 2,
            _ => 1,
        };
        return rating * rating * multiplier;
    }

    private sealed class ProgramRow
    {
        public int id { get; set; }
        public string? name { get; set; }
        public string? category_tree { get; set; }
        public string? book_page { get; set; }
    }
}
