using SR3Decker.Data.Operations;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Tests;

namespace SR3Decker.Simulation.Operations.Resolvers;

/// <summary>Log On to PLTG (SR3 core p.218). TN = PLTG rating; no opposed subsystem test.</summary>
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

        var matrixRoll = Tests.RollMatrixTest(new MatrixTestRequest
        {
            ProgramRating = utilityRating,
            TargetNumber = tn,
            HackingPoolSpend = context.HackingPoolSpend,
            Label = $"PLTG logon (TN {tn})",
        });

        return new OperationResult
        {
            Succeeded = matrixRoll.Successes > 0,
            Summary = matrixRoll.Successes > 0
                ? $"Logged on to PLTG ({matrixRoll.Successes} successes)."
                : "Failed to log on to PLTG.",
            MatrixRoll = matrixRoll,
            TallyDelta = 0,
            LogLevel = matrixRoll.Successes > 0 ? LogLevel.Success : LogLevel.Warning,
        };
    }
}
