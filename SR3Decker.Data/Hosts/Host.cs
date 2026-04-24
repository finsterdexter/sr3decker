using SR3Decker.Data.Books;
using SR3Decker.Data.Paydata;

namespace SR3Decker.Data.Hosts;

/// <summary>
/// A matrix host (SR3 core p.203–210). The overall security rating and per-subsystem
/// ratings drive System Test TNs and tally accrual rates.
/// </summary>
public sealed record Host
{
    public int Id { get; init; }
    public required string Name { get; init; }
    public required SystemColor Color { get; init; }
    public required int SecurityRating { get; init; }

    public IReadOnlyList<SubsystemRating> Subsystems { get; init; } = Array.Empty<SubsystemRating>();
    public SecuritySheaf Sheaf { get; init; } = new();
    public IReadOnlyList<PaydataFile> PaydataFiles { get; init; } = Array.Empty<PaydataFile>();

    public BookReference? Source { get; init; }
    public string? Description { get; init; }
}
