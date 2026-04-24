using System.Diagnostics;
using SR3Decker.Data.Books;

namespace SR3Decker.Avalonia.Services.Rulebook;

/// <summary>
/// Default <see cref="IRulebookLinkService"/>: maps known book abbreviations to PDFs under
/// <c>docs/</c> in the app's base directory and opens them with the OS-default viewer.
/// </summary>
public sealed class RulebookLinkService : IRulebookLinkService
{
    private readonly Dictionary<string, string> _abbrToFile =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["sr3"] = "FnPr-SR_RPG3rdEdition.pdf",
            ["mat"] = "FnPr-SR_Matrix.pdf",
            ["matrix"] = "FnPr-SR_Matrix.pdf",
        };

    public bool HasLink(BookReference? reference) =>
        reference is not null
        && _abbrToFile.ContainsKey(reference.BookAbbreviation)
        && File.Exists(ResolvePath(reference.BookAbbreviation));

    public void Open(BookReference reference)
    {
        if (reference is null) throw new ArgumentNullException(nameof(reference));
        if (!_abbrToFile.TryGetValue(reference.BookAbbreviation, out _))
            throw new InvalidOperationException($"No rulebook PDF mapped for '{reference.BookAbbreviation}'.");

        var path = ResolvePath(reference.BookAbbreviation);
        if (!File.Exists(path))
            throw new FileNotFoundException($"Rulebook PDF not found at {path}.", path);

        Process.Start(new ProcessStartInfo { FileName = path, UseShellExecute = true });
    }

    private string ResolvePath(string abbr)
    {
        var file = _abbrToFile[abbr];
        var baseDir = AppDomain.CurrentDomain.BaseDirectory;
        var direct = Path.Combine(baseDir, "docs", file);
        if (File.Exists(direct)) return direct;

        // Dev-time fallback: walk up toward the repo root looking for docs/.
        var dir = new DirectoryInfo(baseDir);
        while (dir is not null)
        {
            var candidate = Path.Combine(dir.FullName, "docs", file);
            if (File.Exists(candidate)) return candidate;
            dir = dir.Parent;
        }
        return direct;
    }
}
