using Microsoft.Extensions.Options;
using SR3Decker.Data.Worms;
using SR3Decker.Database.Connection;

namespace SR3Decker.Database.Worms;

/// <summary>Cached singleton over <see cref="ReadWormsQueryHandler"/>.</summary>
public sealed class WormRepository
{
    public IReadOnlyList<WormDefinition> All { get; }

    public WormRepository(IOptions<DatabaseOptions> options)
        : this(new DbConnectionFactory(options), new ReadWormsQueryHandler())
    {
    }

    internal WormRepository(IDbConnectionFactory factory, ReadWormsQueryHandler handler)
    {
        using var connection = factory.CreateConnection(DatabaseName.Sr3Gen);
        All = handler.HandleAsync(new ReadWormsQuery(), connection).GetAwaiter().GetResult();
    }

    public IEnumerable<WormDefinition> ByType(WormType type) => All.Where(w => w.Type == type);

    public WormDefinition? GetByTypeAndRating(WormType type, int rating) =>
        All.FirstOrDefault(w => w.Type == type && w.Rating == rating);
}
