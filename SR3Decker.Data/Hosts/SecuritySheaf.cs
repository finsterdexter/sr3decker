namespace SR3Decker.Data.Hosts;

/// <summary>
/// A host's security sheaf (SR3 core p.210). Steps are evaluated in tally order;
/// the runner advances past every step whose trigger threshold has been reached.
/// </summary>
public sealed record SecuritySheaf
{
    public IReadOnlyList<SheafStep> Steps { get; init; } = Array.Empty<SheafStep>();
}
