using System.Data;
using Dapper;
using SR3Decker.Data.Gear;

namespace SR3Decker.Database.Gear;

/// <summary>Reads the full <c>gear_electronics ⋈ gear</c> join.</summary>
public sealed record ReadElectronicsGearQuery : IQuery<IReadOnlyList<ElectronicsGearEntry>>;

public sealed class ReadElectronicsGearQueryHandler
    : IQueryHandler<ReadElectronicsGearQuery, IReadOnlyList<ElectronicsGearEntry>>
{
    private const string Sql = """
        SELECT ge.id             AS id,
               ge.gear_id        AS gear_id,
               g.name            AS gear_name,
               g.category_tree   AS gear_category_tree,
               ge.mag            AS mag,
               ge.type           AS type,
               ge.rating         AS rating,
               ge.memory         AS memory,
               ge.form           AS form,
               ge.eccm           AS eccm,
               ge.data_encrypt   AS data_encrypt,
               ge.comm_encrypt   AS comm_encrypt,
               ge.legal          AS legal,
               g.book_page       AS book_page
        FROM gear_electronics ge
        JOIN gear g ON g.id = ge.gear_id
        ORDER BY g.category_tree, g.name;
        """;

    public async Task<IReadOnlyList<ElectronicsGearEntry>> HandleAsync(
        ReadElectronicsGearQuery query,
        IDbConnection connection,
        IDbTransaction? transaction = null)
    {
        var rows = await connection.QueryAsync<ElectronicsRow>(Sql, transaction: transaction);

        var result = new List<ElectronicsGearEntry>();
        foreach (var row in rows)
        {
            if (string.IsNullOrWhiteSpace(row.gear_name)) continue;
            result.Add(new ElectronicsGearEntry
            {
                Id = row.id,
                GearId = row.gear_id,
                GearName = row.gear_name,
                GearCategoryTree = row.gear_category_tree,
                Mag = Normalize(row.mag),
                Type = Normalize(row.type),
                Rating = Normalize(row.rating),
                Memory = Normalize(row.memory),
                Form = Normalize(row.form),
                Eccm = Normalize(row.eccm),
                DataEncryption = Normalize(row.data_encrypt),
                CommEncryption = Normalize(row.comm_encrypt),
                Legal = Normalize(row.legal),
                Source = BookReferenceParser.TryParse(row.book_page),
            });
        }
        return result;
    }

    private static string? Normalize(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private sealed class ElectronicsRow
    {
        public int id { get; set; }
        public int gear_id { get; set; }
        public string? gear_name { get; set; }
        public string? gear_category_tree { get; set; }
        public string? mag { get; set; }
        public string? type { get; set; }
        public string? rating { get; set; }
        public string? memory { get; set; }
        public string? form { get; set; }
        public string? eccm { get; set; }
        public string? data_encrypt { get; set; }
        public string? comm_encrypt { get; set; }
        public string? legal { get; set; }
        public string? book_page { get; set; }
    }
}
