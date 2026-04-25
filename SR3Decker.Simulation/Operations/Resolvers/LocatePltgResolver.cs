using SR3Decker.Data.Operations;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Tests;

namespace SR3Decker.Simulation.Operations.Resolvers;

/// <summary>
/// Locate PLTG (SR3 core p.216). Decker rolls Matrix Test vs RTG rating;
/// RTG rolls opposed System Test vs decker's Detection Factor. Net RTG
/// successes accrue to the grid's security tally.
/// </summary>
public sealed class LocatePltgResolver : OperationResolverBase
{
    public LocatePltgResolver(MatrixTestRunner tests) : base(tests) { }
    public override SystemOperationKind Kind => SystemOperationKind.LocatePltg;

    public override OperationResult Resolve(OperationContext context)
    {
        var utility = context.ChosenUtility;
        var utilityRating = utility?.Rating ?? 0;
        var tn = context.TargetGrid?.SecurityRating
            ?? context.Session.CurrentGrid?.SecurityRating
            ?? 4;

        if (utilityRating <= 0)
        {
            utilityRating = context.Session.Decker.ComputerSkill;
        }

        var matrixRoll = context.PrerolledMatrixRoll ?? Tests.RollMatrixTest(new MatrixTestRequest
        {
            ProgramRating = utilityRating,
            TargetNumber = tn,
            HackingPoolSpend = context.HackingPoolSpend,
            Label = $"Locate PLTG (TN {tn})",
        });

        var gridRating = context.TargetGrid?.SecurityRating
            ?? context.Session.CurrentGrid?.SecurityRating
            ?? 4;
        var systemRoll = context.PrerolledSystemRoll ?? Tests.RollSystemTest(new SystemTestRequest
        {
            HostSecurityRating = gridRating,
            DeckerDetectionFactor = Math.Max(2, context.Session.DetectionFactor),
            Label = $"System test vs DF {context.Session.DetectionFactor}",
        });

        var tallyDelta = systemRoll.Successes;
        var succeeded = matrixRoll.Successes > systemRoll.Successes;

        return new OperationResult
        {
            Succeeded = succeeded,
            Summary = succeeded
                ? $"Located PLTG ({matrixRoll.Successes} vs {systemRoll.Successes})."
                : $"Failed to locate PLTG ({systemRoll.Successes} vs {matrixRoll.Successes}).",
            MatrixRoll = matrixRoll,
            SystemRoll = systemRoll,
            TallyDelta = tallyDelta,
            LogLevel = succeeded ? LogLevel.Success : LogLevel.Failure,
        };
    }
}
