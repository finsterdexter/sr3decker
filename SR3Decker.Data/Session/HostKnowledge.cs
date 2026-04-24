using SR3Decker.Data.Hosts;
using SR3Decker.Data.Ic;

namespace SR3Decker.Data.Session;

/// <summary>
/// What the decker has discovered about a given host — populated by successful Analyze ops.
/// Subsystem colour/rating only surface once they're in <see cref="RevealedSubsystems"/>.
/// Paydata files enter <see cref="DiscoveredPaydata"/> once Locate Paydata succeeds.
/// Icons other than the decker's own are added when Analyze Icon / Locate Decker succeeds.
/// </summary>
public sealed class HostKnowledge
{
    // Analyze Host revelation thresholds (SR3 core p.215)
    public bool HostColorKnown { get; set; }
    public bool HostSecurityRatingKnown { get; set; }
    public bool HostSecurityCodeKnown { get; set; }
    public bool HostAllInfoKnown { get; set; }

    public HashSet<Subsystem> RevealedSubsystems { get; } = new();
    public HashSet<Subsystem> RevealedSubsystemRatings { get; } = new();
    public HashSet<Subsystem> RevealedSubsystemCodes { get; } = new();
    public HashSet<int> DiscoveredPaydataIds { get; } = new();
    public HashSet<string> VisibleIconNames { get; } = new();

    /// <summary>Next revealed sheaf step index (0 = nothing known about upcoming steps).</summary>
    public int KnownSheafStepsCount { get; set; }

    /// <summary>Whether GM mode forces everything visible regardless of discovery state.</summary>
    public bool GmOverride { get; set; }

    public bool IsHostColorKnown => GmOverride || HostColorKnown;
    public bool IsHostSecurityRatingKnown => GmOverride || HostSecurityRatingKnown;
    public bool IsHostSecurityCodeKnown => GmOverride || HostSecurityCodeKnown;
    public bool IsHostAllInfoKnown => GmOverride || HostAllInfoKnown;

    public bool IsSubsystemTypeRevealed(Subsystem s) => GmOverride || RevealedSubsystems.Contains(s);
    public bool IsSubsystemRatingRevealed(Subsystem s) => GmOverride || RevealedSubsystemRatings.Contains(s);
    public bool IsSubsystemCodeRevealed(Subsystem s) => GmOverride || RevealedSubsystemCodes.Contains(s);
    public bool IsPaydataVisible(int paydataId) => GmOverride || DiscoveredPaydataIds.Contains(paydataId);
    public bool IsIconVisible(string iconName) =>
        GmOverride || VisibleIconNames.Contains(iconName, StringComparer.OrdinalIgnoreCase);
}
