namespace SR3Decker.Data.Programs;

/// <summary>
/// A program option applied at programming time (Matrix supp. pp.82–87).
/// Options modify a program's size and/or cost and may unlock extra behavior.
/// </summary>
public sealed record ProgramOption(
    string Name,
    decimal SizeMultiplier = 1.0m,
    decimal CostMultiplier = 1.0m,
    string? Description = null);
