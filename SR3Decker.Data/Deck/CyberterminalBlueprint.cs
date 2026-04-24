namespace SR3Decker.Data.Deck;

/// <summary>
/// Matrix supp. p.52–67 — a cyberterminal assembly (blueprint). The player picks an MPCP rating
/// + component choices (persona ratings, memory, IO speed, hardening, optional modules); the
/// builder computes total cost, Availability, and legal TN for construction.
/// </summary>
public sealed record CyberterminalBlueprint
{
    public required string Name { get; init; }
    public required int Mpcp { get; init; }

    public required int PersonaBod { get; init; }
    public required int PersonaEvasion { get; init; }
    public required int PersonaMasking { get; init; }
    public required int PersonaSensor { get; init; }

    public required int Hardening { get; init; }
    public required int ActiveMemory { get; init; }
    public required int StorageMemory { get; init; }
    public required int IoSpeed { get; init; }

    public int ResponseIncrease { get; init; }
    public bool IccmBiofeedbackFilter { get; init; }
    public bool RealityFilter { get; init; }

    public IReadOnlyList<CyberterminalModule> Modules { get; init; } = Array.Empty<CyberterminalModule>();
}

/// <summary>One optional module bolted onto a cyberterminal build (e.g. wireless link, satellite uplink).</summary>
public sealed record CyberterminalModule
{
    public required string Name { get; init; }
    public required int SizeMp { get; init; }
    public int Rating { get; init; }
    public int CostNuyen { get; init; }
}
