using SR3Decker.Data.Operations;
using SR3Decker.Simulation.Tests;

namespace SR3Decker.Simulation.Operations.Resolvers;

/// <summary>Decrypt Slave (SR3 core p.214). Defeat encryption on a slaved device's control channel.</summary>
public sealed class DecryptSlaveResolver : OperationResolverBase
{
    public DecryptSlaveResolver(MatrixTestRunner tests) : base(tests) { }
    public override SystemOperationKind Kind => SystemOperationKind.DecryptSlave;
}
