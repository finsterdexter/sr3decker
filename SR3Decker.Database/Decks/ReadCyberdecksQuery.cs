using System.Data;
using Dapper;
using SR3Decker.Data.Books;
using SR3Decker.Data.Deck;

namespace SR3Decker.Database.Decks;

/// <summary>Reads pre-built cyberdecks from the sr3gen <c>decks</c> table.</summary>
public sealed record ReadCyberdecksQuery : IQuery<IReadOnlyList<Cyberdeck>>;

public sealed class ReadCyberdecksQueryHandler
    : IQueryHandler<ReadCyberdecksQuery, IReadOnlyList<Cyberdeck>>
{
    // Only rows that are actual cyberdecks — not upgrades, not programs. Persona must be set.
    private const string Sql = """
        SELECT id, name, BookPage AS book_page,
               Persona AS persona, Hardening AS hardening,
               Memory AS memory, Storage AS storage,
               IOSpeed AS io_speed, ResponseIncrease AS response_increase
        FROM decks
        WHERE category_tree LIKE 'Cyberdecks%'
          AND Persona IS NOT NULL AND Persona <> ''
        ORDER BY name;
        """;

    public async Task<IReadOnlyList<Cyberdeck>> HandleAsync(
        ReadCyberdecksQuery query, IDbConnection connection, IDbTransaction? transaction = null)
    {
        var rows = await connection.QueryAsync<CyberdeckRow>(Sql, transaction: transaction);

        var result = new List<Cyberdeck>();
        foreach (var row in rows)
        {
            if (!TryParseInt(row.persona, out var mpcp) || mpcp <= 0) continue;
            _ = TryParseInt(row.hardening, out var hardening);
            _ = TryParseInt(row.memory, out var memory);
            _ = TryParseInt(row.storage, out var storage);
            _ = TryParseInt(row.io_speed, out var ioSpeed);
            _ = TryParseInt(row.response_increase, out var responseIncrease);

            result.Add(new Cyberdeck
            {
                Id = row.id,
                Name = row.name ?? $"Deck #{row.id}",
                Mpcp = mpcp,
                Hardening = hardening,
                ActiveMemory = memory,
                StorageMemory = storage,
                IoSpeed = ioSpeed,
                ResponseIncrease = responseIncrease,
                PersonaBod = mpcp,
                PersonaEvasion = mpcp,
                PersonaMasking = mpcp,
                PersonaSensor = mpcp,
                Source = BookReferenceParser.TryParse(row.book_page),
            });
        }
        return result;
    }

    private static bool TryParseInt(string? text, out int value)
    {
        if (string.IsNullOrWhiteSpace(text) || text.StartsWith("?"))
        {
            value = 0;
            return false;
        }
        return int.TryParse(text, out value);
    }

    private sealed class CyberdeckRow
    {
        public int id { get; set; }
        public string? name { get; set; }
        public string? book_page { get; set; }
        public string? persona { get; set; }
        public string? hardening { get; set; }
        public string? memory { get; set; }
        public string? storage { get; set; }
        public string? io_speed { get; set; }
        public string? response_increase { get; set; }
    }
}
