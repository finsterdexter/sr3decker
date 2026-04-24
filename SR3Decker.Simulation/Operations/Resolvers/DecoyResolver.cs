using SR3Decker.Data.Operations;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Tests;

namespace SR3Decker.Simulation.Operations.Resolvers;

/// <summary>Decoy (Matrix supp. p.98). Ongoing operation — tracks an active decoy entry on the session.</summary>
public sealed class DecoyResolver : OperationResolverBase
{
    public DecoyResolver(MatrixTestRunner tests) : base(tests) { }
    public override SystemOperationKind Kind => SystemOperationKind.Decoy;

    public override OperationResult Resolve(OperationContext context)
    {
        var result = ResolveGeneric(context);
        if (result.Succeeded)
        {
            context.Session.ActiveOngoingOperations.Clear();
            context.Session.ActiveOngoingOperations.Add("Decoy");
        }
        return result;
    }
}
