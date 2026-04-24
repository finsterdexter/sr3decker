using SR3Decker.Data.Operations;
using SR3Decker.Simulation.Tests;

namespace SR3Decker.Simulation.Operations.Resolvers;

/// <summary>
/// Analyze Subsystem (SR3 core p.215). On success the specific subsystem's colour + rating becomes known.
/// The target subsystem is whichever Spec.TargetSubsystem the registry dispatched with — default Index.
/// </summary>
public sealed class AnalyzeSubsystemResolver : OperationResolverBase
{
    public AnalyzeSubsystemResolver(MatrixTestRunner tests) : base(tests) { }
    public override SystemOperationKind Kind => SystemOperationKind.AnalyzeSubsystem;

    public override OperationResult Resolve(OperationContext context)
    {
        var result = ResolveGeneric(context);
        if (result.Succeeded && context.Host is { } host && context.Spec.TargetSubsystem is { } sub)
        {
            context.Session.KnowledgeFor(host.Id).RevealedSubsystems.Add(sub);
        }
        return result;
    }
}
