using SR3Decker.Data.Ic;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Dice;

namespace SR3Decker.Simulation.Ic.Behaviors;

/// <summary>Scout IC — a faster-moving Probe. Successes add to tally, but scouts check twice if possible.</summary>
public sealed class ScoutIcBehavior : IcBehaviorBase
{
    public ScoutIcBehavior(DiceRoller dice) : base(dice) { }
    public override IcType Type => IcType.Scout;

    public override IcActionResult ExecuteTurn(IcInstance ic, MatrixSession session)
    {
        // Scouts effectively roll twice per turn.
        var firstRoll = RollAgainstDetectionFactor(ic, session, $"{ic.Definition.DisplayName} scans (first pass)");
        var secondRoll = RollAgainstDetectionFactor(ic, session, $"{ic.Definition.DisplayName} scans (second pass)");
        var total = firstRoll.Successes + secondRoll.Successes;
        return new IcActionResult
        {
            Summary = total > 0
                ? $"Scout IC logs {total} flags."
                : "Scout IC finds nothing this pass.",
            Roll = firstRoll,
            TallyDelta = total,
            LogLevel = total > 0 ? LogLevel.Warning : LogLevel.Info,
        };
    }
}
