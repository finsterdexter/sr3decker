using SR3Decker.Data.Operations;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Security;
using SR3Decker.Simulation.Tests;

namespace SR3Decker.Simulation.Operations.Resolvers;

/// <summary>
/// Dump Log (Matrix supp. p.98). On success, reduce tally by the number of successes
/// (erasing evidence of prior intrusion).
/// </summary>
public sealed class DumpLogResolver : OperationResolverBase
{
    public DumpLogResolver(MatrixTestRunner tests) : base(tests) { }
    public override SystemOperationKind Kind => SystemOperationKind.DumpLog;

    public override OperationResult Resolve(OperationContext context)
    {
        var result = ResolveGeneric(context);
        if (result.Succeeded && result.MatrixRoll is { } roll && context.Host is { } host)
        {
            var reduction = roll.Successes;
            SecurityTally.Decrease(context.Session, host.Id, reduction);
            return result with
            {
                Summary = $"Dumped host log — tally reduced by {reduction}.",
                LogLevel = LogLevel.Success,
            };
        }
        return result;
    }
}
