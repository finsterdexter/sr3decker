namespace SR3Decker.Data.Frames;

/// <summary>
/// Matrix supp. p.88 — semi-autonomous Matrix programs the decker can deploy.
/// Dumb frames follow a scripted pilot target; smart frames can adapt; agents are fully autonomous.
/// </summary>
public enum FrameType
{
    DumbFrame,
    SmartFrame,
    Agent,
}
