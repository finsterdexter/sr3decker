namespace SR3Decker.Data.Icons;

/// <summary>
/// A decker's matrix icon — cosmetic only, no rules impact.
/// Players can describe their persona's appearance here.
/// </summary>
public sealed record Icon(string Name, string? Description = null);
