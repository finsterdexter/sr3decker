using Microsoft.Extensions.Options;
using SR3Decker.Data.Books;
using SR3Decker.Database.Connection;

namespace SR3Decker.Database.Glossary;

/// <summary>Cached singleton over <see cref="ReadRulesGlossaryQueryHandler"/>. Lookup by key.</summary>
public sealed class RulesGlossaryRepository
{
    private readonly Dictionary<string, RulesGlossaryEntry> _byKey;

    public IReadOnlyList<RulesGlossaryEntry> All { get; }

    public RulesGlossaryRepository(IOptions<DatabaseOptions> options)
        : this(new DbConnectionFactory(options), new ReadRulesGlossaryQueryHandler())
    {
    }

    internal RulesGlossaryRepository(IDbConnectionFactory factory, ReadRulesGlossaryQueryHandler handler)
    {
        using var connection = factory.CreateConnection(DatabaseName.Sr3Gen);
        All = handler.HandleAsync(new ReadRulesGlossaryQuery(), connection).GetAwaiter().GetResult();
        _byKey = All.ToDictionary(e => e.Key, StringComparer.OrdinalIgnoreCase);
    }

    public RulesGlossaryEntry? GetByKey(string key) =>
        _byKey.TryGetValue(key, out var entry) ? entry : null;

    /// <summary>Attempt a fuzzy lookup by prefix (e.g., "operation." or "ic.").</summary>
    public IEnumerable<RulesGlossaryEntry> ByPrefix(string prefix) =>
        All.Where(e => e.Key.StartsWith(prefix, StringComparison.OrdinalIgnoreCase));
}
