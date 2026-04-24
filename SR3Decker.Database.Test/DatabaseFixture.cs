using Microsoft.Extensions.Options;
using SR3Decker.Database.Connection;

namespace SR3Decker.Database.Test;

/// <summary>
/// xUnit fixture: points the options at the sr3gen DB shipped under the test output's data/ dir
/// (propagated via SR3Decker.Database's <c>None Include</c> + CopyToOutputDirectory),
/// and gives the sidecar DB a scratch path under the test temp dir.
/// </summary>
public sealed class DatabaseFixture : IDisposable
{
    public DatabaseOptions Options { get; }
    public IOptions<DatabaseOptions> OptionsSnapshot { get; }
    public string SidecarPath { get; }

    public DatabaseFixture()
    {
        var baseDir = AppContext.BaseDirectory;
        SidecarPath = Path.Combine(baseDir, $"sr3decker_test_{Guid.NewGuid():N}.db");

        Options = new DatabaseOptions
        {
            Sr3GenDatabasePath = Path.Combine(baseDir, "data", "data_6d7b26801.db"),
            Sr3DeckerDatabasePath = SidecarPath,
        };
        OptionsSnapshot = Microsoft.Extensions.Options.Options.Create(Options);
    }

    public void Dispose()
    {
        if (File.Exists(SidecarPath))
        {
            File.Delete(SidecarPath);
        }
    }
}
