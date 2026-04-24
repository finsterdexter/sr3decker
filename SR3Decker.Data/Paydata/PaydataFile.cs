using SR3Decker.Data.Hosts;

namespace SR3Decker.Data.Paydata;

/// <summary>Paydata file sitting in a host's Files subsystem (Matrix supp. p.49–50).</summary>
public sealed record PaydataFile
{
    public int Id { get; init; }
    public required string Name { get; init; }
    public int SizeMp { get; init; }
    public SystemColor FileColor { get; init; } = SystemColor.Green;
    public int FileRating { get; init; }
    public int EncryptionRating { get; init; }
    public int StreetValueNuyen { get; init; }
}
