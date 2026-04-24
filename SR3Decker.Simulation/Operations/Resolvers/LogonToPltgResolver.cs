using SR3Decker.Data.Operations;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Tests;

namespace SR3Decker.Simulation.Operations.Resolvers;

/// <summary>
/// Log On to PLTG (SR3 core p.218). Decker rolls Matrix Test vs PLTG rating;
/// PLTG rolls opposed System Test vs decker's Detection Factor. Net PLTG
/// successes accrue to the grid's security tally.
/// </summary>
public sealed class LogonToPltgResolver : OperationResolverBase
{
    public LogonToPltgResolver(MatrixTestRunner tests) : base(tests) { }
    public override SystemOperationKind Kind => SystemOperationKind.LogonToPltg;

    public override OperationResult Resolve(OperationContext context)
    {
        var utility = context.ChosenUtility;
        var utilityRating = utility?.Rating ?? 0;
        var tn = context.TargetGrid?.SecurityRating
            ?? context.Session.CurrentGrid?.SecurityRating
            ?? 4;

        if (utilityRating <= 0)
        {
            // Bare-metal PLTG logon uses Computer skill as the dice pool when no Deception utility is loaded.
            utilityRating = context.Session.Decker.ComputerSkill;
        }

        var matrixRoll = context.PrerolledMatrixRoll ?? Tests.RollMatrixTest(new MatrixTestRequest
        {
            ProgramRating = utilityRating,
            TargetNumber = tn,
            HackingPoolSpend = context.HackingPoolSpend,
            Label = $"PLTG logon (TN {tn})",
        });

        // Opposed System Test — the PLTG rolls its rating vs the decker's DF.
        var gridRating = context.TargetGrid?.SecurityRating
            ?? context.Session.CurrentGrid?.SecurityRating
            ?? 4;
        var systemRoll = context.PrerolledSystemRoll ?? Tests.RollSystemTest(new SystemTestRequest
        {
            HostSecurityRating = gridRating,
            DeckerDetectionFactor = Math.Max(2, context.Session.DetectionFactor),
            Label = $"PLTG system test vs DF {context.Session.DetectionFactor}",
        });

        var tallyDelta = Math.Max(0, systemRoll.Successes - matrixRoll.Successes);
        var succeeded = matrixRoll.Successes > systemRoll.Successes;

        return new OperationResult
        {
            Succeeded = succeeded,
            Summary = succeeded
                ? $"Logged on to PLTG ({matrixRoll.Successes} vs {systemRoll.Successes})."
                : $"Failed to log on to PLTG ({systemRoll.Successes} vs {matrixRoll.Successes}).",
            MatrixRoll = matrixRoll,
            SystemRoll = systemRoll,
            TallyDelta = tallyDelta,
            LogLevel = succeeded ? LogLevel.Success : LogLevel.Failure,
        };
    }
}
