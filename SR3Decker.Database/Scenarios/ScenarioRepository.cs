using Microsoft.Extensions.Options;
using SR3Decker.Data.Grids;
using SR3Decker.Data.Hosts;
using SR3Decker.Data.Scenarios;
using SR3Decker.Database.Connection;
using SR3Decker.Database.Hosts;

namespace SR3Decker.Database.Scenarios;

/// <summary>Cached singleton over <see cref="ReadScenariosQueryHandler"/>.</summary>
public sealed class ScenarioRepository
{
    public IReadOnlyList<MatrixScenario> All { get; }

    public ScenarioRepository(
        IOptions<DatabaseOptions> options,
        SidecarDatabaseInitializer initializer,
        HostTemplateRepository hosts)
        : this(new DbConnectionFactory(options), initializer, new ReadScenariosQueryHandler(), hosts)
    {
    }

    internal ScenarioRepository(
        IDbConnectionFactory factory,
        SidecarDatabaseInitializer initializer,
        ReadScenariosQueryHandler handler,
        HostTemplateRepository hosts)
    {
        initializer.EnsureReady();
        using var connection = factory.CreateConnection(DatabaseName.Sr3Decker);
        var rows = handler.HandleAsync(new ReadScenariosQuery(), connection).GetAwaiter().GetResult();

        var scenarios = new List<MatrixScenario>();
        foreach (var row in rows)
        {
            var host = hosts.GetById(row.host_template_id);
            if (host is null) continue;
            if (!Enum.TryParse<SystemColor>(row.entry_ltg_color, out var ltgColor)) continue;
            if (!Enum.TryParse<JackpointType>(row.default_jackpoint_type, out var jpType)) continue;

            scenarios.Add(new MatrixScenario
            {
                Name = row.name,
                Description = row.description,
                Host = host.Host,
                EntryLtgName = row.entry_ltg_name,
                EntryLtgColor = ltgColor,
                EntryLtgRating = row.entry_ltg_rating,
                DefaultJackpointName = row.default_jackpoint_name,
                DefaultJackpointType = jpType,
                DefaultJackpointValue = row.default_jackpoint_value,
            });
        }

        All = scenarios;
    }
}
