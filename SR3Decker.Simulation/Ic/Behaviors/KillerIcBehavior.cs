using SR3Decker.Data.Ic;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Dice;

namespace SR3Decker.Simulation.Ic.Behaviors;

/// <summary>Killer IC (SR3 core p.230): standard persona attack. Successes → stun damage.</summary>
public sealed class KillerIcBehavior : IcBehaviorBase
{
    public KillerIcBehavior(DiceRoller dice) : base(dice) { }
    public override IcType Type => IcType.Killer;

    public override IcActionResult ExecuteTurn(IcInstance ic, MatrixSession session)
    {
        var roll = RollAgainstPersonaBod(ic, session, $"{ic.Definition.DisplayName} strikes");
        var damage = ResolveDamage(ic, roll.Successes);
        if (damage > 0)
        {
            session.PersonaStun.BoxesFilled += damage;
        }
        return new IcActionResult
        {
            Summary = damage > 0
                ? $"Killer IC deals {damage} stun ({ic.Definition.DamageCode})."
                : "Killer IC swings wide.",
            Roll = roll,
            StunDamageDealt = damage,
            TallyDelta = damage,
            LogLevel = damage > 0 ? LogLevel.Failure : LogLevel.Info,
        };
    }
}
