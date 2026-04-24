using SR3Decker.Data.Operations;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Tests;

namespace SR3Decker.Simulation.Operations.Resolvers;

/// <summary>Intercept Data (Matrix supp. p.99). Ongoing — taps a slaved data channel.</summary>
public sealed class InterceptDataResolver : OperationResolverBase
{
    public InterceptDataResolver(MatrixTestRunner tests) : base(tests) { }
    public override SystemOperationKind Kind => SystemOperationKind.InterceptData;

    public override OperationResult Resolve(OperationContext context)
    {
        var result = ResolveGeneric(context);
        if (result.Succeeded)
        {
            context.Session.ActiveOngoingOperations.Clear();
            context.Session.ActiveOngoingOperations.Add("Intercept Data");
        }
        return result;
    }
}
