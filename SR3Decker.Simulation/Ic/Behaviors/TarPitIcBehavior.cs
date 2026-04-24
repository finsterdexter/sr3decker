using SR3Decker.Data.Ic;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Dice;

namespace SR3Decker.Simulation.Ic.Behaviors;

/// <summary>
/// Tar Pit IC (SR3 core p.228): like Tar Baby, but also damages the deck. Each success
/// drains a hacking-pool die AND puts one box on the deck's physical monitor.
/// </summary>
public sealed class TarPitIcBehavior : IcBehaviorBase
{
    public TarPitIcBehavior(DiceRoller dice) : base(dice) { }
    public override IcType Type => IcType.TarPit;

    public override IcActionResult ExecuteTurn(IcInstance ic, MatrixSession session)
    {
        var roll = RollAgainstPersonaBod(ic, session, $"{ic.Definition.DisplayName} engulfs deck");
        if (roll.Successes > 0)
        {
            var drain = Math.Min(session.HackingPoolRemaining, roll.Successes);
            session.HackingPoolRemaining -= drain;
            session.DeckPhysical.BoxesFilled += roll.Successes;
            return new IcActionResult
            {
                Summary = $"Tar Pit drains {drain} pool and deals {roll.Successes} deck damage.",
                Roll = roll,
                DeckDamageDealt = roll.Successes,
                TallyDelta = roll.Successes,
                LogLevel = LogLevel.Failure,
            };
        }
        return new IcActionResult
        {
            Summary = "Tar Pit can't catch the deck.",
            Roll = roll,
            LogLevel = LogLevel.Info,
        };
    }
}
