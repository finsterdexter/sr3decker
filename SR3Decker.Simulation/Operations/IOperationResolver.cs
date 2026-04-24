using SR3Decker.Data.Operations;

namespace SR3Decker.Simulation.Operations;

/// <summary>Strategy interface — one impl per operation kind, or a generic fallback.</summary>
public interface IOperationResolver
{
    /// <summary>The enum value(s) this resolver handles. Empty means "fallback — handle any".</summary>
    IReadOnlyCollection<SystemOperationKind> Handles { get; }

    OperationResult Resolve(OperationContext context);
}
