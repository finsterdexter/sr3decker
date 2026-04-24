using SR3Decker.Data.Operations;
using SR3Decker.Simulation.Tests;

namespace SR3Decker.Simulation.Operations.Resolvers;

/// <summary>Download File (SR3 core p.216). Copy a file from the host to the decker's deck.
/// Discovered paydata files are marked as downloaded.</summary>
public sealed class DownloadFileResolver : OperationResolverBase
{
    public DownloadFileResolver(MatrixTestRunner tests) : base(tests) { }
    public override SystemOperationKind Kind => SystemOperationKind.DownloadFile;

    public override OperationResult Resolve(OperationContext context)
    {
        var result = ResolveGeneric(context);
        if (result.Succeeded && context.Host is { } host)
        {
            var knowledge = context.Session.KnowledgeFor(host.Id);
            foreach (var file in host.PaydataFiles)
            {
                if (knowledge.DiscoveredPaydataIds.Contains(file.Id))
                {
                    file.IsDownloaded = true;
                }
            }
        }
        return result;
    }
}
