using SR3Decker.Data.Operations;
using SR3Decker.Simulation.Dice;
using SR3Decker.Simulation.Tests;

namespace SR3Decker.Simulation.Operations.Resolvers;

/// <summary>Locate Paydata (Matrix supp. p.100). On success paydata files on the host become visible.
/// If the host has no paydata yet, the generator creates some procedurally.</summary>
public sealed class LocatePaydataResolver : OperationResolverBase
{
    private readonly IRandomProvider _random;

    public LocatePaydataResolver(MatrixTestRunner tests, IRandomProvider random) : base(tests)
    {
        _random = random;
    }

    public override SystemOperationKind Kind => SystemOperationKind.LocatePaydata;

    public override OperationResult Resolve(OperationContext context)
    {
        var result = ResolveGeneric(context);
        if (result.Succeeded && context.Host is { } host && result.MatrixRoll is { } roll)
        {
            // Lazily generate paydata if this host has none yet.
            if (host.PaydataFiles.Count == 0)
            {
                var generated = Paydata.PaydataGenerator.GenerateForHost(host, _random);
                // Replace the host's paydata list with generated files.
                // Because Host is a record, we mutate via the session's path segment.
                var updatedHost = host with { PaydataFiles = generated };
                ReplaceHostInSession(context.Session, host, updatedHost);
                host = updatedHost;
            }

            var knowledge = context.Session.KnowledgeFor(host.Id);
            foreach (var file in host.PaydataFiles.Take(roll.Successes))
            {
                knowledge.DiscoveredPaydataIds.Add(file.Id);
            }
        }
        return result;
    }

    private static void ReplaceHostInSession(Data.Session.MatrixSession session, Data.Hosts.Host oldHost, Data.Hosts.Host newHost)
    {
        for (var i = 0; i < session.Path.Count; i++)
        {
            if (session.Path[i] is Data.Grids.HostSegment hs && hs.Host.Id == oldHost.Id)
            {
                session.Path[i] = new Data.Grids.HostSegment(newHost)
                {
                    EnteredAt = hs.EnteredAt,
                    ExitedAt = hs.ExitedAt,
                };
                break;
            }
        }
    }
}
