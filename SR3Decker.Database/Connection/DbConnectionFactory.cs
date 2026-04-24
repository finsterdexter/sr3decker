using System.Data;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Options;

namespace SR3Decker.Database.Connection;

/// <summary>
/// Default <see cref="IDbConnectionFactory"/> — produces open SQLite connections to either the
/// sr3gen shared DB or the sr3decker sidecar DB using the paths in <see cref="DatabaseOptions"/>.
/// </summary>
public sealed class DbConnectionFactory : IDbConnectionFactory
{
    private readonly DatabaseOptions _options;

    public DbConnectionFactory(IOptions<DatabaseOptions> options)
    {
        _options = options.Value;
    }

    public IDbConnection CreateConnection(DatabaseName name)
    {
        var path = name switch
        {
            DatabaseName.Sr3Gen => _options.Sr3GenDatabasePath,
            DatabaseName.Sr3Decker => _options.Sr3DeckerDatabasePath,
            _ => throw new ArgumentOutOfRangeException(nameof(name), name, "Unknown database."),
        };
        var connection = new SqliteConnection($"Data Source={path}");
        connection.Open();
        return connection;
    }
}
