using System.Data;
using System.Reflection;
using Dapper;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Options;

namespace SR3Decker.Database.Connection;

/// <summary>
/// Creates or upgrades the sr3decker sidecar SQLite DB at app start.
/// Schema + seed live as embedded SQL resources in this assembly; the initializer
/// runs each one in order if the DB file is missing or the schema_version is out of date.
/// </summary>
public sealed class SidecarDatabaseInitializer
{
    /// <summary>Current schema version — bump when a new migration is added.</summary>
    public const int CurrentSchemaVersion = 5;

    private readonly DatabaseOptions _options;

    public SidecarDatabaseInitializer(IOptions<DatabaseOptions> options)
    {
        _options = options.Value;
    }

    /// <summary>Ensures the sidecar DB file exists and is at <see cref="CurrentSchemaVersion"/>.</summary>
    public void EnsureReady()
    {
        var path = _options.Sr3DeckerDatabasePath;
        var directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        using var connection = new SqliteConnection($"Data Source={path}");
        connection.Open();

        var existingVersion = TryReadVersion(connection);
        if (existingVersion == CurrentSchemaVersion)
        {
            return;
        }

        // For schema_version drift: drop known tables and reapply. Simpler than selective migrations
        // while the sidecar data is still small. Revisit when real user data starts living here.
        ResetKnownTables(connection);

        foreach (var sql in LoadSchemaSqlInOrder())
        {
            connection.Execute(sql);
        }
    }

    private static int? TryReadVersion(IDbConnection connection)
    {
        try
        {
            return connection.QueryFirstOrDefault<int?>("SELECT version FROM schema_version LIMIT 1;");
        }
        catch (SqliteException)
        {
            return null;
        }
    }

    private static void ResetKnownTables(IDbConnection connection)
    {
        // Order matters only if foreign keys are enforced; we use IF EXISTS.
        connection.Execute("""
            DROP TABLE IF EXISTS scenarios;
            DROP TABLE IF EXISTS sheaf_templates;
            DROP TABLE IF EXISTS host_templates;
            DROP TABLE IF EXISTS grids;
            DROP TABLE IF EXISTS system_operations;
            DROP TABLE IF EXISTS system_colors;
            DROP TABLE IF EXISTS jackpoint_values;
            DROP TABLE IF EXISTS damage_codes;
            DROP TABLE IF EXISTS schema_version;
            """);
    }

    private static IEnumerable<string> LoadSchemaSqlInOrder()
    {
        var assembly = typeof(SidecarDatabaseInitializer).Assembly;
        var resourceNames = assembly.GetManifestResourceNames()
            .Where(n => n.EndsWith(".sql", StringComparison.OrdinalIgnoreCase))
            .OrderBy(n => n, StringComparer.OrdinalIgnoreCase);

        foreach (var name in resourceNames)
        {
            using var stream = assembly.GetManifestResourceStream(name)
                ?? throw new InvalidOperationException($"Embedded resource {name} not found.");
            using var reader = new StreamReader(stream);
            yield return reader.ReadToEnd();
        }
    }
}
