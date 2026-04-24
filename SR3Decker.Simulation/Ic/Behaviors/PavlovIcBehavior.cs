using SR3Decker.Data.Ic;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Dice;

namespace SR3Decker.Simulation.Ic.Behaviors;

/// <summary>
/// Pavlov IC (Matrix supp. p.165): conditions the decker to avoid specific targets on the host.
/// Installs a long-standing conditioning effect on successful hit.
/// </summary>
public sealed class PavlovIcBehavior : IcBehaviorBase
{
    public PavlovIcBehavior(DiceRoller dice) : base(dice) { }
    public override IcType Type => IcType.Pavlov;

    public override IcActionResult ExecuteTurn(IcInstance ic, MatrixSession session)
    {
        var roll = RollAgainstPersonaBod(ic, session, $"{ic.Definition.DisplayName} conditions");
        if (roll.Successes > 0)
        {
            session.ActiveOngoingOperations.Add($"Pavlov conditioning r{ic.Rating}");
        }
        return new IcActionResult
        {
            Summary = roll.Successes > 0
                ? $"Pavlov IC imprints conditioning ({roll.Successes})."
                : "Pavlov IC fails to condition.",
            Roll = roll,
            TallyDelta = roll.Successes,
            LogLevel = roll.Successes > 0 ? LogLevel.Warning : LogLevel.Info,
        };
    }
}
