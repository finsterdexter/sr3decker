using SR3Decker.Data.Books;

namespace SR3Decker.Data.Deck;

/// <summary>
/// A cyberdeck configuration (SR3 core p.206, Matrix supp. p.52–67).
/// MPCP is the Master Persona Control Program rating — caps every other persona rating.
/// </summary>
public sealed record Cyberdeck
{
    public int Id { get; init; }
    public required string Name { get; init; }

    public required int Mpcp { get; init; }
    public int Hardening { get; init; }
    public int ActiveMemory { get; init; }
    public int StorageMemory { get; init; }
    public int IoSpeed { get; init; }
    public int ResponseIncrease { get; init; }

    public bool IccmBiofeedbackFilter { get; init; }
    public bool RealityFilter { get; init; }

    public int PersonaBod { get; init; }
    public int PersonaEvasion { get; init; }
    public int PersonaMasking { get; init; }
    public int PersonaSensor { get; init; }

    public BookReference? Source { get; init; }
}
