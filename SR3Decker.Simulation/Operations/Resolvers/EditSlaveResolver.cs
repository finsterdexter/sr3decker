using SR3Decker.Data.Operations;
using SR3Decker.Simulation.Tests;

namespace SR3Decker.Simulation.Operations.Resolvers;

/// <summary>Edit Slave (SR3 core p.214). Modify data sent to or received from a slaved device.</summary>
public sealed class EditSlaveResolver : OperationResolverBase
{
    public EditSlaveResolver(MatrixTestRunner tests) : base(tests) { }
    public override SystemOperationKind Kind => SystemOperationKind.EditSlave;
}
