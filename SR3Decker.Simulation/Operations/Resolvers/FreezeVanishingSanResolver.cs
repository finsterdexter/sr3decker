using SR3Decker.Data.Operations;
using SR3Decker.Simulation.Tests;

namespace SR3Decker.Simulation.Operations.Resolvers;

public sealed class FreezeVanishingSanResolver : OperationResolverBase
{
    public FreezeVanishingSanResolver(MatrixTestRunner tests) : base(tests) { }
    public override SystemOperationKind Kind => SystemOperationKind.FreezeVanishingSan;
}
