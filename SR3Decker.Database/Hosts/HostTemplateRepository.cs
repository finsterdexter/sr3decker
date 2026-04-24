using Microsoft.Extensions.Options;
using SR3Decker.Database.Connection;

namespace SR3Decker.Database.Hosts;

/// <summary>Cached singleton over <see cref="ReadHostTemplatesQueryHandler"/>.</summary>
public sealed class HostTemplateRepository
{
    public IReadOnlyList<HostTemplate> All { get; }

    public HostTemplateRepository(
        IOptions<DatabaseOptions> options,
        SidecarDatabaseInitializer initializer)
        : this(new DbConnectionFactory(options), initializer, new ReadHostTemplatesQueryHandler())
    {
    }

    internal HostTemplateRepository(
        IDbConnectionFactory factory,
        SidecarDatabaseInitializer initializer,
        ReadHostTemplatesQueryHandler handler)
    {
        initializer.EnsureReady();
        using var connection = factory.CreateConnection(DatabaseName.Sr3Decker);
        All = handler.HandleAsync(new ReadHostTemplatesQuery(), connection).GetAwaiter().GetResult();
    }

    public HostTemplate? GetById(int id) => All.FirstOrDefault(h => h.Id == id);
}
