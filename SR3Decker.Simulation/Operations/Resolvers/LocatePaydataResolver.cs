using SR3Decker.Data.Operations;
using SR3Decker.Simulation.Tests;

namespace SR3Decker.Simulation.Operations.Resolvers;

/// <summary>Locate Paydata (Matrix supp. p.100). On success paydata files on the host become visible.</summary>
public sealed class LocatePaydataResolver : OperationResolverBase
{
    public LocatePaydataResolver(MatrixTestRunner tests) : base(tests) { }
    public override SystemOperationKind Kind => SystemOperationKind.LocatePaydata;

    public override OperationResult Resolve(OperationContext context)
    {
        var result = ResolveGeneric(context);
        if (result.Succeeded && context.Host is { } host && result.MatrixRoll is { } roll)
        {
            var knowledge = context.Session.KnowledgeFor(host.Id);
            foreach (var file in host.PaydataFiles.Take(roll.Successes))
            {
                knowledge.DiscoveredPaydataIds.Add(file.Id);
            }
        }
        return result;
    }
}
