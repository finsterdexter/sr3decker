namespace SR3Decker.Data.Grids;

/// <summary>Kinds of jackpoints a decker can connect through (Matrix supp. p.30–32).</summary>
public enum JackpointType
{
    /// <summary>A direct public hardwired connection — e.g., a bar terminal.</summary>
    Hardwired,
    /// <summary>A wireless connection via the decker's own transceiver.</summary>
    Wireless,
    /// <summary>Connection through a decker's datajack into a public terminal.</summary>
    Datajack,
    /// <summary>Trodes — non-cyberware induction interface.</summary>
    Trodes,
}
