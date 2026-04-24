using SR3Decker.Data.Operations;

namespace SR3Decker.Simulation.Operations;

/// <summary>
/// Maps each <see cref="SystemOperationKind"/> to its resolver. Every enum value must have
/// at least one registered resolver — startup throws if any are missing.
/// </summary>
public sealed class OperationRegistry
{
    private readonly Dictionary<SystemOperationKind, IOperationResolver> _byKind = new();

    public OperationRegistry(IEnumerable<IOperationResolver> resolvers)
    {
        foreach (var resolver in resolvers)
        {
            foreach (var kind in resolver.Handles)
            {
                _byKind[kind] = resolver;
            }
        }

        var missing = Enum.GetValues<SystemOperationKind>()
            .Where(k => !_byKind.ContainsKey(k))
            .ToList();
        if (missing.Count > 0)
        {
            throw new InvalidOperationException(
                "Missing operation resolvers for: " + string.Join(", ", missing));
        }
    }

    public IOperationResolver Resolve(SystemOperationKind kind) =>
        _byKind.TryGetValue(kind, out var resolver)
            ? resolver
            : throw new InvalidOperationException($"No resolver registered for {kind}.");
}
