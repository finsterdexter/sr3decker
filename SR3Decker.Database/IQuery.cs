using System.Data;

namespace SR3Decker.Database;

/// <summary>Marker for a CQRS query that returns <typeparamref name="TResult"/>.</summary>
public interface IQuery<TResult>
{
}

/// <summary>Handler for a single <see cref="IQuery{TResult}"/> type.</summary>
public interface IQueryHandler<in TQuery, TResult> where TQuery : IQuery<TResult>
{
    Task<TResult> HandleAsync(TQuery query, IDbConnection connection, IDbTransaction? transaction = null);
}
