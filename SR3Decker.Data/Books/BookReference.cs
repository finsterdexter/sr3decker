namespace SR3Decker.Data.Books;

/// <summary>Citation pointing into an SR3 source book (e.g., sr3 p.210, mat p.95).</summary>
public sealed record BookReference(string BookAbbreviation, int Page)
{
    public override string ToString() => $"{BookAbbreviation} p.{Page}";
}
