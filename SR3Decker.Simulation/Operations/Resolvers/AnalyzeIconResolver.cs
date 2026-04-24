using SR3Decker.Data.Operations;
using SR3Decker.Simulation.Tests;

namespace SR3Decker.Simulation.Operations.Resolvers;

/// <summary>Analyze Icon (SR3 core p.215). On success all currently-active IC icons become visible.</summary>
public sealed class AnalyzeIconResolver : OperationResolverBase
{
    public AnalyzeIconResolver(MatrixTestRunner tests) : base(tests) { }
    public override SystemOperationKind Kind => SystemOperationKind.AnalyzeIcon;

    public override OperationResult Resolve(OperationContext context)
    {
        var result = ResolveGeneric(context);
        if (result.Succeeded && context.Host is { } host)
        {
            var knowledge = context.Session.KnowledgeFor(host.Id);
            foreach (var ic in context.Session.ActiveIc)
            {
                knowledge.VisibleIconNames.Add(ic.Definition.DisplayName);
            }
        }
        return result;
    }
}
