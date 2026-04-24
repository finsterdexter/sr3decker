using SR3Decker.Data.Ic;

namespace SR3Decker.Data.Hosts;

/// <summary>
/// One row of a security sheaf (SR3 core p.210).
/// When the host tally reaches <see cref="TallyTrigger"/>, the associated
/// <see cref="Action"/> fires. For Launch-IC steps, <see cref="IcType"/> and
/// <see cref="IcRating"/> identify the intruding construct.
/// </summary>
public sealed record SheafStep
{
    public required int TallyTrigger { get; init; }
    public required SheafAction Action { get; init; }
    public IcType? IcType { get; init; }
    public int? IcRating { get; init; }
    public string? Notes { get; init; }
}
