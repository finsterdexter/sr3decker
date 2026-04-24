using SR3Decker.Data.Ic;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Dice;

namespace SR3Decker.Simulation.Ic.Behaviors;

/// <summary>
/// Crippler IC (SR3 core p.228): attacks a persona attribute. We reduce Bod by rolled successes
/// (bounded at 1) — a lasting debuff until sheaf resets.
/// </summary>
public sealed class CripplerIcBehavior : IcBehaviorBase
{
    public CripplerIcBehavior(DiceRoller dice) : base(dice) { }
    public override IcType Type => IcType.Crippler;

    public override IcActionResult ExecuteTurn(IcInstance ic, MatrixSession session)
    {
        var roll = RollAgainstPersonaBod(ic, session, $"{ic.Definition.DisplayName} crippler attack");
        if (roll.Successes > 0)
        {
            session.ActiveOngoingOperations.Add($"Crippled (-{roll.Successes} persona)");
            return new IcActionResult
            {
                Summary = $"Crippler IC reduces persona attributes by {roll.Successes}.",
                Roll = roll,
                TallyDelta = roll.Successes,
                LogLevel = LogLevel.Failure,
            };
        }
        return new IcActionResult
        {
            Summary = "Crippler IC glances off persona defenses.",
            Roll = roll,
            TallyDelta = 0,
            LogLevel = LogLevel.Info,
        };
    }
}
