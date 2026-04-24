namespace SR3Decker.Data.Operations;

/// <summary>
/// Test category for a system operation (Matrix supp. p.95).
/// Drives how many System Tests roll and how tally accrues.
/// </summary>
public enum TestCategory
{
    /// <summary>One-shot interrogation — single System Test at attempt time.</summary>
    Interrogation,
    /// <summary>Ongoing — periodic System Tests while the operation persists.</summary>
    Ongoing,
    /// <summary>Monitored — System Test occurs per action taken under the operation.</summary>
    Monitored,
}
