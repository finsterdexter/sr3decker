using SR3Decker.Data.Books;

namespace SR3Decker.Data.Gear;

/// <summary>
/// One row from sr3gen's <c>gear_electronics</c> table joined to <c>gear</c> — electronics-gear
/// attributes (pocket secretaries, transceivers, credstick readers, skillsofts, ECCM units, etc.).
/// Each field is stored verbatim as the DB has it; null/empty fields are normalized to null.
/// </summary>
public sealed record ElectronicsGearEntry
{
    public required int Id { get; init; }
    public required int GearId { get; init; }
    public required string GearName { get; init; }
    public string? GearCategoryTree { get; init; }
    /// <summary>Signal magnification (mostly blank for non-transceiver rows).</summary>
    public string? Mag { get; init; }
    /// <summary>Electronics sub-type — e.g. Nav, Mem, BTL, Juk, Active, Data, Know, Lingua.</summary>
    public string? Type { get; init; }
    public string? Rating { get; init; }
    /// <summary>Memory in megapulses, as stored.</summary>
    public string? Memory { get; init; }
    public string? Form { get; init; }
    /// <summary>ECCM rating, for countermeasures gear.</summary>
    public string? Eccm { get; init; }
    public string? DataEncryption { get; init; }
    public string? CommEncryption { get; init; }
    public string? Legal { get; init; }
    public BookReference? Source { get; init; }
}
