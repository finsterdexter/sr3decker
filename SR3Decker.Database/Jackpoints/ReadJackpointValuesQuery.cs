using System.Data;
using Dapper;
using SR3Decker.Data.Grids;

namespace SR3Decker.Database.Jackpoints;

/// <summary>
/// A jackpoint template — a named preset the decker can select at session start.
/// Includes the jackpoint type, a connection value, and flavor text.
/// </summary>
public sealed record JackpointValue
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public required JackpointType Type { get; init; }
    public required int Value { get; init; }
    public string? Description { get; init; }
}

public sealed record ReadJackpointValuesQuery : IQuery<IReadOnlyList<JackpointValue>>;

public sealed class ReadJackpointValuesQueryHandler
    : IQueryHandler<ReadJackpointValuesQuery, IReadOnlyList<JackpointValue>>
{
    private const string Sql = """
        SELECT id, name, type, value, description
        FROM jackpoint_values
        ORDER BY value, name;
        """;

    public async Task<IReadOnlyList<JackpointValue>> HandleAsync(
        ReadJackpointValuesQuery query, IDbConnection connection, IDbTransaction? transaction = null)
    {
        var rows = await connection.QueryAsync<JackpointRow>(Sql, transaction: transaction);

        var result = new List<JackpointValue>();
        foreach (var row in rows)
        {
            if (!Enum.TryParse<JackpointType>(row.type, out var type)) continue;
            result.Add(new JackpointValue
            {
                Id = row.id,
                Name = row.name,
                Type = type,
                Value = row.value,
                Description = row.description,
            });
        }
        return result;
    }

    private sealed class JackpointRow
    {
        public int id { get; set; }
        public string name { get; set; } = "";
        public string type { get; set; } = "";
        public int value { get; set; }
        public string? description { get; set; }
    }
}
