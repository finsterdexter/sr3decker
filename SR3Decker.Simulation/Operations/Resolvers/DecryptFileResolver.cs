using SR3Decker.Data.Operations;
using SR3Decker.Simulation.Tests;

namespace SR3Decker.Simulation.Operations.Resolvers;

/// <summary>Decrypt File (SR3 core p.214). Defeat encryption on a file so it can be read or downloaded.
/// If the target is paydata, marks it decrypted so the decker can access its full value.</summary>
public sealed class DecryptFileResolver : OperationResolverBase
{
    public DecryptFileResolver(MatrixTestRunner tests) : base(tests) { }
    public override SystemOperationKind Kind => SystemOperationKind.DecryptFile;

    public override OperationResult Resolve(OperationContext context)
    {
        var result = ResolveGeneric(context);
        if (result.Succeeded && context.Host is { } host)
        {
            // Mark all discovered paydata on this host as decrypted.
            var knowledge = context.Session.KnowledgeFor(host.Id);
            foreach (var file in host.PaydataFiles)
            {
                if (knowledge.DiscoveredPaydataIds.Contains(file.Id))
                {
                    file.IsDecrypted = true;
                }
            }
        }
        return result;
    }
}
