using SR3Decker.Data.Operations;
using SR3Decker.Simulation.Tests;

namespace SR3Decker.Simulation.Operations.Resolvers;

/// <summary>Locate Slave (SR3 core p.216). Find a slaved device on a host or grid.</summary>
public sealed class LocateSlaveResolver : OperationResolverBase
{
    public LocateSlaveResolver(MatrixTestRunner tests) : base(tests) { }
    public override SystemOperationKind Kind => SystemOperationKind.LocateSlave;
}
