namespace SR3Decker.Data.Ic;

/// <summary>
/// IC constructs from SR3 core p.227–230 plus Matrix supp. expansions.
/// Each type maps to a concrete IC behavior in the simulation layer.
/// </summary>
public enum IcType
{
    // White IC (SR3 core p.227)
    Probe,
    Scout,
    Barrier,
    Trace,
    TarBaby,
    Scramble,
    // Gray IC (SR3 core p.228)
    Construct,
    ShieldIc,
    Crippler,
    Marker,
    TarPit,
    // Black IC (SR3 core p.230, supp.)
    Psychotropic,
    Blaster,
    Sparky,
    Killer,
    Ripper,
    NonLethalBlack,
    // Supplement additions
    Pavlov,
    DataBomb,
}
