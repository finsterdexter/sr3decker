using SR3Decker.Data.Operations;
using SR3Decker.Simulation.Tests;

namespace SR3Decker.Simulation.Operations.Resolvers;

/// <summary>
/// Analyze Security (SR3 core p.215). On success one more sheaf step becomes visible to the decker.
/// </summary>
public sealed class AnalyzeSecurityResolver : OperationResolverBase
{
    public AnalyzeSecurityResolver(MatrixTestRunner tests) : base(tests) { }
    public override SystemOperationKind Kind => SystemOperationKind.AnalyzeSecurity;

    public override OperationResult Resolve(OperationContext context)
    {
        var result = ResolveGeneric(context);
        if (result.Succeeded && context.Host is { } host)
        {
            var knowledge = context.Session.KnowledgeFor(host.Id);
            knowledge.KnownSheafStepsCount = Math.Min(
                host.Sheaf.Steps.Count,
                knowledge.KnownSheafStepsCount + 1);
        }
        return result;
    }
}
