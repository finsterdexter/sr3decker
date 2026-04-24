using SR3Decker.Data.Combat;

namespace SR3Decker.Simulation.Combat;

/// <summary>
/// Converts SR3 damage codes into condition-monitor boxes, applying the staging rules
/// (2 net successes stage the damage up one level; 2 net defender successes stage down).
/// </summary>
public static class DamageResolver
{
    private static readonly DamageCode[] Levels =
    [
        DamageCode.Light,
        DamageCode.Medium,
        DamageCode.Serious,
        DamageCode.Deadly,
    ];

    public static int BaseBoxes(DamageCode code) => code switch
    {
        DamageCode.Light => 1,
        DamageCode.Medium => 3,
        DamageCode.Serious => 6,
        DamageCode.Deadly => 10,
        _ => 1,
    };

    /// <summary>Stage the damage up or down based on net successes (2 successes = 1 stage).</summary>
    public static DamageCode Stage(DamageCode baseCode, int netSuccesses)
    {
        var idx = Array.IndexOf(Levels, baseCode);
        var stages = netSuccesses / 2;
        return Levels[Math.Clamp(idx + stages, 0, Levels.Length - 1)];
    }

    /// <summary>Resolve final box count from base damage code and net successes.</summary>
    public static int ResolveBoxes(DamageCode baseCode, int netSuccesses)
        => BaseBoxes(Stage(baseCode, netSuccesses));

    /// <summary>Parse a damage-code string ("L", "M", "S", "D") into the enum.</summary>
    public static DamageCode? Parse(string? code) => code?.Trim().ToUpperInvariant() switch
    {
        "L" => DamageCode.Light,
        "M" => DamageCode.Medium,
        "S" => DamageCode.Serious,
        "D" => DamageCode.Deadly,
        _ => null,
    };
}
