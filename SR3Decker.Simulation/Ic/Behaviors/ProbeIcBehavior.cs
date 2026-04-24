using SR3Decker.Data.Ic;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Dice;

namespace SR3Decker.Simulation.Ic.Behaviors;

/// <summary>Probe IC (SR3 core p.227): passive analysis. Successes add to the tally.</summary>
public sealed class ProbeIcBehavior : IcBehaviorBase
{
    public ProbeIcBehavior(DiceRoller dice) : base(dice) { }
    public override IcType Type => IcType.Probe;

    public override IcActionResult ExecuteTurn(IcInstance ic, MatrixSession session)
    {
        var roll = RollAgainstDetectionFactor(ic, session, $"{ic.Definition.DisplayName} probes");
        return new IcActionResult
        {
            Summary = roll.Successes > 0
                ? $"Probe IC gets {roll.Successes} successes — tally rises."
                : "Probe IC fails to pin the decker.",
            Roll = roll,
            TallyDelta = roll.Successes,
            LogLevel = roll.Successes > 0 ? LogLevel.Warning : LogLevel.Info,
        };
    }
}
