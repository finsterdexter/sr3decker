using SR3Decker.Data.Hosts;
using SR3Decker.Data.Paydata;
using SR3Decker.Simulation.Dice;

namespace SR3Decker.Simulation.Paydata;

/// <summary>
/// Procedural paydata generator per SR3 Matrix supplement p.49–50 value tables.
/// Creates <see cref="PaydataFile"/> instances whose street value scales with host
/// color, security rating, file size, and encryption level.
/// </summary>
public static class PaydataGenerator
{
    private static int _nextId = 1;

    /// <summary>
    /// Generate 0–3 paydata files for a host. Higher-rated / darker-color hosts produce
    /// more files, higher encryption, and larger base values.
    /// </summary>
    public static IReadOnlyList<PaydataFile> GenerateForHost(Host host, IRandomProvider random)
    {
        var count = FileCount(host, random);
        if (count == 0) return Array.Empty<PaydataFile>();

        var files = new List<PaydataFile>(count);
        for (var i = 0; i < count; i++)
        {
            files.Add(BuildFile(host, random));
        }
        return files;
    }

    private static int FileCount(Host host, IRandomProvider random)
    {
        // Hosts rated 3–5: 0–1 files. 6–9: 1–2. 10+: 1–3.
        var max = host.SecurityRating <= 5 ? 1 : host.SecurityRating <= 9 ? 2 : 3;
        var roll = random.Next(1, 7); // 1d6
        return roll <= 2 ? 0 : roll <= 4 ? Math.Min(1, max) : max;
    }

    private static PaydataFile BuildFile(Host host, IRandomProvider random)
    {
        var sizeMp = random.Next(1, 7) + host.SecurityRating / 2; // 1d6 + rating/2
        var color = PickColor(host.Color, random);
        var fileRating = Math.Max(1, host.SecurityRating + random.Next(-1, 2));
        var encryption = host.SecurityRating >= 10 ? random.Next(4, 9)
            : host.SecurityRating >= 7 ? random.Next(2, 6)
            : random.Next(0, 4);

        var baseValue = BaseValueForColor(color, random);
        var ratingMultiplier = 1.0 + (fileRating * 0.15);
        var sizeMultiplier = 1.0 + (sizeMp * 0.1);
        var encryptionBonus = 1.0 + (encryption * 0.2);

        var streetValue = (int)(baseValue * ratingMultiplier * sizeMultiplier * encryptionBonus);
        var fenceValue = (int)(streetValue * (0.5 + (random.Next(0, 10001) / 10000.0) * 0.25)); // 50–75%

        var id = Interlocked.Increment(ref _nextId);

        return new PaydataFile
        {
            Id = id,
            Name = GenerateName(color, id),
            SizeMp = sizeMp,
            FileColor = color,
            FileRating = fileRating,
            EncryptionRating = encryption,
            StreetValueNuyen = streetValue,
            FenceValueNuyen = fenceValue,
        };
    }

    private static SystemColor PickColor(SystemColor hostColor, IRandomProvider random)
    {
        // Paydata color is usually the host color, occasionally one step darker or lighter.
        var roll = random.Next(1, 7);
        return roll switch
        {
            <= 4 => hostColor,
            5 => Lighter(hostColor),
            _ => Darker(hostColor),
        };
    }

    private static SystemColor Lighter(SystemColor c) => c switch
    {
        SystemColor.Green => SystemColor.Blue,
        SystemColor.Orange => SystemColor.Green,
        SystemColor.Red => SystemColor.Orange,
        SystemColor.Black => SystemColor.Red,
        SystemColor.Ultraviolet => SystemColor.Black,
        _ => SystemColor.Blue,
    };

    private static SystemColor Darker(SystemColor c) => c switch
    {
        SystemColor.Blue => SystemColor.Green,
        SystemColor.Green => SystemColor.Orange,
        SystemColor.Orange => SystemColor.Red,
        SystemColor.Red => SystemColor.Black,
        SystemColor.Black => SystemColor.Ultraviolet,
        _ => SystemColor.Ultraviolet,
    };

    private static int BaseValueForColor(SystemColor color, IRandomProvider random) => color switch
    {
        SystemColor.Blue => random.Next(500, 1501),
        SystemColor.Green => random.Next(1000, 5001),
        SystemColor.Orange => random.Next(3000, 15001),
        SystemColor.Red => random.Next(10000, 50001),
        SystemColor.Black => random.Next(25000, 100001),
        SystemColor.Ultraviolet => random.Next(50000, 250001),
        _ => 1000,
    };

    private static string GenerateName(SystemColor color, int id) => color switch
    {
        SystemColor.Blue => $"Public-Record-{id:D3}.dat",
        SystemColor.Green => $"Corp-Data-{id:D3}.enc",
        SystemColor.Orange => $"Restricted-{id:D3}.enc",
        SystemColor.Red => $"Classified-{id:D3}.blk",
        SystemColor.Black => $"Black-Ops-{id:D3}.blk",
        SystemColor.Ultraviolet => $"UV-Vault-{id:D3}.uvx",
        _ => $"Paydata-{id:D3}.dat",
    };
}
