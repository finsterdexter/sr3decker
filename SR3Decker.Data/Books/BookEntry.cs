namespace SR3Decker.Data.Books;

/// <summary>One row from sr3gen's <c>books</c> table — abbreviation ↔ full title lookup.</summary>
public sealed record BookEntry
{
    public required int Id { get; init; }
    public required string Abbreviation { get; init; }
    public required string Title { get; init; }
    /// <summary>
    /// sr3gen's "load by default" flag marks books that are enabled out-of-the-box
    /// (SR3 core, Matrix, Man and Machine, Cannon Companion, Magic in the Shadows, Companion).
    /// </summary>
    public bool LoadAsDefault { get; init; }
}
