using System.Data;
using Dapper;
using SR3Decker.Data.Hosts;

namespace SR3Decker.Database.Hosts;

/// <summary>Reads SR3 colour bands from the sidecar <c>system_colors</c> table.</summary>
public sealed record ReadSystemColorsQuery : IQuery<IReadOnlyList<SystemColorBand>>;

public sealed class ReadSystemColorsQueryHandler
    : IQueryHandler<ReadSystemColorsQuery, IReadOnlyList<SystemColorBand>>
{
    private const string Sql = """
        SELECT color, min_rating, max_rating, typical_use
        FROM system_colors
        ORDER BY min_rating;
        """;

    public async Task<IReadOnlyList<SystemColorBand>> HandleAsync(
        ReadSystemColorsQuery query, IDbConnection connection, IDbTransaction? transaction = null)
    {
        var rows = await connection.QueryAsync<SystemColorRow>(Sql, transaction: transaction);
        var result = new List<SystemColorBand>();
        foreach (var row in rows)
        {
            if (!Enum.TryParse<SystemColor>(row.color, out var color)) continue;
            result.Add(new SystemColorBand(color, row.min_rating, row.max_rating, row.typical_use));
        }
        return result;
    }

    private sealed class SystemColorRow
    {
        public string color { get; set; } = "";
        public int min_rating { get; set; }
        public int max_rating { get; set; }
        public string? typical_use { get; set; }
    }
}
