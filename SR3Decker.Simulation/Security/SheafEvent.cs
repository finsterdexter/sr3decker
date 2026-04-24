using SR3Decker.Data.Hosts;

namespace SR3Decker.Simulation.Security;

/// <summary>A single sheaf step that triggered — consumed by the session service + UI.</summary>
public sealed record SheafEvent(SheafStep Step, int TallyAtTrigger);
