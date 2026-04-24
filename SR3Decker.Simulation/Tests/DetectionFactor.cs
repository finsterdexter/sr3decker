using SR3Decker.Data.Decker;
using SR3Decker.Data.Programs;

namespace SR3Decker.Simulation.Tests;

/// <summary>
/// SR3 core p.207 (+ Matrix supp.): a decker's detection factor = (Masking persona rating + Sleaze rating) / 2,
/// plus any active masking utility bonuses. Hosts roll vs this TN on their System Tests.
/// </summary>
public static class DetectionFactor
{
    public static int Compute(Decker decker, IEnumerable<Program> activeMaskingUtilities)
    {
        var sleazeRating = activeMaskingUtilities
            .Where(p => string.Equals(p.Name, "Sleaze", StringComparison.OrdinalIgnoreCase))
            .Select(p => p.Rating)
            .DefaultIfEmpty(0)
            .Max();

        var df = (decker.Cyberdeck.PersonaMasking + sleazeRating) / 2;

        var cloak = activeMaskingUtilities
            .FirstOrDefault(p => string.Equals(p.Name, "Cloak", StringComparison.OrdinalIgnoreCase));
        if (cloak is not null) df += cloak.Rating / 2;

        return Math.Max(2, df);
    }
}
