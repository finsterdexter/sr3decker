using SR3Decker.Data.Books;

namespace SR3Decker.Avalonia.Services.Rulebook;

/// <summary>
/// Plan P7.8 — resolves a <see cref="BookReference"/> to a clickable action: open the
/// associated rulebook PDF at the cited page in the OS-default PDF reader. Abbreviations
/// map to files under <c>docs/</c>.
/// </summary>
public interface IRulebookLinkService
{
    bool HasLink(BookReference? reference);
    void Open(BookReference reference);
}
