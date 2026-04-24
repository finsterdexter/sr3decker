using System.Data;

namespace SR3Decker.Database.Connection;

/// <summary>
/// Opens connections to one of the project's SQLite databases. Repositories depend on this
/// interface so tests can substitute in-memory / alternate connection strategies.
/// </summary>
public interface IDbConnectionFactory
{
    IDbConnection CreateConnection(DatabaseName name);
}
