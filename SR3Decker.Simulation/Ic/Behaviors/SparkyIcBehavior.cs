using SR3Decker.Data.Ic;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Dice;

namespace SR3Decker.Simulation.Ic.Behaviors;

/// <summary>
/// Sparky IC (SR3 core p.230): like Blaster but escalated — damage hits both deck AND persona.
/// </summary>
public sealed class SparkyIcBehavior : IcBehaviorBase
{
    public SparkyIcBehavior(DiceRoller dice) : base(dice) { }
    public override IcType Type => IcType.Sparky;

    public override IcActionResult ExecuteTurn(IcInstance ic, MatrixSession session)
    {
        var roll = RollAgainstPersonaBod(ic, session, $"{ic.Definition.DisplayName} sparky surge");
        var damage = ResolveDamage(ic, roll.Successes);
        var stun = damage / 2;
        if (damage > 0)
        {
            session.DeckPhysical.BoxesFilled += damage;
            session.PersonaStun.BoxesFilled += stun;
        }
        return new IcActionResult
        {
            Summary = damage > 0
                ? $"Sparky IC: {damage} deck damage + {stun} stun ({ic.Definition.DamageCode})."
                : "Sparky IC fails to spike through.",
            Roll = roll,
            DeckDamageDealt = damage,
            StunDamageDealt = stun,
            TallyDelta = damage,
            LogLevel = damage > 0 ? LogLevel.Critical : LogLevel.Info,
        };
    }
}
