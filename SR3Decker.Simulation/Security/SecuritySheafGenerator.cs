using SR3Decker.Data.Hosts;
using SR3Decker.Data.Ic;
using SR3Decker.Simulation.Dice;

namespace SR3Decker.Simulation.Security;

/// <summary>
/// Procedural security-sheaf generator per SR3 core p.210.
/// Trigger thresholds are spaced by 2d6 increments; actions and IC types scale
/// with host color and security rating.
/// </summary>
public static class SecuritySheafGenerator
{
    /// <summary>
    /// Generate a fresh <see cref="SecuritySheaf"/> for the given host.
    /// Higher-rated / darker-color hosts produce longer sheaves with deadlier IC.
    /// </summary>
    public static SecuritySheaf Generate(Host host, IRandomProvider random)
    {
        var steps = new List<SheafStep>();
        var currentTrigger = 0;

        // Number of steps scales with host rating: low hosts get 4–7, high hosts get 8–12.
        var minSteps = Math.Max(4, host.SecurityRating / 2);
        var maxSteps = Math.Min(12, host.SecurityRating + 2);
        var targetStepCount = random.Next(minSteps, maxSteps + 1);

        for (var i = 0; i < targetStepCount; i++)
        {
            var increment = random.Next(1, 7) + random.Next(1, 7); // 2d6
            currentTrigger += increment;

            // Hard cap: no step beyond rating × 4 (e.g. Red-11 maxes out around 44).
            if (currentTrigger > host.SecurityRating * 4) break;

            var action = PickAction(host, i, targetStepCount, random);
            var step = new SheafStep
            {
                TallyTrigger = currentTrigger,
                Action = action,
            };

            if (action == SheafAction.LaunchIc)
            {
                step = step with
                {
                    IcType = PickIcType(host.Color, random),
                    IcRating = PickIcRating(host, random),
                };
            }

            steps.Add(step);
        }

        // Always end with a ShutdownHost step a safe distance past the last trigger.
        steps.Add(new SheafStep
        {
            TallyTrigger = currentTrigger + random.Next(4, 11),
            Action = SheafAction.ShutdownHost,
        });

        return new SecuritySheaf { Steps = steps };
    }

    private static SheafAction PickAction(Host host, int stepIndex, int totalSteps, IRandomProvider random)
    {
        var roll = random.Next(1, 101); // percentile
        var progress = (double)stepIndex / totalSteps; // 0.0 → 1.0

        // Weighted distribution shifts from passive/white toward aggressive/black as we progress.
        return progress switch
        {
            < 0.25 => roll switch
            {
                <= 40 => SheafAction.PassiveAlert,
                <= 80 => SheafAction.LaunchIc,
                _ => SheafAction.Trace,
            },
            < 0.50 => roll switch
            {
                <= 25 => SheafAction.PassiveAlert,
                <= 60 => SheafAction.LaunchIc,
                <= 80 => SheafAction.ActiveAlert,
                _ => SheafAction.Trace,
            },
            < 0.75 => roll switch
            {
                <= 10 => SheafAction.PassiveAlert,
                <= 45 => SheafAction.LaunchIc,
                <= 70 => SheafAction.ActiveAlert,
                <= 85 => SheafAction.Trace,
                _ => SheafAction.ResetHost,
            },
            _ => roll switch
            {
                <= 40 => SheafAction.LaunchIc,
                <= 65 => SheafAction.ActiveAlert,
                <= 80 => SheafAction.Trace,
                <= 90 => SheafAction.ResetHost,
                _ => SheafAction.ShutdownHost,
            },
        };
    }

    private static IcType PickIcType(SystemColor color, IRandomProvider random)
    {
        // Build the pool of available IC types for this host color.
        var pool = new List<IcType> { IcType.Probe, IcType.Scout };

        if (color >= SystemColor.Blue)
            pool.Add(IcType.Barrier);
        if (color >= SystemColor.Green)
        {
            pool.Add(IcType.Trace);
            pool.Add(IcType.TarBaby);
            pool.Add(IcType.Scramble);
        }
        if (color >= SystemColor.Orange)
        {
            pool.Add(IcType.Construct);
            pool.Add(IcType.Crippler);
            pool.Add(IcType.Marker);
        }
        if (color >= SystemColor.Red)
        {
            pool.Add(IcType.Killer);
            pool.Add(IcType.Ripper);
            pool.Add(IcType.Blaster);
            pool.Add(IcType.Sparky);
        }
        if (color >= SystemColor.Black)
        {
            pool.Add(IcType.Psychotropic);
            pool.Add(IcType.NonLethalBlack);
        }

        return pool[random.Next(0, pool.Count)];
    }

    private static int PickIcRating(Host host, IRandomProvider random)
    {
        // IC rating is host rating ± 1d3-2, floored at 1.
        var variance = random.Next(1, 4) - 2; // -1, 0, or +1
        return Math.Max(1, host.SecurityRating + variance);
    }
}
