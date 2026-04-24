using SR3Decker.Data.Decker;
using SR3Decker.Data.Programs;

namespace SR3Decker.Simulation.Tests;

/// <summary>
/// SR3 core p.207 (+ Matrix supp.): a decker's detection factor = (Masking persona rating + Sleaze rating) / 2,
/// plus any active masking utility bonuses (Cloak, Camo, Decoy). Hosts roll vs this TN on their System Tests.
/// </summary>
public static class DetectionFactor
{
    public static int Compute(Decker decker, IEnumerable<Program> activeMaskingUtilities)
    {
        var utilities = activeMaskingUtilities.ToList();

        var sleazeRating = utilities
            .Where(p => string.Equals(p.Name, "Sleaze", StringComparison.OrdinalIgnoreCase))
            .Select(p => p.Rating)
            .DefaultIfEmpty(0)
            .Max();

        var df = (decker.Cyberdeck.PersonaMasking + sleazeRating) / 2;

        // Each masking utility adds its rating / 2 to DF (Cloak option, Camo, Decoy).
        foreach (var name in new[] { "Cloak", "Camo", "Decoy" })
        {
            var utility = utilities.FirstOrDefault(p =>
                string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase));
            if (utility is not null) df += utility.Rating / 2;
        }

        return Math.Max(2, df);
    }
}
