namespace SR3Decker.Data.Ic;

/// <summary>
/// IC visibility state per SR3 p.209 — tracks whether the IC has noticed the decker.
/// </summary>
public enum IcVisibilityState
{
    /// <summary>IC is present but hasn't spotted the decker yet.</summary>
    Searching,

    /// <summary>IC has spotted the decker and may act (reactive) or engage (proactive).</summary>
    Spotted,

    /// <summary>IC is actively engaged in cybercombat.</summary>
    Engaging,
}
