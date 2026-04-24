using SR3Decker.Data.Operations;
using SR3Decker.Simulation.Tests;

namespace SR3Decker.Simulation.Operations.Resolvers;

public sealed class MonitorSlaveResolver : OperationResolverBase
{
    public MonitorSlaveResolver(MatrixTestRunner tests) : base(tests) { }
    public override SystemOperationKind Kind => SystemOperationKind.MonitorSlave;
}
