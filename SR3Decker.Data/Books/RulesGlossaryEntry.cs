namespace SR3Decker.Data.Books;

/// <summary>One row from the sr3gen <c>rules_glossary</c> table — keyed rule snippet with book/page citation.</summary>
public sealed record RulesGlossaryEntry
{
    public required string Key { get; init; }
    public required string Title { get; init; }
    public required string Body { get; init; }
    public string? CostNote { get; init; }
    public BookReference? Source { get; init; }
}
