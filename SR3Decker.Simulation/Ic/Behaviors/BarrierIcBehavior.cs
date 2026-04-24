using SR3Decker.Data.Ic;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Dice;

namespace SR3Decker.Simulation.Ic.Behaviors;

/// <summary>
/// Barrier IC (SR3 core p.227): blocks traffic. It does not attack — it passively imposes a TN
/// bump on the decker's next operation. We model that here by tagging a bump on the session's
/// ongoing-ops list; UI and resolver can consume it on the next test.
/// </summary>
public sealed class BarrierIcBehavior : IcBehaviorBase
{
    public BarrierIcBehavior(DiceRoller dice) : base(dice) { }
    public override IcType Type => IcType.Barrier;

    public override IcActionResult ExecuteTurn(IcInstance ic, MatrixSession session)
    {
        session.ActiveOngoingOperations.Add($"Barrier IC r{ic.Rating} active");
        return new IcActionResult
        {
            Summary = $"{ic.Definition.DisplayName} walls the node — subsequent tests bump TN.",
            TallyDelta = 0,
            LogLevel = LogLevel.Warning,
        };
    }
}
