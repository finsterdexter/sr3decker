using SR3Decker.Data.Operations;
using SR3Decker.Simulation.Tests;

namespace SR3Decker.Simulation.Operations.Resolvers;

/// <summary>Make Comcall (SR3 core p.218). Place a voice or video call through the Matrix.</summary>
public sealed class MakeComcallResolver : OperationResolverBase
{
    public MakeComcallResolver(MatrixTestRunner tests) : base(tests) { }
    public override SystemOperationKind Kind => SystemOperationKind.MakeComcall;
}
