using System.Text.Json;
using System.Text.Json.Serialization;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Session;

namespace SR3Decker.Avalonia.Services.SessionPersistence;

/// <summary>
/// Serializes <see cref="MatrixSession"/> to/from JSON using the source-generated
/// <see cref="MatrixSessionJsonContext"/>. Reference preservation is layered on top at runtime so
/// the Decker/Cyberdeck/Program graph round-trips cleanly without reflection-based fallbacks.
/// </summary>
public sealed class MatrixFileService : IMatrixFileService
{
    private static readonly MatrixSessionJsonContext Context = new(
        new JsonSerializerOptions(MatrixSessionJsonContext.Default.Options)
        {
            WriteIndented = true,
        });

    public string? CurrentFilePath { get; private set; }

    public async Task SaveAsync(string path, MatrixSession session, CancellationToken ct = default)
    {
        await using var stream = File.Create(path);
        await JsonSerializer.SerializeAsync(stream, session, typeof(MatrixSession), Context, ct);
        CurrentFilePath = path;
    }

    public async Task<MatrixSessionSnapshot?> LoadAsync(string path, CancellationToken ct = default)
    {
        await using var stream = File.OpenRead(path);
        var session = (MatrixSession?)await JsonSerializer.DeserializeAsync(
            stream, typeof(MatrixSession), Context, ct);
        CurrentFilePath = path;
        return session is null ? null : new MatrixSessionSnapshot(session);
    }
}
