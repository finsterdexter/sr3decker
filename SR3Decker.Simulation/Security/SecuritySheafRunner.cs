using SR3Decker.Data.Hosts;
using SR3Decker.Data.Ic;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.UvHosts;

namespace SR3Decker.Simulation.Security;

/// <summary>
/// Advances a host's security sheaf when the tally crosses the next step's trigger threshold.
/// Emits SheafEvents the caller consumes (e.g., spawn IC on the session, mark alert, reset host).
/// </summary>
public sealed class SecuritySheafRunner
{
    /// <summary>
    /// Returns every sheaf step that has newly triggered — those with trigger &gt; oldTally
    /// and &le; newTally. Side-effects (IC spawning, alert flipping, etc.) are handled by the
    /// caller against the passed <paramref name="session"/>.
    /// </summary>
    public IReadOnlyList<SheafEvent> Evaluate(
        MatrixSession session,
        Host host,
        int oldTally,
        int newTally)
    {
        if (newTally <= oldTally) return Array.Empty<SheafEvent>();

        var triggered = new List<SheafEvent>();
        foreach (var step in host.Sheaf.Steps.OrderBy(s => s.TallyTrigger))
        {
            if (step.TallyTrigger <= oldTally) continue;
            if (step.TallyTrigger > newTally) break;

            triggered.Add(new SheafEvent(step, newTally));
            ApplySideEffects(session, host, step);
        }
        return triggered;
    }

    private static void ApplySideEffects(MatrixSession session, Host host, SheafStep step)
    {
        switch (step.Action)
        {
            case SheafAction.LaunchIc when step.IcType is { } icType:
                var definition = new IcDefinition
                {
                    Type = icType,
                    Class = ClassifyByType(icType),
                    DisplayName = icType.ToString(),
                    IsProactive = IsProactive(icType),
                };
                definition = UvHostEffects.ForceProactiveIfUv(definition, host);
                var ic = new IcInstance
                {
                    Definition = definition,
                    Rating = step.IcRating ?? 4,
                    IsVisibleToDecker = false,
                };
                ic.ConditionMonitor.TrackSize = ic.Rating;
                session.ActiveIc.Add(ic);
                break;

            case SheafAction.ResetHost:
                var currentHost = session.CurrentHost;
                if (currentHost is not null)
                {
                    SecurityTally.Reset(session, currentHost.Id);
                }
                break;

            // PassiveAlert, ActiveAlert, Trace, ShutdownHost, Custom:
            // logged by the SessionService; no engine mutation here.
        }
    }

    private static IcClass ClassifyByType(IcType type) => type switch
    {
        IcType.Probe or IcType.Scout or IcType.Barrier
            or IcType.Trace or IcType.TarBaby or IcType.Scramble => IcClass.White,
        IcType.Construct or IcType.ShieldIc or IcType.Crippler
            or IcType.Marker or IcType.TarPit or IcType.Pavlov or IcType.DataBomb => IcClass.Gray,
        _ => IcClass.Black,
    };

    private static bool IsProactive(IcType type) => type switch
    {
        IcType.Killer or IcType.Ripper or IcType.Blaster or IcType.Sparky
            or IcType.Psychotropic or IcType.NonLethalBlack
            or IcType.TarPit or IcType.Crippler => true,
        _ => false,
    };
}
