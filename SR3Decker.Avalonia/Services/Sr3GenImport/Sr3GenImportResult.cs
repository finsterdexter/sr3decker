using SR3Decker.Data.Decker;

namespace SR3Decker.Avalonia.Services.Sr3GenImport;

/// <summary>Outcome of an sr3gen character-save import.</summary>
public sealed record Sr3GenImportResult
{
    public Decker? Decker { get; init; }
    public IReadOnlyList<string> Warnings { get; init; } = Array.Empty<string>();
    public bool Succeeded => Decker is not null;
}
