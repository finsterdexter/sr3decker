using SR3Decker.Data.Deck;
using SR3Decker.Data.Icons;
using SR3Decker.Data.Programs;

namespace SR3Decker.Data.Decker;

/// <summary>
/// The player-character's decker — everything needed to run the matrix.
/// Condition monitors and pool allocations live in the live session; this is the stable loadout.
/// </summary>
public sealed record Decker
{
    public required string Name { get; init; }
    public required int ComputerSkill { get; init; }
    public required int Intelligence { get; init; }
    public required int Reaction { get; init; }
    public required int Willpower { get; init; }

    public int KarmaPoolMax { get; init; }
    public int CombatPoolMax { get; init; }

    public required Cyberdeck Cyberdeck { get; init; }
    public IReadOnlyList<Program> LoadedPrograms { get; init; } = Array.Empty<Program>();
    public Icon? Icon { get; init; }

    /// <summary>Hacking pool = Intelligence + Computer skill (SR3 core p.207).</summary>
    public int HackingPoolMax => Intelligence + ComputerSkill;
}
