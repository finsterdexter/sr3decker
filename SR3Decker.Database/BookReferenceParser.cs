using SR3Decker.Data.Books;

namespace SR3Decker.Database;

/// <summary>Parses sr3gen's <c>book_page</c> text (e.g., "sr3.220", "mat.165") into a BookReference.</summary>
internal static class BookReferenceParser
{
    public static BookReference? TryParse(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return null;

        var dotIndex = raw.IndexOf('.');
        if (dotIndex <= 0) return null;

        var abbr = raw.Substring(0, dotIndex).Trim();
        var pageText = raw[(dotIndex + 1)..].Trim().TrimEnd('?').Trim();

        if (string.IsNullOrWhiteSpace(abbr)) return null;
        if (!int.TryParse(pageText, out var page)) return new BookReference(abbr, 0);

        return new BookReference(abbr, page);
    }
}
