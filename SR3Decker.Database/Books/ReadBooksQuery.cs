using System.Data;
using Dapper;
using SR3Decker.Data.Books;

namespace SR3Decker.Database.Books;

/// <summary>Reads every row from sr3gen's <c>books</c> table.</summary>
public sealed record ReadBooksQuery : IQuery<IReadOnlyList<BookEntry>>;

public sealed class ReadBooksQueryHandler
    : IQueryHandler<ReadBooksQuery, IReadOnlyList<BookEntry>>
{
    private const string Sql = """
        SELECT id, name AS title, abbreviation, load_as_default
        FROM books
        ORDER BY abbreviation;
        """;

    public async Task<IReadOnlyList<BookEntry>> HandleAsync(
        ReadBooksQuery query,
        IDbConnection connection,
        IDbTransaction? transaction = null)
    {
        var rows = await connection.QueryAsync<BookRow>(Sql, transaction: transaction);

        var result = new List<BookEntry>();
        foreach (var row in rows)
        {
            if (string.IsNullOrWhiteSpace(row.abbreviation) || string.IsNullOrWhiteSpace(row.title))
                continue;

            result.Add(new BookEntry
            {
                Id = row.id,
                Abbreviation = row.abbreviation.Trim(),
                Title = row.title.Trim(),
                LoadAsDefault = row.load_as_default != 0,
            });
        }
        return result;
    }

    private sealed class BookRow
    {
        public int id { get; set; }
        public string? title { get; set; }
        public string? abbreviation { get; set; }
        public int load_as_default { get; set; }
    }
}
