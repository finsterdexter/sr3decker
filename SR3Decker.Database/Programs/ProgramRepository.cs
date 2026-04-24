using Microsoft.Extensions.Options;
using SR3Decker.Data.Programs;
using SR3Decker.Database.Connection;

namespace SR3Decker.Database.Programs;

/// <summary>Cached singleton over <see cref="ReadProgramsQueryHandler"/>.</summary>
public sealed class ProgramRepository
{
    public IReadOnlyList<Program> All { get; }

    public ProgramRepository(IOptions<DatabaseOptions> options)
        : this(new DbConnectionFactory(options), new ReadProgramsQueryHandler())
    {
    }

    internal ProgramRepository(IDbConnectionFactory factory, ReadProgramsQueryHandler handler)
    {
        using var connection = factory.CreateConnection(DatabaseName.Sr3Gen);
        All = handler.HandleAsync(new ReadProgramsQuery(), connection).GetAwaiter().GetResult();
    }

    public IEnumerable<Program> ByType(ProgramType type) => All.Where(p => p.Type == type);

    public IEnumerable<Program> ByName(string baseName) =>
        All.Where(p => string.Equals(p.Name, baseName, StringComparison.OrdinalIgnoreCase));

    public Program? GetByNameAndRating(string baseName, int rating) =>
        All.FirstOrDefault(p => p.Rating == rating
            && string.Equals(p.Name, baseName, StringComparison.OrdinalIgnoreCase));

    public Program? GetById(int id) => All.FirstOrDefault(p => p.Id == id);

    public IEnumerable<string> DistinctProgramNames() =>
        All.Select(p => p.Name).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(n => n);
}
