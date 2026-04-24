using System.Data;
using Dapper;
using SR3Decker.Data.Books;
using SR3Decker.Data.Hosts;
using SR3Decker.Data.Ic;

namespace SR3Decker.Database.Hosts;

/// <summary>A host template — the shape a user can instantiate as the "current host" in a session.</summary>
public sealed record HostTemplate
{
    public required int Id { get; init; }
    public required Host Host { get; init; }
    public string? Description { get; init; }
}

public sealed record ReadHostTemplatesQuery : IQuery<IReadOnlyList<HostTemplate>>;

public sealed class ReadHostTemplatesQueryHandler
    : IQueryHandler<ReadHostTemplatesQuery, IReadOnlyList<HostTemplate>>
{
    private const string HostSql = """
        SELECT id, name, color, security_rating,
               access_rating, control_rating, index_rating, files_rating, slave_rating,
               description, book_abbr, page
        FROM host_templates
        ORDER BY security_rating, name;
        """;

    private const string SheafSql = """
        SELECT host_template_id, tally_trigger, action, ic_type, ic_rating, notes
        FROM sheaf_templates
        ORDER BY host_template_id, tally_trigger;
        """;

    public async Task<IReadOnlyList<HostTemplate>> HandleAsync(
        ReadHostTemplatesQuery query, IDbConnection connection, IDbTransaction? transaction = null)
    {
        var hostRows = (await connection.QueryAsync<HostRow>(HostSql, transaction: transaction)).ToList();
        var sheafRows = (await connection.QueryAsync<SheafRow>(SheafSql, transaction: transaction)).ToList();

        var result = new List<HostTemplate>();
        foreach (var hostRow in hostRows)
        {
            if (!Enum.TryParse<SystemColor>(hostRow.color, out var color)) continue;

            var subsystems = new[]
            {
                new SubsystemRating(Subsystem.Access, color, hostRow.access_rating),
                new SubsystemRating(Subsystem.Control, color, hostRow.control_rating),
                new SubsystemRating(Subsystem.Index, color, hostRow.index_rating),
                new SubsystemRating(Subsystem.Files, color, hostRow.files_rating),
                new SubsystemRating(Subsystem.Slave, color, hostRow.slave_rating),
            };

            var steps = sheafRows
                .Where(s => s.host_template_id == hostRow.id)
                .Select(BuildStep)
                .Where(s => s is not null)
                .Cast<SheafStep>()
                .ToList();

            BookReference? source = null;
            if (!string.IsNullOrWhiteSpace(hostRow.book_abbr) && hostRow.page is { } page)
            {
                source = new BookReference(hostRow.book_abbr, page);
            }

            var host = new Host
            {
                Id = hostRow.id,
                Name = hostRow.name,
                Color = color,
                SecurityRating = hostRow.security_rating,
                Subsystems = subsystems,
                Sheaf = new SecuritySheaf { Steps = steps },
                Source = source,
                Description = hostRow.description,
            };

            result.Add(new HostTemplate
            {
                Id = hostRow.id,
                Host = host,
                Description = hostRow.description,
            });
        }
        return result;
    }

    private static SheafStep? BuildStep(SheafRow row)
    {
        if (!Enum.TryParse<SheafAction>(row.action, out var action)) return null;

        IcType? icType = null;
        if (!string.IsNullOrWhiteSpace(row.ic_type)
            && Enum.TryParse<IcType>(row.ic_type, out var parsedIcType))
        {
            icType = parsedIcType;
        }

        return new SheafStep
        {
            TallyTrigger = row.tally_trigger,
            Action = action,
            IcType = icType,
            IcRating = row.ic_rating,
            Notes = row.notes,
        };
    }

    private sealed class HostRow
    {
        public int id { get; set; }
        public string name { get; set; } = "";
        public string color { get; set; } = "";
        public int security_rating { get; set; }
        public int access_rating { get; set; }
        public int control_rating { get; set; }
        public int index_rating { get; set; }
        public int files_rating { get; set; }
        public int slave_rating { get; set; }
        public string? description { get; set; }
        public string? book_abbr { get; set; }
        public int? page { get; set; }
    }

    private sealed class SheafRow
    {
        public int host_template_id { get; set; }
        public int tally_trigger { get; set; }
        public string action { get; set; } = "";
        public string? ic_type { get; set; }
        public int? ic_rating { get; set; }
        public string? notes { get; set; }
    }
}
