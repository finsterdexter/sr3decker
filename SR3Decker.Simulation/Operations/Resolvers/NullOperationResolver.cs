using SR3Decker.Data.Operations;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Tests;

namespace SR3Decker.Simulation.Operations.Resolvers;

/// <summary>Null Operation (SR3 core p.217). A cover action — no test, no tally, simply burns time.</summary>
public sealed class NullOperationResolver : OperationResolverBase
{
    public NullOperationResolver(MatrixTestRunner tests) : base(tests) { }
    public override SystemOperationKind Kind => SystemOperationKind.NullOperation;

    public override OperationResult Resolve(OperationContext context) => new()
    {
        Succeeded = true,
        Summary = "Null operation — burning a turn.",
        TallyDelta = 0,
        LogLevel = LogLevel.Info,
    };
}
