using SR3Decker.Data.Operations;
using SR3Decker.Simulation.Tests;

namespace SR3Decker.Simulation.Operations.Resolvers;

public sealed class AnalyzeOperationResolver : OperationResolverBase
{
    public AnalyzeOperationResolver(MatrixTestRunner tests) : base(tests) { }
    public override SystemOperationKind Kind => SystemOperationKind.AnalyzeOperation;
}
