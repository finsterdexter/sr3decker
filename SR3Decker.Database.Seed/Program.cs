using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Options;
using SR3Decker.Database.Connection;

namespace SR3Decker.Database.Seed;

/// <summary>
/// Rebuilds SR3Decker.Database/data/sr3decker.db from the embedded SQL schema + seed resources.
/// Invoke with: <c>dotnet run --project SR3Decker.Database.Seed</c>. Commit the produced .db file.
/// </summary>
internal static class Program
{
    public static int Main(string[] args)
    {
        var outputPath = args.Length > 0
            ? args[0]
            : Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..",
                "SR3Decker.Database", "data", "sr3decker.db");
        outputPath = Path.GetFullPath(outputPath);

        Console.WriteLine($"Seeding sidecar DB → {outputPath}");
        var directory = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);

        if (File.Exists(outputPath))
        {
            File.Delete(outputPath);
        }

        // Run the initializer against the resolved path — creates tables and seeds rows.
        var options = Options.Create(new DatabaseOptions
        {
            Sr3DeckerDatabasePath = outputPath,
        });
        var initializer = new SidecarDatabaseInitializer(options);
        initializer.EnsureReady();

        // Sanity-check by counting rows in the seeded tables.
        using var connection = new SqliteConnection($"Data Source={outputPath}");
        connection.Open();
        var tables = new[] { "system_operations", "host_templates", "sheaf_templates",
            "jackpoint_values", "damage_codes", "system_colors" };
        foreach (var table in tables)
        {
            using var cmd = connection.CreateCommand();
            cmd.CommandText = $"SELECT COUNT(*) FROM {table};";
            var count = Convert.ToInt32(cmd.ExecuteScalar());
            Console.WriteLine($"  {table}: {count} rows");
        }

        Console.WriteLine($"Done. Commit {outputPath} to capture the prebuilt sidecar.");
        return 0;
    }
}
