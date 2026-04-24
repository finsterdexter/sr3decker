using SR3Decker.Data.Ic;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Dice;

namespace SR3Decker.Simulation.Ic.Behaviors;

/// <summary>
/// Psychotropic Black IC (SR3 core p.230, Matrix supp.): mental attack — stun damage + persistent
/// ongoing psychotropic effect (phobia / compulsion).
/// </summary>
public sealed class PsychotropicIcBehavior : IcBehaviorBase
{
    public PsychotropicIcBehavior(DiceRoller dice) : base(dice) { }
    public override IcType Type => IcType.Psychotropic;

    public override IcActionResult ExecuteTurn(IcInstance ic, MatrixSession session)
    {
        var roll = RollAgainstPersonaBod(ic, session, $"{ic.Definition.DisplayName} psychotropic assault");
        if (roll.Successes > 0)
        {
            session.PersonaStun.BoxesFilled += roll.Successes;
            session.ActiveOngoingOperations.Add($"Psychotropic conditioning (r{ic.Rating})");
        }
        return new IcActionResult
        {
            Summary = roll.Successes > 0
                ? $"Psychotropic IC strikes — {roll.Successes} stun + conditioning imprint."
                : "Psychotropic IC fails to breach.",
            Roll = roll,
            StunDamageDealt = roll.Successes,
            TallyDelta = roll.Successes,
            LogLevel = roll.Successes > 0 ? LogLevel.Critical : LogLevel.Info,
        };
    }
}
