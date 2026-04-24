using SR3Decker.Data.Ic;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Dice;

namespace SR3Decker.Simulation.Ic.Behaviors;

/// <summary>
/// Shield IC (SR3 core p.228): defensive. Doesn't attack; instead protects allied IC or host subsystems.
/// We model that by applying a defensive ongoing effect to the session.
/// </summary>
public sealed class ShieldIcBehavior : IcBehaviorBase
{
    public ShieldIcBehavior(DiceRoller dice) : base(dice) { }
    public override IcType Type => IcType.ShieldIc;

    public override IcActionResult ExecuteTurn(IcInstance ic, MatrixSession session)
    {
        session.ActiveOngoingOperations.Add($"Shield IC r{ic.Rating} defending host");
        return new IcActionResult
        {
            Summary = $"{ic.Definition.DisplayName} buffs host defenses.",
            TallyDelta = 0,
            LogLevel = LogLevel.Warning,
        };
    }
}
