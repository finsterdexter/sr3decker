using SR3Decker.Data.Ic;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Dice;

namespace SR3Decker.Simulation.Ic.Behaviors;

/// <summary>
/// Data Bomb IC (Matrix supp. p.165): detonates on trigger. In-combat, it explodes once and crashes —
/// all successes become damage, IC marks itself crashed.
/// </summary>
public sealed class DataBombIcBehavior : IcBehaviorBase
{
    public DataBombIcBehavior(DiceRoller dice) : base(dice) { }
    public override IcType Type => IcType.DataBomb;

    public override IcActionResult ExecuteTurn(IcInstance ic, MatrixSession session)
    {
        var roll = RollAgainstPersonaBod(ic, session, $"{ic.Definition.DisplayName} detonates");
        var damage = roll.Successes + ic.Rating / 2; // base boom + successes
        session.DeckPhysical.BoxesFilled += damage;
        ic.Crashed = true;
        return new IcActionResult
        {
            Summary = $"Data Bomb detonates for {damage} deck damage — IC consumed.",
            Roll = roll,
            DeckDamageDealt = damage,
            TallyDelta = 0,
            LogLevel = LogLevel.Critical,
        };
    }
}
