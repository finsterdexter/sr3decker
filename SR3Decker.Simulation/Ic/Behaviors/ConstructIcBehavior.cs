using SR3Decker.Data.Ic;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Dice;

namespace SR3Decker.Simulation.Ic.Behaviors;

/// <summary>
/// Construct IC (SR3 core p.228): Gray-band composite — behaves like a heavier Probe
/// that also trips alerts when it finds things.
/// </summary>
public sealed class ConstructIcBehavior : IcBehaviorBase
{
    public ConstructIcBehavior(DiceRoller dice) : base(dice) { }
    public override IcType Type => IcType.Construct;

    public override IcActionResult ExecuteTurn(IcInstance ic, MatrixSession session)
    {
        var roll = RollAgainstDetectionFactor(ic, session, $"{ic.Definition.DisplayName} sweeps");
        return new IcActionResult
        {
            Summary = roll.Successes > 0
                ? $"Construct IC logs activity (+{roll.Successes} tally, alert risk)."
                : "Construct IC sees nothing.",
            Roll = roll,
            TallyDelta = roll.Successes + (roll.Successes > 0 ? 1 : 0),
            LogLevel = roll.Successes > 0 ? LogLevel.Warning : LogLevel.Info,
        };
    }
}
