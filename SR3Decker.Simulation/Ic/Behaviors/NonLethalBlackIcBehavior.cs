using SR3Decker.Data.Ic;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Dice;

namespace SR3Decker.Simulation.Ic.Behaviors;

/// <summary>
/// Non-lethal Black IC (Matrix supp.): incapacitates rather than kills. Always stun, never physical.
/// </summary>
public sealed class NonLethalBlackIcBehavior : IcBehaviorBase
{
    public NonLethalBlackIcBehavior(DiceRoller dice) : base(dice) { }
    public override IcType Type => IcType.NonLethalBlack;

    public override IcActionResult ExecuteTurn(IcInstance ic, MatrixSession session)
    {
        var roll = RollAgainstPersonaBod(ic, session, $"{ic.Definition.DisplayName} subdues");
        var damage = ResolveDamage(ic, roll.Successes);
        if (damage > 0)
        {
            session.PersonaStun.BoxesFilled += damage;
        }
        return new IcActionResult
        {
            Summary = damage > 0
                ? $"Non-lethal Black IC stuns for {damage} boxes ({ic.Definition.DamageCode})."
                : "Non-lethal Black IC misses.",
            Roll = roll,
            StunDamageDealt = damage,
            TallyDelta = damage,
            LogLevel = damage > 0 ? LogLevel.Failure : LogLevel.Info,
        };
    }
}
