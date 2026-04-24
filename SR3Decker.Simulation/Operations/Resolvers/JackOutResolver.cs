using SR3Decker.Data.Ic;
using SR3Decker.Data.Operations;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Dice;
using SR3Decker.Simulation.Tests;

namespace SR3Decker.Simulation.Operations.Resolvers;

/// <summary>
/// Jack Out (SR3 core p.217). Emergency disconnect — risks dump shock if black IC is active.
/// Dump shock is Willpower (6) vs the black IC's damage code; simplified here as 1d3 stun per black IC.
/// </summary>
public sealed class JackOutResolver : OperationResolverBase
{
    private readonly IRandomProvider _random;

    public JackOutResolver(MatrixTestRunner tests, IRandomProvider random) : base(tests)
    {
        _random = random;
    }

    public override SystemOperationKind Kind => SystemOperationKind.JackOut;

    public override OperationResult Resolve(OperationContext context)
    {
        var hostileBlack = context.Session.ActiveIc
            .Count(ic => !ic.Crashed && ic.Definition.Class == IcClass.Black);

        var dumpShockBoxes = 0;
        for (var i = 0; i < hostileBlack; i++)
        {
            dumpShockBoxes += _random.Next(1, 4);
        }

        if (dumpShockBoxes > 0)
        {
            context.Session.PersonaStun.BoxesFilled += dumpShockBoxes;
        }

        return new OperationResult
        {
            Succeeded = true,
            Summary = dumpShockBoxes > 0
                ? $"Jacked out under fire — dump shock filled {dumpShockBoxes} stun boxes."
                : "Jacked out cleanly.",
            TallyDelta = 0,
            LogLevel = dumpShockBoxes > 0 ? LogLevel.Warning : LogLevel.Success,
        };
    }
}
