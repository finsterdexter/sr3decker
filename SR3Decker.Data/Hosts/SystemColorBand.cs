namespace SR3Decker.Data.Hosts;

/// <summary>
/// Rating band for a host security colour (SR3 core p.205). E.g., Blue covers 1–3.
/// Loaded from the sidecar <c>system_colors</c> table.
/// </summary>
public sealed record SystemColorBand(
    SystemColor Color,
    int MinRating,
    int MaxRating,
    string? TypicalUse);
