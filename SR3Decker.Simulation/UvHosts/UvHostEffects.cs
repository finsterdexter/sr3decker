using SR3Decker.Data.Decker;
using SR3Decker.Data.Hosts;
using SR3Decker.Data.Ic;

namespace SR3Decker.Simulation.UvHosts;

/// <summary>
/// Matrix supp. p.48–50 — UV (ultraviolet) hosts are full-sensory virtual environments.
/// Decker without a Reality Filter eats a +2 TN modifier on every persona test; all IC
/// launched by the sheaf is proactive regardless of its normal class; the "real" icon
/// bleedthrough means a decker who crashes in a UV host always risks dumpshock.
/// </summary>
public static class UvHostEffects
{
    public static bool IsUv(Host host) =>
        host.Color == SystemColor.Ultraviolet;

    /// <summary>Per-test TN penalty applied to all decker Matrix Tests inside a UV host.</summary>
    public static int MatrixTestPenalty(Host host, Decker decker) =>
        IsUv(host) && !decker.Cyberdeck.RealityFilter ? 2 : 0;

    /// <summary>Host System Test bonus dice inside a UV host (systems run "hot").</summary>
    public static int SystemTestBonusDice(Host host) =>
        IsUv(host) ? 2 : 0;

    /// <summary>Force every IC inside a UV host to proactive mode.</summary>
    public static IcDefinition ForceProactiveIfUv(IcDefinition definition, Host host) =>
        IsUv(host) && !definition.IsProactive
            ? definition with { IsProactive = true }
            : definition;

    /// <summary>Dumpshock damage box multiplier for a UV-host forced disconnect (supp. p.49).</summary>
    public static int DumpshockMultiplier(Host host) => IsUv(host) ? 2 : 1;
}
