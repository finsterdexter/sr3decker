namespace SR3Decker.Data.Otaku;

/// <summary>
/// Matrix supp. chapter on Otaku — a decker-analog who does not use a cyberdeck. Has an
/// innate Matrix connection (Live persona ratings); no program loadout, no cyberdeck.
/// </summary>
public sealed record Otaku
{
    public required string Name { get; init; }
    public required int Computer { get; init; }
    public required int Intelligence { get; init; }
    public required int Reaction { get; init; }

    public required int LiveBod { get; init; }
    public required int LiveEvasion { get; init; }
    public required int LiveMasking { get; init; }
    public required int LiveSensor { get; init; }

    /// <summary>Channeling replaces programs — rated talents the Otaku runs natively.</summary>
    public required IReadOnlyList<Channel> Channels { get; init; }

    public required int ChannelingGrade { get; init; }
    public required int KarmaPoolMax { get; init; }
}

public sealed record Channel
{
    public required string Name { get; init; }
    public required int Rating { get; init; }
}
