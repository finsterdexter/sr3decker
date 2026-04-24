using SR3Decker.Data.Ic;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Dice;

namespace SR3Decker.Simulation.Ic.Behaviors;

/// <summary>Ripper IC (SR3 core p.230): deals physical persona damage. Skips biofeedback reduction.</summary>
public sealed class RipperIcBehavior : IcBehaviorBase
{
    public RipperIcBehavior(DiceRoller dice) : base(dice) { }
    public override IcType Type => IcType.Ripper;

    public override IcActionResult ExecuteTurn(IcInstance ic, MatrixSession session)
    {
        var roll = RollAgainstPersonaBod(ic, session, $"{ic.Definition.DisplayName} rips");
        var damage = ResolveDamage(ic, roll.Successes);
        if (damage > 0)
        {
            // Bleed through biofeedback filter — doubles up the stun rate.
            session.PersonaStun.BoxesFilled += damage + (session.Decker.Cyberdeck.IccmBiofeedbackFilter ? 0 : damage / 2);
        }
        return new IcActionResult
        {
            Summary = damage > 0
                ? $"Ripper IC bypasses filter for {damage} stun ({ic.Definition.DamageCode})."
                : "Ripper IC misses.",
            Roll = roll,
            StunDamageDealt = damage,
            TallyDelta = damage,
            LogLevel = damage > 0 ? LogLevel.Critical : LogLevel.Info,
        };
    }
}
