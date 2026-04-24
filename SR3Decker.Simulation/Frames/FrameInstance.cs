using SR3Decker.Data.Frames;
using SR3Decker.Data.Hosts;

namespace SR3Decker.Simulation.Frames;

/// <summary>
/// A live frame the decker has deployed inside a host. Matrix supp. p.88–91: dumb frames
/// execute a single scripted pilot; smart frames adapt; agents are fully autonomous and
/// get a full persona suite. Tracks condition + pilot target so the session can drive it
/// each round.
/// </summary>
public sealed class FrameInstance
{
    public required FrameDefinition Definition { get; init; }
    public required string PilotObjective { get; init; }
    public Host? CurrentHost { get; set; }
    public int CascadeDamage { get; set; }
    public bool Crashed { get; set; }

    /// <summary>Smart frames and Agents get to spend their own pool each turn; dumb frames do not.</summary>
    public int TaskingPool => Definition.Type switch
    {
        FrameType.DumbFrame => 0,
        FrameType.SmartFrame => Definition.Rating,
        FrameType.Agent => Definition.Rating * 2,
        _ => 0,
    };
}
