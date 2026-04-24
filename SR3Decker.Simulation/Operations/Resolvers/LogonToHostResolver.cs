using SR3Decker.Data.Operations;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Tests;

namespace SR3Decker.Simulation.Operations.Resolvers;

/// <summary>Log On to Host (SR3 core p.215). Deception vs Access subsystem.</summary>
public sealed class LogonToHostResolver : OperationResolverBase
{
    public LogonToHostResolver(MatrixTestRunner tests) : base(tests) { }
    public override SystemOperationKind Kind => SystemOperationKind.LogonToHost;

    public override OperationResult Resolve(OperationContext context)
    {
        var result = ResolveGeneric(context);
        return result with
        {
            Summary = result.Succeeded
                ? $"Logged on to {context.Host?.Name ?? "host"}."
                : $"Failed to log on to {context.Host?.Name ?? "host"}.",
            LogLevel = result.Succeeded ? LogLevel.Success : LogLevel.Warning,
        };
    }
}
