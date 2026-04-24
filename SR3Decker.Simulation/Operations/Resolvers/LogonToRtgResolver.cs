using SR3Decker.Data.Operations;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Tests;

namespace SR3Decker.Simulation.Operations.Resolvers;

/// <summary>Log On to RTG (SR3 core p.218). TN = RTG rating; no opposed subsystem test.</summary>
public sealed class LogonToRtgResolver : OperationResolverBase
{
    public LogonToRtgResolver(MatrixTestRunner tests) : base(tests) { }
    public override SystemOperationKind Kind => SystemOperationKind.LogonToRtg;

    public override OperationResult Resolve(OperationContext context)
    {
        var utility = context.ChosenUtility;
        var utilityRating = utility?.Rating ?? 0;
        var tn = context.TargetGrid?.SecurityRating
            ?? context.Session.CurrentGrid?.SecurityRating
            ?? 4;

        if (utilityRating <= 0)
        {
            // Bare-metal RTG logon uses Computer skill as the dice pool when no Deception utility is loaded.
            utilityRating = context.Session.Decker.ComputerSkill;
        }

        var matrixRoll = Tests.RollMatrixTest(new MatrixTestRequest
        {
            ProgramRating = utilityRating,
            TargetNumber = tn,
            HackingPoolSpend = context.HackingPoolSpend,
            Label = $"RTG logon (TN {tn})",
        });

        return new OperationResult
        {
            Succeeded = matrixRoll.Successes > 0,
            Summary = matrixRoll.Successes > 0
                ? $"Logged on to RTG ({matrixRoll.Successes} successes)."
                : "Failed to log on to RTG.",
            MatrixRoll = matrixRoll,
            TallyDelta = 0,
            LogLevel = matrixRoll.Successes > 0 ? LogLevel.Success : LogLevel.Warning,
        };
    }
}
