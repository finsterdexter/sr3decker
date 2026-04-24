using SR3Decker.Data.Ic;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Dice;

namespace SR3Decker.Simulation.Ic.Behaviors;

/// <summary>Trace IC (SR3 core p.227): accumulates real-world trace progress + tally.</summary>
public sealed class TraceIcBehavior : IcBehaviorBase
{
    public TraceIcBehavior(DiceRoller dice) : base(dice) { }
    public override IcType Type => IcType.Trace;

    public override IcActionResult ExecuteTurn(IcInstance ic, MatrixSession session)
    {
        var roll = RollAgainstDetectionFactor(ic, session, $"{ic.Definition.DisplayName} narrows the trace");
        session.RealWorldTraceProgress += roll.Successes;
        return new IcActionResult
        {
            Summary = roll.Successes > 0
                ? $"Trace narrows in (+{roll.Successes} trace, tally +{roll.Successes})."
                : "Trace IC loses the signal this turn.",
            Roll = roll,
            TallyDelta = roll.Successes,
            LogLevel = roll.Successes > 0 ? LogLevel.Warning : LogLevel.Info,
        };
    }
}
