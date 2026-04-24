using System.Data;
using Dapper;
using SR3Decker.Data.Grids;
using SR3Decker.Data.Hosts;

namespace SR3Decker.Database.Scenarios;

/// <summary>A pre-built scenario row from the sidecar DB — references a host template.</summary>
public sealed record ScenarioRow
{
    public int id { get; set; }
    public string name { get; set; } = "";
    public string description { get; set; } = "";
    public int host_template_id { get; set; }
    public string entry_ltg_name { get; set; } = "";
    public string entry_ltg_color { get; set; } = "";
    public int entry_ltg_rating { get; set; }
    public string default_jackpoint_name { get; set; } = "";
    public string default_jackpoint_type { get; set; } = "";
    public int default_jackpoint_value { get; set; }
}

public sealed record ReadScenariosQuery : IQuery<IReadOnlyList<ScenarioRow>>;

public sealed class ReadScenariosQueryHandler
    : IQueryHandler<ReadScenariosQuery, IReadOnlyList<ScenarioRow>>
{
    private const string Sql = """
        SELECT id, name, description, host_template_id,
               entry_ltg_name, entry_ltg_color, entry_ltg_rating,
               default_jackpoint_name, default_jackpoint_type, default_jackpoint_value
        FROM scenarios
        ORDER BY id;
        """;

    public async Task<IReadOnlyList<ScenarioRow>> HandleAsync(
        ReadScenariosQuery query, IDbConnection connection, IDbTransaction? transaction = null)
    {
        var rows = await connection.QueryAsync<ScenarioRow>(Sql, transaction: transaction);
        return rows.ToList();
    }
}
