using SR3Decker.Data.Operations;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Tests;

namespace SR3Decker.Simulation.Operations.Resolvers;

/// <summary>
/// Pay Off Paydata (Matrix supp. p.100). Sells downloaded and decrypted paydata to a fence.
/// Total nuyen gained is the sum of <see cref="Data.Paydata.PaydataFile.FenceValueNuyen"/>
/// for every paydata file the decker has both discovered, decrypted, and downloaded.
/// </summary>
public sealed class PayOffPaydataResolver : OperationResolverBase
{
    public PayOffPaydataResolver(MatrixTestRunner tests) : base(tests) { }
    public override SystemOperationKind Kind => SystemOperationKind.PayOffPaydata;

    public override OperationResult Resolve(OperationContext context)
    {
        // Simple unopposed Computer skill test — no utility required.
        var matrixRoll = Tests.RollMatrixTest(new MatrixTestRequest
        {
            ProgramRating = context.Session.Decker.ComputerSkill,
            TargetNumber = 4,
            HackingPoolSpend = context.HackingPoolSpend,
            Label = "Pay Off Paydata (TN 4)",
        });

        if (matrixRoll.Successes == 0)
        {
            return new OperationResult
            {
                Succeeded = false,
                Summary = "Failed to find a fence willing to buy.",
                MatrixRoll = matrixRoll,
                TallyDelta = 0,
                LogLevel = LogLevel.Warning,
            };
        }

        var totalNuyen = 0;
        var soldCount = 0;
        foreach (var hostKvp in context.Session.HostKnowledge)
        {
            var hostId = hostKvp.Key;
            var knowledge = hostKvp.Value;
            var hostSeg = context.Session.Path
                .OfType<Data.Grids.HostSegment>()
                .FirstOrDefault(s => s.Host.Id == hostId);
            if (hostSeg is null) continue;

            foreach (var file in hostSeg.Host.PaydataFiles)
            {
                if (knowledge.DiscoveredPaydataIds.Contains(file.Id)
                    && file.IsDecrypted
                    && file.IsDownloaded)
                {
                    totalNuyen += file.FenceValueNuyen;
                    soldCount++;
                }
            }
        }

        return new OperationResult
        {
            Succeeded = true,
            Summary = soldCount > 0
                ? $"Paydata sold: {soldCount} file(s) for ¥{totalNuyen:N0}."
                : "No paydata available to sell — discover, decrypt, and download files first.",
            MatrixRoll = matrixRoll,
            TallyDelta = 0,
            LogLevel = soldCount > 0 ? LogLevel.Success : LogLevel.Warning,
        };
    }
}
