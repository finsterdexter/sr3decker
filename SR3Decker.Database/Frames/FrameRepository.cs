using Microsoft.Extensions.Options;
using SR3Decker.Data.Frames;
using SR3Decker.Database.Connection;

namespace SR3Decker.Database.Frames;

/// <summary>Cached singleton over <see cref="ReadFramesQueryHandler"/>.</summary>
public sealed class FrameRepository
{
    public IReadOnlyList<FrameDefinition> All { get; }

    public FrameRepository(IOptions<DatabaseOptions> options)
        : this(new DbConnectionFactory(options), new ReadFramesQueryHandler())
    {
    }

    internal FrameRepository(IDbConnectionFactory factory, ReadFramesQueryHandler handler)
    {
        using var connection = factory.CreateConnection(DatabaseName.Sr3Gen);
        All = handler.HandleAsync(new ReadFramesQuery(), connection).GetAwaiter().GetResult();
    }

    public IEnumerable<FrameDefinition> ByType(FrameType type) => All.Where(f => f.Type == type);

    public FrameDefinition? GetByTypeAndRating(FrameType type, int rating) =>
        All.FirstOrDefault(f => f.Type == type && f.Rating == rating);
}
