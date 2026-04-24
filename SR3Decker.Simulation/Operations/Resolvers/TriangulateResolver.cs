using SR3Decker.Data.Operations;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Tests;

namespace SR3Decker.Simulation.Operations.Resolvers;

/// <summary>Triangulate (Matrix supp. p.101). Ongoing — accumulates real-world-location progress.</summary>
public sealed class TriangulateResolver : OperationResolverBase
{
    public TriangulateResolver(MatrixTestRunner tests) : base(tests) { }
    public override SystemOperationKind Kind => SystemOperationKind.Triangulate;

    public override OperationResult Resolve(OperationContext context)
    {
        var result = ResolveGeneric(context);
        if (result.Succeeded && result.MatrixRoll is { } roll)
        {
            context.Session.RealWorldTraceProgress += roll.Successes;
            context.Session.ActiveOngoingOperations.Clear();
            context.Session.ActiveOngoingOperations.Add("Triangulate");
        }
        return result;
    }
}
