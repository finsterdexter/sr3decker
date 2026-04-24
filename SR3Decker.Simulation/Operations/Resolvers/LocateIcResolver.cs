using SR3Decker.Data.Operations;
using SR3Decker.Simulation.Tests;

namespace SR3Decker.Simulation.Operations.Resolvers;

/// <summary>Locate IC (SR3 core p.216). Find an IC program active in the node.</summary>
public sealed class LocateIcResolver : OperationResolverBase
{
    public LocateIcResolver(MatrixTestRunner tests) : base(tests) { }
    public override SystemOperationKind Kind => SystemOperationKind.LocateIc;
}
