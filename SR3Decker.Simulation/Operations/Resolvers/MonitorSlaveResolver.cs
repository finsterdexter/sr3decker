using SR3Decker.Data.Operations;
using SR3Decker.Simulation.Tests;

namespace SR3Decker.Simulation.Operations.Resolvers;

public sealed class MonitorSlaveResolver : OperationResolverBase
{
    public MonitorSlaveResolver(MatrixTestRunner tests) : base(tests) { }
    public override SystemOperationKind Kind => SystemOperationKind.MonitorSlave;

    public override OperationResult Resolve(OperationContext context)
    {
        var result = ResolveGeneric(context);
        if (result.Succeeded)
        {
            context.Session.ActiveOngoingOperations.Clear();
            context.Session.ActiveOngoingOperations.Add("Monitor Slave");
        }
        return result;
    }
}
