using SR3Decker.Data.Ic;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Dice;

namespace SR3Decker.Simulation.Ic.Behaviors;

/// <summary>
/// Marker IC (SR3 core p.228): tags the decker's icon so other IC get bonus dice against them.
/// We accumulate successes on session detection factor as a negative modifier.
/// </summary>
public sealed class MarkerIcBehavior : IcBehaviorBase
{
    public MarkerIcBehavior(DiceRoller dice) : base(dice) { }
    public override IcType Type => IcType.Marker;

    public override IcActionResult ExecuteTurn(IcInstance ic, MatrixSession session)
    {
        var roll = RollAgainstDetectionFactor(ic, session, $"{ic.Definition.DisplayName} marks decker");
        if (roll.Successes > 0)
        {
            session.DetectionFactor = Math.Max(2, session.DetectionFactor - roll.Successes);
        }
        return new IcActionResult
        {
            Summary = roll.Successes > 0
                ? $"Marker IC tags decker (DF -{roll.Successes})."
                : "Marker IC fails to tag decker.",
            Roll = roll,
            TallyDelta = roll.Successes,
            LogLevel = roll.Successes > 0 ? LogLevel.Warning : LogLevel.Info,
        };
    }
}
