using SR3Decker.Data.Ic;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Dice;

namespace SR3Decker.Simulation.Ic.Behaviors;

/// <summary>
/// Scramble IC (SR3 core p.227): crashes a utility. On a hit, we crash the lowest-rated
/// loaded program on the decker's deck (simplification — the book lets the IC pick).
/// </summary>
public sealed class ScrambleIcBehavior : IcBehaviorBase
{
    public ScrambleIcBehavior(DiceRoller dice) : base(dice) { }
    public override IcType Type => IcType.Scramble;

    public override IcActionResult ExecuteTurn(IcInstance ic, MatrixSession session)
    {
        var roll = RollAgainstDetectionFactor(ic, session, $"{ic.Definition.DisplayName} scrambles utilities");
        if (roll.Successes > 0)
        {
            var target = session.Decker.LoadedPrograms
                .OrderBy(p => p.Rating).FirstOrDefault()?.Name ?? "utility";
            session.ActiveOngoingOperations.Add($"Scrambled: {target}");
            return new IcActionResult
            {
                Summary = $"Scramble IC crashes {target}.",
                Roll = roll,
                TallyDelta = roll.Successes,
                LogLevel = LogLevel.Failure,
            };
        }
        return new IcActionResult
        {
            Summary = "Scramble IC fails to hook a utility.",
            Roll = roll,
            TallyDelta = 0,
            LogLevel = LogLevel.Info,
        };
    }
}
