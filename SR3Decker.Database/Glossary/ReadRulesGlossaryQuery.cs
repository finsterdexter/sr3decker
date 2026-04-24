using System.Data;
using Dapper;
using SR3Decker.Data.Books;

namespace SR3Decker.Database.Glossary;

/// <summary>Reads every row from sr3gen's <c>rules_glossary</c> — used for in-app rule tooltips.</summary>
public sealed record ReadRulesGlossaryQuery : IQuery<IReadOnlyList<RulesGlossaryEntry>>;

public sealed class ReadRulesGlossaryQueryHandler
    : IQueryHandler<ReadRulesGlossaryQuery, IReadOnlyList<RulesGlossaryEntry>>
{
    private const string Sql = """
        SELECT key, title, body, cost_note, book, page
        FROM rules_glossary
        ORDER BY key;
        """;

    public async Task<IReadOnlyList<RulesGlossaryEntry>> HandleAsync(
        ReadRulesGlossaryQuery query, IDbConnection connection, IDbTransaction? transaction = null)
    {
        var rows = await connection.QueryAsync<GlossaryRow>(Sql, transaction: transaction);

        var result = new List<RulesGlossaryEntry>();
        foreach (var row in rows)
        {
            if (string.IsNullOrWhiteSpace(row.key)) continue;

            BookReference? source = null;
            if (!string.IsNullOrWhiteSpace(row.book) && row.page is { } page)
            {
                source = new BookReference(row.book, page);
            }

            result.Add(new RulesGlossaryEntry
            {
                Key = row.key,
                Title = row.title ?? row.key,
                Body = row.body ?? "",
                CostNote = row.cost_note,
                Source = source,
            });
        }
        return result;
    }

    private sealed class GlossaryRow
    {
        public string? key { get; set; }
        public string? title { get; set; }
        public string? body { get; set; }
        public string? cost_note { get; set; }
        public string? book { get; set; }
        public int? page { get; set; }
    }
}
