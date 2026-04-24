namespace SR3Decker.Avalonia.Services.Sr3GenImport;

/// <summary>Loads a character's cyberdeck + program loadout from an sr3gen save file.</summary>
public interface ISr3GenImportService
{
    Task<Sr3GenImportResult> ImportAsync(string filePath, CancellationToken ct = default);
}
