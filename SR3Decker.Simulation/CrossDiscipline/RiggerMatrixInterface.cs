using SR3Decker.Data.Decker;

namespace SR3Decker.Simulation.CrossDiscipline;

/// <summary>
/// Matrix supp. — a rigger-who-is-also-a-decker running a cyberterminal from inside a vehicle
/// control rig (VCR). Gives the rigger access to Matrix operations at reduced Reaction due to
/// split focus, and gives a decker an indirect way to pilot drones mid-run. Core trade-off:
/// Reaction is capped at the lower of (VCR Reaction, Deck I/O Speed / 100).
/// </summary>
public static class RiggerMatrixInterface
{
    public static int EffectiveReaction(Decker decker, int vcrReaction, int vcrRating)
    {
        var ioCap = decker.Cyberdeck.IoSpeed / 100;
        // VCR gives a flat bonus to its rated Reaction; cyberdeck I/O caps the benefit.
        return Math.Min(vcrReaction + vcrRating, decker.Reaction + ioCap);
    }

    public static int MatrixInitiativeDice(Decker _, int vcrRating) =>
        Math.Min(4, 1 + vcrRating);
}
