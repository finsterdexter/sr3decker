using SR3Decker.Data.Operations;
using SR3Decker.Simulation.Tests;

namespace SR3Decker.Simulation.Operations.Resolvers;

/// <summary>Analyze Host (SR3 core p.215). On success the overall host rating becomes known.</summary>
public sealed class AnalyzeHostResolver : OperationResolverBase
{
    public AnalyzeHostResolver(MatrixTestRunner tests) : base(tests) { }
    public override SystemOperationKind Kind => SystemOperationKind.AnalyzeHost;

    public override OperationResult Resolve(OperationContext context)
    {
        var result = ResolveGeneric(context);
        if (result.Succeeded && context.Host is { } host)
        {
            context.Session.KnowledgeFor(host.Id).HostRatingKnown = true;
        }
        return result;
    }
}
