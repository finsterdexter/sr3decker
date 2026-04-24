using SR3Decker.Data.Decker;

namespace SR3Decker.Simulation.CrossDiscipline;

/// <summary>
/// Matrix supp. — an awakened character (Magician or Adept) operating via the Matrix.
/// Magical abilities do not function on Matrix icons (mana does not flow in the grid),
/// but certain mental concentration metamagics give small persona bonuses. This helper
/// exposes the tight set of legal adjustments so the session can apply them without
/// re-checking edge cases in the hot path.
/// </summary>
public static class AwakenedMatrixInterface
{
    /// <summary>
    /// Mentat-style concentration metamagic: +1 Computer skill die for the first test of a scene.
    /// The caller tracks "first test of scene" externally; this helper only provides the bonus value.
    /// </summary>
    public static int ConcentrationDiceBonus(bool hasConcentration) => hasConcentration ? 1 : 0;

    /// <summary>
    /// Astral perception is explicitly blocked inside the Matrix — returning false lets callers
    /// shortcut magical sensing tests instead of running full resolvers.
    /// </summary>
    public static bool CanAstrallyPerceive(Decker _) => false;

    /// <summary>
    /// Spell-casting on a Matrix icon is impossible (no mana in the grid); callers can use this
    /// to gate spellcasting UIs when the character is hot-sim logged in.
    /// </summary>
    public static bool CanCastSpellOnMatrixIcon(Decker _) => false;
}
