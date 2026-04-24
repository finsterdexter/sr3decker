using SR3Decker.Data.Operations;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Tests;

namespace SR3Decker.Simulation.Operations.Resolvers;

/// <summary>Trace MXP Address (Matrix supp. p.101). Ongoing — accumulates trace progress on the target.</summary>
public sealed class TraceMxpAddressResolver : OperationResolverBase
{
    public TraceMxpAddressResolver(MatrixTestRunner tests) : base(tests) { }
    public override SystemOperationKind Kind => SystemOperationKind.TraceMxpAddress;

    public override OperationResult Resolve(OperationContext context)
    {
        var result = ResolveGeneric(context);
        if (result.Succeeded && result.MatrixRoll is { } roll)
        {
            context.Session.RealWorldTraceProgress += roll.Successes;
            context.Session.ActiveOngoingOperations.Clear();
            context.Session.ActiveOngoingOperations.Add("Trace MXP Address");
        }
        return result;
    }
}
