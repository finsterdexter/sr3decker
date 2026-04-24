using Microsoft.Extensions.Options;
using SR3Decker.Data.Hosts;
using SR3Decker.Database.Connection;

namespace SR3Decker.Database.Hosts;

/// <summary>Cached singleton over <see cref="ReadSystemColorsQueryHandler"/>.</summary>
public sealed class SystemColorRepository
{
    public IReadOnlyList<SystemColorBand> All { get; }

    public SystemColorRepository(
        IOptions<DatabaseOptions> options,
        SidecarDatabaseInitializer initializer)
        : this(new DbConnectionFactory(options), initializer, new ReadSystemColorsQueryHandler())
    {
    }

    internal SystemColorRepository(
        IDbConnectionFactory factory,
        SidecarDatabaseInitializer initializer,
        ReadSystemColorsQueryHandler handler)
    {
        initializer.EnsureReady();
        using var connection = factory.CreateConnection(DatabaseName.Sr3Decker);
        All = handler.HandleAsync(new ReadSystemColorsQuery(), connection).GetAwaiter().GetResult();
    }

    public SystemColorBand? GetByColor(SystemColor color) =>
        All.FirstOrDefault(b => b.Color == color);

    public SystemColor ClassifyRating(int rating)
    {
        var band = All.FirstOrDefault(b => rating >= b.MinRating && rating <= b.MaxRating);
        return band?.Color ?? SystemColor.Red;
    }
}
