using SR3Decker.Data.Operations;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Tests;

namespace SR3Decker.Simulation.Operations.Resolvers;

/// <summary>
/// Swap Memory (SR3 core p.218). No subsystem; only constraint is the deck's Active Memory.
/// Succeeds automatically while the selected utility fits within the deck's free Active Memory budget.
/// </summary>
public sealed class SwapMemoryResolver : OperationResolverBase
{
    public SwapMemoryResolver(MatrixTestRunner tests) : base(tests) { }
    public override SystemOperationKind Kind => SystemOperationKind.SwapMemory;

    public override OperationResult Resolve(OperationContext context)
    {
        var utility = context.ChosenUtility;
        if (utility is null)
        {
            return Fail(context, "Pick a utility to swap into Active Memory.");
        }

        var deck = context.Session.Decker.Cyberdeck;
        var used = context.Session.Decker.LoadedPrograms.Sum(p => p.SizeMp);
        var free = deck.ActiveMemory - used;
        var fits = utility.SizeMp <= free;

        return new OperationResult
        {
            Succeeded = fits,
            Summary = fits
                ? $"Loaded {utility.Name} r{utility.Rating} into Active Memory ({used + utility.SizeMp}/{deck.ActiveMemory} Mp)."
                : $"{utility.Name} r{utility.Rating} ({utility.SizeMp} Mp) won't fit — only {free} Mp free.",
            TallyDelta = 0,
            LogLevel = fits ? LogLevel.Success : LogLevel.Warning,
        };
    }
}
