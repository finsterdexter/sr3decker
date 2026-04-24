using SR3Decker.Data.Operations;
using SR3Decker.Simulation.Tests;

namespace SR3Decker.Simulation.Operations.Resolvers;

/// <summary>Decrypt Access (SR3 core p.214). Defeat scramble IC on an access channel or SAN.</summary>
public sealed class DecryptAccessResolver : OperationResolverBase
{
    public DecryptAccessResolver(MatrixTestRunner tests) : base(tests) { }
    public override SystemOperationKind Kind => SystemOperationKind.DecryptAccess;
}
