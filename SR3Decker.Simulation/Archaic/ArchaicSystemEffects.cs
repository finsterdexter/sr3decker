using SR3Decker.Data.Hosts;

namespace SR3Decker.Simulation.Archaic;

/// <summary>
/// Matrix supp. p.51 — archaic / legacy hosts. Pre-Crash-2.0 systems that don't fit the
/// modern Blue–Red ladder: they have idiosyncratic security models, slower interface, and
/// missing subsystems (typically no Slave). Deckers on archaic hosts:
/// get +2 dice on Control tests (simpler security logic) but cannot use modern masking
/// utilities effectively (−2 DF), and the host cannot launch Black IC.
/// </summary>
public static class ArchaicSystemEffects
{
    /// <summary>Archaic hosts are flagged by description convention "archaic" — GM-selected.</summary>
    public static bool IsArchaic(Host host) =>
        host.Description is not null
        && host.Description.Contains("archaic", StringComparison.OrdinalIgnoreCase);

    public static int ControlTestBonusDice(Host host) => IsArchaic(host) ? 2 : 0;

    public static int DetectionFactorPenalty(Host host) => IsArchaic(host) ? 2 : 0;

    public static bool DisallowsBlackIc(Host host) => IsArchaic(host);
}
