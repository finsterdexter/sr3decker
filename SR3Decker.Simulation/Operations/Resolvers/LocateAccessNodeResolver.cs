using SR3Decker.Data.Operations;
using SR3Decker.Simulation.Tests;

namespace SR3Decker.Simulation.Operations.Resolvers;

/// <summary>Locate Access Node (SR3 core p.214). Find a system access node (SAN) on a grid.</summary>
public sealed class LocateAccessNodeResolver : OperationResolverBase
{
    public LocateAccessNodeResolver(MatrixTestRunner tests) : base(tests) { }
    public override SystemOperationKind Kind => SystemOperationKind.LocateAccessNode;
}
