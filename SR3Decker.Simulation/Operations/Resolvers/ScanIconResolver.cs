using SR3Decker.Data.Operations;
using SR3Decker.Simulation.Tests;

namespace SR3Decker.Simulation.Operations.Resolvers;

public sealed class ScanIconResolver : OperationResolverBase
{
    public ScanIconResolver(MatrixTestRunner tests) : base(tests) { }
    public override SystemOperationKind Kind => SystemOperationKind.ScanIcon;
}
