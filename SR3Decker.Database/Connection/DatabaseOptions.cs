namespace SR3Decker.Database.Connection;

/// <summary>
/// Paths for the two SQLite databases sr3decker reads.
/// Both default to files under a local <c>data/</c> directory relative to the app binary.
/// </summary>
public sealed class DatabaseOptions
{
    /// <summary>Path to the sr3gen SQLite DB (shared canonical SR3 rule data).</summary>
    public string Sr3GenDatabasePath { get; set; } = Path.Combine("data", "data_6d7b26801.db");

    /// <summary>Path to the sr3decker sidecar DB (System Operations, host templates, sheaves, …).</summary>
    public string Sr3DeckerDatabasePath { get; set; } = Path.Combine("data", "sr3decker.db");
}
