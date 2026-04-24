using SR3Decker.Data.Operations;
using SR3Decker.Simulation.Tests;

namespace SR3Decker.Simulation.Operations.Resolvers;

/// <summary>Tap Comcall (SR3 core p.218). Eavesdrop on a Matrix comcall in progress.</summary>
public sealed class TapComcallResolver : OperationResolverBase
{
    public TapComcallResolver(MatrixTestRunner tests) : base(tests) { }
    public override SystemOperationKind Kind => SystemOperationKind.TapComcall;
}
