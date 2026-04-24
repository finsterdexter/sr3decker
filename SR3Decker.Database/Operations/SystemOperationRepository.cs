using Microsoft.Extensions.Options;
using SR3Decker.Data.Operations;
using SR3Decker.Database.Connection;

namespace SR3Decker.Database.Operations;

/// <summary>Cached singleton over <see cref="ReadSystemOperationsQueryHandler"/>.</summary>
public sealed class SystemOperationRepository
{
    public IReadOnlyList<SystemOperationSpec> All { get; }

    public SystemOperationRepository(
        IOptions<DatabaseOptions> options,
        SidecarDatabaseInitializer initializer)
        : this(new DbConnectionFactory(options), initializer, new ReadSystemOperationsQueryHandler())
    {
    }

    internal SystemOperationRepository(
        IDbConnectionFactory factory,
        SidecarDatabaseInitializer initializer,
        ReadSystemOperationsQueryHandler handler)
    {
        initializer.EnsureReady();
        using var connection = factory.CreateConnection(DatabaseName.Sr3Decker);
        All = handler.HandleAsync(new ReadSystemOperationsQuery(), connection).GetAwaiter().GetResult();
    }

    public SystemOperationSpec? GetByKind(SystemOperationKind kind) =>
        All.FirstOrDefault(op => op.Kind == kind);
}
