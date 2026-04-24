using SR3Decker.Data.Operations;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Tests;

namespace SR3Decker.Simulation.Operations.Resolvers;

/// <summary>Relocate Trace (Matrix supp. p.100). Pushes back any active trace progress by rolled successes.</summary>
public sealed class RelocateTraceResolver : OperationResolverBase
{
    public RelocateTraceResolver(MatrixTestRunner tests) : base(tests) { }
    public override SystemOperationKind Kind => SystemOperationKind.RelocateTrace;

    public override OperationResult Resolve(OperationContext context)
    {
        var result = ResolveGeneric(context);
        if (result.Succeeded && result.MatrixRoll is { } roll)
        {
            context.Session.RealWorldTraceProgress = Math.Max(0, context.Session.RealWorldTraceProgress - roll.Successes);
            return result with
            {
                Summary = $"Relocated trace — trace progress -{roll.Successes}.",
                LogLevel = LogLevel.Success,
            };
        }
        return result;
    }
}
