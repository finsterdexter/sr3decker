using Microsoft.Extensions.Options;
using SR3Decker.Data.Books;
using SR3Decker.Database.Connection;

namespace SR3Decker.Database.Books;

/// <summary>
/// Cached singleton over <see cref="ReadBooksQueryHandler"/>. Exposes a case-insensitive
/// abbreviation lookup so <see cref="BookReference"/> citations can resolve to full titles.
/// </summary>
public sealed class BookRepository
{
    private readonly Dictionary<string, BookEntry> _byAbbr;

    public IReadOnlyList<BookEntry> All { get; }

    public BookRepository(IOptions<DatabaseOptions> options)
        : this(new DbConnectionFactory(options), new ReadBooksQueryHandler())
    {
    }

    internal BookRepository(IDbConnectionFactory factory, ReadBooksQueryHandler handler)
    {
        using var connection = factory.CreateConnection(DatabaseName.Sr3Gen);
        All = handler.HandleAsync(new ReadBooksQuery(), connection).GetAwaiter().GetResult();
        _byAbbr = All.ToDictionary(b => b.Abbreviation, StringComparer.OrdinalIgnoreCase);
    }

    public BookEntry? GetByAbbreviation(string abbr) =>
        _byAbbr.TryGetValue(abbr, out var book) ? book : null;

    /// <summary>
    /// Formats a <see cref="BookReference"/> as "Full Title p.NN" when the abbreviation resolves,
    /// falling back to the short form if not found.
    /// </summary>
    public string Format(BookReference reference)
    {
        if (reference is null) throw new ArgumentNullException(nameof(reference));
        var book = GetByAbbreviation(reference.BookAbbreviation);
        return book is null
            ? reference.ToString()
            : reference.Page > 0 ? $"{book.Title} p.{reference.Page}" : book.Title;
    }

    public IEnumerable<BookEntry> DefaultBooks() => All.Where(b => b.LoadAsDefault);
}
