using Microsoft.Extensions.Options;
using SR3Decker.Data.Deck;
using SR3Decker.Database.Connection;

namespace SR3Decker.Database.Decks;

/// <summary>Cached singleton over <see cref="ReadCyberdeckAdditionsQueryHandler"/>.</summary>
public sealed class CyberdeckAdditionRepository
{
    public IReadOnlyList<CyberdeckAddition> All { get; }

    public CyberdeckAdditionRepository(IOptions<DatabaseOptions> options)
        : this(new DbConnectionFactory(options), new ReadCyberdeckAdditionsQueryHandler())
    {
    }

    internal CyberdeckAdditionRepository(IDbConnectionFactory factory, ReadCyberdeckAdditionsQueryHandler handler)
    {
        using var connection = factory.CreateConnection(DatabaseName.Sr3Gen);
        All = handler.HandleAsync(new ReadCyberdeckAdditionsQuery(), connection).GetAwaiter().GetResult();
    }

    public IEnumerable<CyberdeckAddition> ByCategory(string category) =>
        All.Where(a => string.Equals(a.Category, category, StringComparison.OrdinalIgnoreCase));

    public IEnumerable<string> DistinctCategories() =>
        All.Select(a => a.Category).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(c => c);
}
