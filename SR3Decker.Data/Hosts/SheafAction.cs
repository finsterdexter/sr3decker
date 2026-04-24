namespace SR3Decker.Data.Hosts;

/// <summary>
/// What a security sheaf step does when its tally threshold is crossed
/// (SR3 core p.210–212, Matrix supp. "Security Sheaf").
/// </summary>
public enum SheafAction
{
    LaunchIc,
    PassiveAlert,
    ActiveAlert,
    Trace,
    ShutdownHost,
    ResetHost,
    Custom,
}
