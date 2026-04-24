using Microsoft.Extensions.Options;
using SR3Decker.Database.Connection;

namespace SR3Decker.Database.Grids;

/// <summary>Cached singleton over <see cref="ReadGridsQueryHandler"/>.</summary>
public sealed class GridRepository
{
    public IReadOnlyList<SR3Decker.Data.Grids.Grid> All { get; }

    public GridRepository(
        IOptions<DatabaseOptions> options,
        SidecarDatabaseInitializer initializer)
        : this(new DbConnectionFactory(options), initializer, new ReadGridsQueryHandler())
    {
    }

    internal GridRepository(
        IDbConnectionFactory factory,
        SidecarDatabaseInitializer initializer,
        ReadGridsQueryHandler handler)
    {
        initializer.EnsureReady();
        using var connection = factory.CreateConnection(DatabaseName.Sr3Decker);
        All = handler.HandleAsync(new ReadGridsQuery(), connection).GetAwaiter().GetResult();
    }

    public SR3Decker.Data.Grids.Grid? GetByName(string name) =>
        All.FirstOrDefault(g => g.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
}
