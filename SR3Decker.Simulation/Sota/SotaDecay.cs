using SR3Decker.Data.Deck;
using SR3Decker.Data.Programs;

namespace SR3Decker.Simulation.Sota;

/// <summary>
/// Matrix supp. p.29 — SOTA (state-of-the-art) decay. Cyberdecks and programs lose one effective
/// point of rating per "SOTA cycle" (roughly every six months of in-game time) unless the decker
/// pays upkeep to stay current. This helper applies one decay tick and produces the updated deck
/// and program list; callers track calendar time externally.
/// </summary>
public static class SotaDecay
{
    /// <summary>
    /// Apply one SOTA tick. Every persona rating, hardening, response increase, and program rating
    /// drops by 1; values floor at 1 so nothing disappears outright. Returns a fresh record so the
    /// caller can keep the pre-decay state if they want to compare.
    /// </summary>
    public static Cyberdeck DecayDeck(Cyberdeck deck) => deck with
    {
        PersonaBod = Math.Max(1, deck.PersonaBod - 1),
        PersonaEvasion = Math.Max(1, deck.PersonaEvasion - 1),
        PersonaMasking = Math.Max(1, deck.PersonaMasking - 1),
        PersonaSensor = Math.Max(1, deck.PersonaSensor - 1),
        Hardening = Math.Max(0, deck.Hardening - 1),
        ResponseIncrease = Math.Max(0, deck.ResponseIncrease - 1),
    };

    public static Program DecayProgram(Program program) => program with
    {
        Rating = Math.Max(1, program.Rating - 1),
    };

    /// <summary>Nuyen upkeep required to skip this cycle's decay on a deck (supp. p.29).</summary>
    public static int DeckUpkeepNuyen(Cyberdeck deck) =>
        deck.Mpcp * deck.Mpcp * 500;

    /// <summary>Nuyen upkeep required to skip this cycle's decay on a program (supp. p.29).</summary>
    public static int ProgramUpkeepNuyen(Program program) =>
        program.Rating * program.Rating * 100;
}
