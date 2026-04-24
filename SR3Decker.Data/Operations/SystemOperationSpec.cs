using SR3Decker.Data.Books;
using SR3Decker.Data.Hosts;

namespace SR3Decker.Data.Operations;

/// <summary>
/// Static definition of a system operation — what subsystem it hits, what utility it requires,
/// which test category it follows, and the TN formula text. Loaded from the sidecar DB.
/// </summary>
public sealed record SystemOperationSpec
{
    public required SystemOperationKind Kind { get; init; }
    public required string DisplayName { get; init; }
    public Subsystem? TargetSubsystem { get; init; }
    public TestCategory Category { get; init; } = TestCategory.Interrogation;
    public string? RequiredUtility { get; init; }
    public int TallyModifier { get; init; }
    public string? TargetNumberFormula { get; init; }
    public BookReference? Source { get; init; }
    public string? Description { get; init; }
}
