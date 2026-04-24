using System.Data;
using Dapper;
using SR3Decker.Data.Books;
using SR3Decker.Data.Hosts;
using SR3Decker.Data.Operations;

namespace SR3Decker.Database.Operations;

/// <summary>Loads every system operation spec from the sidecar <c>system_operations</c> table.</summary>
public sealed record ReadSystemOperationsQuery : IQuery<IReadOnlyList<SystemOperationSpec>>;

public sealed class ReadSystemOperationsQueryHandler
    : IQueryHandler<ReadSystemOperationsQuery, IReadOnlyList<SystemOperationSpec>>
{
    private const string Sql = """
        SELECT kind, display_name, target_subsystem, tn_formula,
               test_category, required_utility, tally_modifier,
               book_abbr, page, description
        FROM system_operations
        ORDER BY kind;
        """;

    public async Task<IReadOnlyList<SystemOperationSpec>> HandleAsync(
        ReadSystemOperationsQuery query, IDbConnection connection, IDbTransaction? transaction = null)
    {
        var rows = await connection.QueryAsync<SystemOperationRow>(Sql, transaction: transaction);

        var result = new List<SystemOperationSpec>();
        foreach (var row in rows)
        {
            if (!Enum.TryParse<SystemOperationKind>(row.kind, out var kind)) continue;

            Subsystem? subsystem = null;
            if (!string.IsNullOrWhiteSpace(row.target_subsystem)
                && Enum.TryParse<Subsystem>(row.target_subsystem, out var parsedSubsystem))
            {
                subsystem = parsedSubsystem;
            }

            var category = Enum.TryParse<TestCategory>(row.test_category, out var cat)
                ? cat : TestCategory.Interrogation;

            BookReference? source = null;
            if (!string.IsNullOrWhiteSpace(row.book_abbr) && row.page is { } page)
            {
                source = new BookReference(row.book_abbr, page);
            }

            result.Add(new SystemOperationSpec
            {
                Kind = kind,
                DisplayName = row.display_name,
                TargetSubsystem = subsystem,
                Category = category,
                RequiredUtility = row.required_utility,
                TallyModifier = row.tally_modifier,
                TargetNumberFormula = row.tn_formula,
                Source = source,
                Description = row.description,
            });
        }
        return result;
    }

    private sealed class SystemOperationRow
    {
        public string kind { get; set; } = "";
        public string display_name { get; set; } = "";
        public string? target_subsystem { get; set; }
        public string tn_formula { get; set; } = "";
        public string test_category { get; set; } = "Interrogation";
        public string? required_utility { get; set; }
        public int tally_modifier { get; set; }
        public string? book_abbr { get; set; }
        public int? page { get; set; }
        public string? description { get; set; }
    }
}
