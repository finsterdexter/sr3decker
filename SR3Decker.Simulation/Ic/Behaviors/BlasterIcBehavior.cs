using SR3Decker.Data.Ic;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Dice;

namespace SR3Decker.Simulation.Ic.Behaviors;

/// <summary>Blaster IC (SR3 core p.230): hits the cyberdeck hard. Rating-in-deck-damage on a hit.</summary>
public sealed class BlasterIcBehavior : IcBehaviorBase
{
    public BlasterIcBehavior(DiceRoller dice) : base(dice) { }
    public override IcType Type => IcType.Blaster;

    public override IcActionResult ExecuteTurn(IcInstance ic, MatrixSession session)
    {
        var roll = RollAgainstPersonaBod(ic, session, $"{ic.Definition.DisplayName} blaster attack");
        var damage = ResolveDamage(ic, roll.Successes);
        if (damage > 0)
        {
            session.DeckPhysical.BoxesFilled += damage;
        }
        return new IcActionResult
        {
            Summary = damage > 0
                ? $"Blaster IC melts {damage} deck boxes ({ic.Definition.DamageCode})."
                : "Blaster IC misses.",
            Roll = roll,
            DeckDamageDealt = damage,
            TallyDelta = damage,
            LogLevel = damage > 0 ? LogLevel.Failure : LogLevel.Info,
        };
    }
}
