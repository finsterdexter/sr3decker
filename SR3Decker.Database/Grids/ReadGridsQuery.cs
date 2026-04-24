using System.Data;
using Dapper;
using SR3Decker.Data.Grids;
using SR3Decker.Data.Hosts;

namespace SR3Decker.Database.Grids;

public sealed record ReadGridsQuery : IQuery<IReadOnlyList<Grid>>;

public sealed class ReadGridsQueryHandler
    : IQueryHandler<ReadGridsQuery, IReadOnlyList<Grid>>
{
    private const string Sql = """
        SELECT id, name, scope, color, security_rating, connection_type
        FROM grids
        ORDER BY scope, security_rating, name;
        """;

    public async Task<IReadOnlyList<Grid>> HandleAsync(
        ReadGridsQuery query, IDbConnection connection, IDbTransaction? transaction = null)
    {
        var rows = await connection.QueryAsync<GridRow>(Sql, transaction: transaction);
        var result = new List<Grid>();
        foreach (var row in rows)
        {
            if (!Enum.TryParse<GridScope>(row.scope, out var scope)) continue;
            if (!Enum.TryParse<SystemColor>(row.color, out var color)) continue;
            if (!Enum.TryParse<GridConnectionType>(row.connection_type, out var connType))
                connType = GridConnectionType.Wirecom;

            result.Add(new Grid
            {
                Id = row.id,
                Name = row.name,
                Scope = scope,
                Color = color,
                SecurityRating = row.security_rating,
                ConnectionType = connType,
            });
        }
        return result;
    }

    private sealed class GridRow
    {
        public int id { get; set; }
        public string name { get; set; } = "";
        public string scope { get; set; } = "";
        public string color { get; set; } = "";
        public int security_rating { get; set; }
        public string connection_type { get; set; } = "Wirecom";
    }
}
