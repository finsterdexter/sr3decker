using SR3Decker.Data.Books;

namespace SR3Decker.Data.Deck;

/// <summary>
/// One row under sr3gen's <c>decks</c> table whose <c>category_tree</c> starts with
/// <c>Cyberdeck system additions</c> — off-line storage, cyberterminal upgrades, wireless interfaces,
/// credstick readers, satellite dishes, trodes, etc. (SR3 core p.208 gear + Matrix supp. p.52–67).
/// </summary>
public sealed record CyberdeckAddition
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    /// <summary>Full category path as stored in the DB, e.g. <c>Cyberdeck system additions > Off-line Storage</c>.</summary>
    public required string CategoryTree { get; init; }
    /// <summary>Top-level category segment under "Cyberdeck system additions" — e.g. <c>Off-line Storage</c>, <c>Credistick Readers</c>.</summary>
    public string Category { get; init; } = "";
    /// <summary>Availability string as stored (e.g. "2/24hrs", "Always", "4/14days").</summary>
    public string? Availability { get; init; }
    public int Cost { get; init; }
    public decimal StreetIndex { get; init; }
    public BookReference? Source { get; init; }
}
