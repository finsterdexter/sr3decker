using SR3Decker.Data.Operations;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Tests;

namespace SR3Decker.Simulation.Operations.Resolvers;

/// <summary>Graceful Logoff (SR3 core p.217). No test if the decker isn't in active cybercombat.</summary>
public sealed class GracefulLogoffResolver : OperationResolverBase
{
    public GracefulLogoffResolver(MatrixTestRunner tests) : base(tests) { }
    public override SystemOperationKind Kind => SystemOperationKind.GracefulLogoff;

    public override OperationResult Resolve(OperationContext context)
    {
        var inCombat = context.Session.ActiveIc.Any(ic => !ic.Crashed);
        return new OperationResult
        {
            Succeeded = !inCombat,
            Summary = inCombat
                ? "Cannot log off gracefully while IC is active — use Jack Out instead."
                : $"Logged off from {context.Host?.Name ?? "host"} gracefully.",
            TallyDelta = 0,
            LogLevel = inCombat ? LogLevel.Warning : LogLevel.Success,
        };
    }
}
