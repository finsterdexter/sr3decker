using SR3Decker.Data.Session;

namespace SR3Decker.Avalonia.Services.SessionPersistence;

/// <summary>Save/load the current matrix session to/from JSON on disk.</summary>
public interface IMatrixFileService
{
    string? CurrentFilePath { get; }
    Task SaveAsync(string path, MatrixSession session, CancellationToken ct = default);
    Task<MatrixSessionSnapshot?> LoadAsync(string path, CancellationToken ct = default);
}

/// <summary>Raw load result. Caller decides how to re-hydrate a live session from it.</summary>
public sealed record MatrixSessionSnapshot(MatrixSession Session);
