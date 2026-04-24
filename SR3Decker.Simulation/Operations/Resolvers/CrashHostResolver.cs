using SR3Decker.Data.Operations;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Tests;

namespace SR3Decker.Simulation.Operations.Resolvers;

/// <summary>Crash Host (Matrix supp. p.96). On success, the host is marked crashed in the session.</summary>
public sealed class CrashHostResolver : OperationResolverBase
{
    public CrashHostResolver(MatrixTestRunner tests) : base(tests) { }
    public override SystemOperationKind Kind => SystemOperationKind.CrashHost;

    public override OperationResult Resolve(OperationContext context)
    {
        var result = ResolveGeneric(context);
        if (result.Succeeded && context.Host is { } host)
        {
            context.Session.CrashedHostIds.Add(host.Id);
        }
        return result with
        {
            Summary = result.Succeeded
                ? $"Host {context.Host?.Name ?? ""} CRASHED."
                : result.Summary,
            LogLevel = result.Succeeded ? LogLevel.Critical : result.LogLevel,
        };
    }
}
