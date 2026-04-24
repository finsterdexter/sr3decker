using Microsoft.Extensions.Options;
using SR3Decker.Data.Deck;
using SR3Decker.Database.Connection;

namespace SR3Decker.Database.Decks;

/// <summary>Cached singleton over <see cref="ReadCyberdecksQueryHandler"/>.</summary>
public sealed class CyberdeckRepository
{
    public IReadOnlyList<Cyberdeck> All { get; }

    public CyberdeckRepository(IOptions<DatabaseOptions> options)
        : this(new DbConnectionFactory(options), new ReadCyberdecksQueryHandler())
    {
    }

    internal CyberdeckRepository(IDbConnectionFactory factory, ReadCyberdecksQueryHandler handler)
    {
        using var connection = factory.CreateConnection(DatabaseName.Sr3Gen);
        All = handler.HandleAsync(new ReadCyberdecksQuery(), connection).GetAwaiter().GetResult();
    }

    public Cyberdeck? GetById(int id) => All.FirstOrDefault(d => d.Id == id);
    public Cyberdeck? GetByName(string name) =>
        All.FirstOrDefault(d => string.Equals(d.Name, name, StringComparison.OrdinalIgnoreCase));
}
