using SR3Decker.Data.Ic;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Dice;

namespace SR3Decker.Simulation.Ic.Behaviors;

/// <summary>
/// Tar Baby IC (SR3 core p.227): slows the decker. On a successful touch, spend an extra
/// detection tally and reduce available hacking pool for the decker's next turn.
/// </summary>
public sealed class TarBabyIcBehavior : IcBehaviorBase
{
    public TarBabyIcBehavior(DiceRoller dice) : base(dice) { }
    public override IcType Type => IcType.TarBaby;

    public override IcActionResult ExecuteTurn(IcInstance ic, MatrixSession session)
    {
        var roll = RollAgainstDetectionFactor(ic, session, $"{ic.Definition.DisplayName} touches decker");
        if (roll.Successes > 0)
        {
            var drain = Math.Min(session.HackingPoolRemaining, roll.Successes);
            session.HackingPoolRemaining -= drain;
            return new IcActionResult
            {
                Summary = $"Tar Baby sticks — hacking pool -{drain}, tally +{roll.Successes}.",
                Roll = roll,
                TallyDelta = roll.Successes,
                LogLevel = LogLevel.Failure,
            };
        }

        return new IcActionResult
        {
            Summary = "Tar Baby swings but misses.",
            Roll = roll,
            TallyDelta = 0,
            LogLevel = LogLevel.Info,
        };
    }
}
