using SR3Decker.Data.Operations;
using SR3Decker.Simulation.Tests;

namespace SR3Decker.Simulation.Operations.Resolvers;

/// <summary>Control Slave (SR3 core p.214). Take control of a slaved device.</summary>
public sealed class ControlSlaveResolver : OperationResolverBase
{
    public ControlSlaveResolver(MatrixTestRunner tests) : base(tests) { }
    public override SystemOperationKind Kind => SystemOperationKind.ControlSlave;
}
