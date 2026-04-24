using SR3Decker.Data.Operations;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Tests;

namespace SR3Decker.Simulation.Operations.Resolvers;

/// <summary>Redirect Datatrail (Matrix supp. p.100). On success, improves detection factor by the rolled successes.</summary>
public sealed class RedirectDatatrailResolver : OperationResolverBase
{
    public RedirectDatatrailResolver(MatrixTestRunner tests) : base(tests) { }
    public override SystemOperationKind Kind => SystemOperationKind.RedirectDatatrail;

    public override OperationResult Resolve(OperationContext context)
    {
        var result = ResolveGeneric(context);
        if (result.Succeeded && result.MatrixRoll is { } roll)
        {
            context.Session.DetectionFactor += roll.Successes;
            return result with
            {
                Summary = $"Datatrail redirected — DF +{roll.Successes}.",
                LogLevel = LogLevel.Success,
            };
        }
        return result;
    }
}
