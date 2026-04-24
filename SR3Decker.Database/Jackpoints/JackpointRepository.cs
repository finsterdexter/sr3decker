using Microsoft.Extensions.Options;
using SR3Decker.Database.Connection;

namespace SR3Decker.Database.Jackpoints;

/// <summary>Cached singleton over <see cref="ReadJackpointValuesQueryHandler"/>.</summary>
public sealed class JackpointRepository
{
    public IReadOnlyList<JackpointValue> All { get; }

    public JackpointRepository(
        IOptions<DatabaseOptions> options,
        SidecarDatabaseInitializer initializer)
        : this(new DbConnectionFactory(options), initializer, new ReadJackpointValuesQueryHandler())
    {
    }

    internal JackpointRepository(
        IDbConnectionFactory factory,
        SidecarDatabaseInitializer initializer,
        ReadJackpointValuesQueryHandler handler)
    {
        initializer.EnsureReady();
        using var connection = factory.CreateConnection(DatabaseName.Sr3Decker);
        All = handler.HandleAsync(new ReadJackpointValuesQuery(), connection).GetAwaiter().GetResult();
    }
}
