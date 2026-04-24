using SR3Decker.Data.Operations;
using SR3Decker.Simulation.Tests;

namespace SR3Decker.Simulation.Operations.Resolvers;

public sealed class InfectResolver : OperationResolverBase
{
    public InfectResolver(MatrixTestRunner tests) : base(tests) { }
    public override SystemOperationKind Kind => SystemOperationKind.Infect;
}
