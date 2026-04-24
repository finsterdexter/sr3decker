using SR3Decker.Data.Operations;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Tests;

namespace SR3Decker.Simulation.Operations.Resolvers;

/// <summary>Log On to LTG (SR3 core p.215). TN = LTG rating; no opposed subsystem test.</summary>
public sealed class LogonToLtgResolver : OperationResolverBase
{
    public LogonToLtgResolver(MatrixTestRunner tests) : base(tests) { }
    public override SystemOperationKind Kind => SystemOperationKind.LogonToLtg;

    public override OperationResult Resolve(OperationContext context)
    {
        var utility = context.ChosenUtility;
        var utilityRating = utility?.Rating ?? 0;
        var tn = context.TargetGrid?.SecurityRating
            ?? context.Session.CurrentGrid?.SecurityRating
            ?? 4;

        if (utilityRating <= 0)
        {
            // Bare-metal LTG logon uses Computer skill as the dice pool when no Deception utility is loaded.
            utilityRating = context.Session.Decker.ComputerSkill;
        }

        var matrixRoll = Tests.RollMatrixTest(new MatrixTestRequest
        {
            ProgramRating = utilityRating,
            TargetNumber = tn,
            HackingPoolSpend = context.HackingPoolSpend,
            Label = $"LTG logon (TN {tn})",
        });

        return new OperationResult
        {
            Succeeded = matrixRoll.Successes > 0,
            Summary = matrixRoll.Successes > 0
                ? $"Logged on to LTG ({matrixRoll.Successes} successes)."
                : "Failed to log on to LTG.",
            MatrixRoll = matrixRoll,
            TallyDelta = 0,
            LogLevel = matrixRoll.Successes > 0 ? LogLevel.Success : LogLevel.Warning,
        };
    }
}
