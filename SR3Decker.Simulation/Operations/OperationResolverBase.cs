using SR3Decker.Data.Operations;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Tests;
using SR3Decker.Simulation.UvHosts;

namespace SR3Decker.Simulation.Operations;

/// <summary>
/// Shared base for every system-operation resolver. Implements the default "roll a Matrix Test vs the
/// target subsystem rating, roll an opposed System Test vs detection factor, net host successes into
/// the tally" flow from SR3 core p.209–210. Concrete subclasses pin themselves to a single
/// <see cref="SystemOperationKind"/> and may override <see cref="Resolve"/> when the op has special rules.
/// </summary>
public abstract class OperationResolverBase : IOperationResolver
{
    protected readonly MatrixTestRunner Tests;

    protected OperationResolverBase(MatrixTestRunner tests)
    {
        Tests = tests;
    }

    public abstract SystemOperationKind Kind { get; }

    public IReadOnlyCollection<SystemOperationKind> Handles => new[] { Kind };

    public virtual OperationResult Resolve(OperationContext context) => ResolveGeneric(context);

    /// <summary>The default Matrix Test / System Test flow — exposed so overrides can compose it.</summary>
    protected OperationResult ResolveGeneric(OperationContext context)
    {
        var utility = context.ChosenUtility;
        var utilityRating = utility?.Rating ?? 0;
        if (utilityRating <= 0)
        {
            return Fail(context, $"Operation '{context.Spec.DisplayName}' requires a utility.");
        }

        // Target subsystem TN if declared; otherwise the target/current host security rating as a fallback.
        // Ops whose tn_formula references MPCP or LTG rating resolve that via TargetSubsystem=null.
        var tn = context.TargetSubsystem?.Rating
            ?? context.TargetHost?.SecurityRating
            ?? context.Host?.SecurityRating
            ?? context.Session.Decker.Cyberdeck.Mpcp;

        // UV hosts: without a Reality Filter, every decker test eats a +2 TN penalty (supp. p.48).
        if (context.Host is { } uvHost)
        {
            tn += UvHostEffects.MatrixTestPenalty(uvHost, context.Session.Decker);
        }

        // Wound modifiers: +1 TN per 3 boxes on either persona stun or deck physical (SR3 core p.126).
        tn += WoundModifier(context.Session.PersonaStun) + WoundModifier(context.Session.DeckPhysical);

        // SR3 target numbers are always at least 2.
        tn = Math.Max(2, tn);

        // If the dice dialog already resolved the Matrix Test for us, reuse it — avoids double rolls.
        var matrixRoll = context.PrerolledMatrixRoll ?? Tests.RollMatrixTest(new MatrixTestRequest
        {
            ProgramRating = utilityRating,
            TargetNumber = tn,
            HackingPoolSpend = context.HackingPoolSpend,
            Label = $"{context.Spec.DisplayName} (TN {tn})",
        });

        // On-grid ops (no host) still roll an opposed test using the target/current host/grid rating.
        var hostRating = context.TargetHost?.SecurityRating
            ?? context.Host?.SecurityRating
            ?? context.TargetGrid?.SecurityRating
            ?? context.Session.CurrentGrid?.SecurityRating
            ?? 4;
        var uvBonus = context.Host is { } h ? UvHostEffects.SystemTestBonusDice(h) : 0;
        var systemRoll = context.PrerolledSystemRoll ?? Tests.RollSystemTest(new SystemTestRequest
        {
            HostSecurityRating = hostRating,
            ModifierDice = uvBonus,
            DeckerDetectionFactor = Math.Max(2, context.Session.DetectionFactor),
            Label = $"System Test vs DF {context.Session.DetectionFactor}",
        });

        var tallyDelta = Math.Max(0, systemRoll.Successes - matrixRoll.Successes) + context.Spec.TallyModifier;
        var succeeded = matrixRoll.Successes > systemRoll.Successes;

        return new OperationResult
        {
            Succeeded = succeeded,
            Summary = succeeded
                ? $"{context.Spec.DisplayName}: {matrixRoll.Successes} vs {systemRoll.Successes} (host)."
                : $"{context.Spec.DisplayName}: host blocks ({systemRoll.Successes} vs {matrixRoll.Successes}).",
            MatrixRoll = matrixRoll,
            SystemRoll = systemRoll,
            TallyDelta = tallyDelta,
            LogLevel = succeeded ? LogLevel.Success : LogLevel.Failure,
        };
    }

    protected static OperationResult Fail(OperationContext context, string reason) => new()
    {
        Succeeded = false,
        Summary = $"{context.Spec.DisplayName}: {reason}",
        TallyDelta = 0,
        LogLevel = LogLevel.Warning,
    };

    private static int WoundModifier(ConditionMonitor monitor) => monitor.BoxesFilled / 3;
}
