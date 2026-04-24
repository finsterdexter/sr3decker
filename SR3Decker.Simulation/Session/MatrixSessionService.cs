using SR3Decker.Data.Decker;
using SR3Decker.Data.Grids;
using SR3Decker.Data.Hosts;
using SR3Decker.Data.Ic;
using SR3Decker.Data.Session;
using SR3Decker.Database.Operations;
using SR3Decker.Simulation.Combat;
using SR3Decker.Simulation.Dice;
using SR3Decker.Simulation.Ic;
using SR3Decker.Simulation.Operations;
using SR3Decker.Simulation.Security;
using SR3Decker.Simulation.Tests;

namespace SR3Decker.Simulation.Session;

/// <summary>
/// Default facade implementation. Holds the live <see cref="MatrixSession"/>; every mutating
/// method raises <see cref="SessionChanged"/> exactly once so VMs can rebind.
/// </summary>
public sealed class MatrixSessionService : IMatrixSessionService
{
    private readonly SystemOperationRepository _operations;
    private readonly OperationRegistry _registry;
    private readonly SecuritySheafRunner _sheafRunner;
    private readonly CybercombatController _combat;
    private readonly IRandomProvider _random;

    private MatrixSession? _session;

    public MatrixSessionService(
        SystemOperationRepository operations,
        OperationRegistry registry,
        SecuritySheafRunner sheafRunner,
        CybercombatController combat,
        IRandomProvider random)
    {
        _operations = operations;
        _registry = registry;
        _sheafRunner = sheafRunner;
        _combat = combat;
        _random = random;
    }

    public MatrixSession Session => _session
        ?? throw new InvalidOperationException("StartSession has not been called.");

    public bool IsActive => _session is not null;

    public CybercombatController Combat => _combat;

    public event EventHandler? SessionChanged;

    public void StartSession(Decker decker, Jackpoint jackpoint)
    {
        _session = new MatrixSessionBuilder()
            .WithDecker(decker)
            .ConnectJackpoint(jackpoint)
            .Build();
        Log(LogLevel.Info, $"Jacked in at {jackpoint.Name} → {jackpoint.Grid.Name}");
        Raise();
    }

    /// <summary>Re-hydrate the live session from a loaded snapshot.</summary>
    public void RestoreSession(MatrixSession snapshot)
    {
        _session = snapshot;
        _combat.EndCombat();
        Log(LogLevel.Info, "Session restored from file.");
        Raise();
    }

    /// <summary>Refresh hacking pool to the decker's max (SR3 per-turn refresh).</summary>
    public void RefreshHackingPool()
    {
        var session = Session;
        session.HackingPoolRemaining = session.Decker.HackingPoolMax;
        Log(LogLevel.Info, $"Hacking pool refreshed ({session.HackingPoolRemaining}).");
        Raise();
    }

    /// <summary>Refresh combat pool (normally called by EndCombatRound, exposed for GM use).</summary>
    public void RefreshCombatPool()
    {
        var session = Session;
        session.CombatPoolRemaining = session.Decker.CombatPoolMax;
        if (_combat.State?.CurrentActor is { IsDecker: true } actor)
        {
            actor.CombatPoolRemaining = session.Decker.CombatPoolMax;
        }
        Log(LogLevel.Info, $"Combat pool refreshed ({session.CombatPoolRemaining}).");
        Raise();
    }

    /// <summary>Refresh karma pool to the decker's max. Rare — normally GM-controlled.</summary>
    public void RefreshKarmaPool()
    {
        var session = Session;
        session.KarmaPoolRemaining = session.Decker.KarmaPoolMax;
        Log(LogLevel.Info, $"Karma pool refreshed ({session.KarmaPoolRemaining}).");
        Raise();
    }

    public void TraverseGrid(Grid grid)
    {
        var session = Session;
        var currentGridSeg = session.Path.OfType<GridSegment>().LastOrDefault(s => s.ExitedAt is null);
        if (currentGridSeg is not null)
        {
            var exited = currentGridSeg with { ExitedAt = DateTimeOffset.Now };
            var idx = session.Path.IndexOf(currentGridSeg);
            session.Path[idx] = exited;
        }

        session.Path.Add(new GridSegment(grid) { EnteredAt = DateTimeOffset.Now });
        Log(LogLevel.Info, $"Traversed to {grid.Name} ({grid.Scope} {grid.Color}-{grid.SecurityRating})");
        Raise();
    }

    public void LogOntoHost(Host host)
    {
        var session = Session;

        // If the host has no sheaf, generate one procedurally per SR3 rules.
        if (host.Sheaf.Steps.Count == 0)
        {
            var generatedSheaf = SecuritySheafGenerator.Generate(host, _random);
            host = host with { Sheaf = generatedSheaf };
            Log(LogLevel.Info, $"Generated security sheaf for {host.Name} ({generatedSheaf.Steps.Count} steps).");
        }

        session.Path.Add(new HostSegment(host) { EnteredAt = DateTimeOffset.Now });
        Log(LogLevel.Success, $"Logged on to {host.Name} ({host.Color}-{host.SecurityRating})");
        Raise();
    }

    /// <summary>Replace the current active host's sheaf — used by the GM's sheaf editor.</summary>
    public void ReplaceCurrentHostSheaf(SecuritySheaf newSheaf)
    {
        var session = Session;
        var seg = session.Path.OfType<HostSegment>().LastOrDefault(s => s.ExitedAt is null);
        if (seg is null) return;
        var idx = session.Path.IndexOf(seg);
        var updatedHost = seg.Host with { Sheaf = newSheaf };
        session.Path[idx] = new HostSegment(updatedHost) { EnteredAt = seg.EnteredAt };
        Log(LogLevel.Info, $"GM: sheaf on {updatedHost.Name} replaced ({newSheaf.Steps.Count} steps).");
        Raise();
    }

    /// <summary>GM-mode: force-spawn an IC into the session.</summary>
    public IcInstance InjectIc(IcType type, int rating)
    {
        var session = Session;
        var ic = new IcInstance
        {
            Definition = new IcDefinition
            {
                Type = type,
                Class = ClassifyIcType(type),
                DisplayName = type.ToString(),
                IsProactive = IsIcTypeProactive(type),
            },
            Rating = rating,
        };
        ic.ConditionMonitor.TrackSize = ic.Rating;
        session.ActiveIc.Add(ic);
        Log(LogLevel.Warning, $"GM: injected {type} r{rating}.");
        MaybeStartCombat();
        Raise();
        return ic;
    }

    /// <summary>GM-mode: directly adjust tally on the current host (positive or negative).</summary>
    public void AdjustTally(int delta)
    {
        var session = Session;
        var host = session.CurrentHost;
        if (host is null) return;
        if (delta > 0) SecurityTally.Increase(session, host.Id, delta);
        else if (delta < 0) SecurityTally.Decrease(session, host.Id, -delta);
        Log(LogLevel.Info, $"GM: tally adjusted by {delta:+0;-0} → {session.HostTallies[host.Id]}.");
        Raise();
    }

    private static IcClass ClassifyIcType(IcType type) => type switch
    {
        IcType.Probe or IcType.Scout or IcType.Barrier
            or IcType.Trace or IcType.TarBaby or IcType.Scramble => IcClass.White,
        IcType.Construct or IcType.ShieldIc or IcType.Crippler
            or IcType.Marker or IcType.TarPit or IcType.Pavlov or IcType.DataBomb => IcClass.Gray,
        _ => IcClass.Black,
    };

    private static bool IsIcTypeProactive(IcType type) => type switch
    {
        IcType.Killer or IcType.Ripper or IcType.Blaster or IcType.Sparky
            or IcType.Psychotropic or IcType.NonLethalBlack
            or IcType.TarPit or IcType.Crippler => true,
        _ => false,
    };

    public void LogOff(Host? exitHost = null)
    {
        var session = Session;
        var host = exitHost ?? session.CurrentHost;
        if (host is null)
        {
            _combat.EndCombat();
            Raise();
            return;
        }

        var seg = session.Path.OfType<HostSegment>().LastOrDefault(s => s.Host.Id == host.Id && s.ExitedAt is null);
        if (seg is not null)
        {
            var exited = seg with { ExitedAt = DateTimeOffset.Now };
            var idx = session.Path.IndexOf(seg);
            session.Path[idx] = exited;
        }

        session.ActiveIc.RemoveAll(ic => ic.Crashed || ic.Definition.Class != IcClass.Black);
        session.ActiveOngoingOperations.Clear();
        _combat.EndCombat();
        Log(LogLevel.Info, $"Logged off {host.Name}.");
        Raise();
    }

    public OperationResult ExecuteOperation(OperationRequest request)
    {
        var session = Session;
        var spec = _operations.GetByKind(request.Kind)
            ?? throw new InvalidOperationException($"Operation {request.Kind} not registered.");

        var context = new OperationContext
        {
            Session = session,
            Spec = spec,
            Host = session.CurrentHost,
            TargetHost = request.TargetHost,
            TargetGrid = request.TargetGrid,
            ActiveUtilities = request.ActiveUtilities,
            ChosenUtility = request.Utility,
            HackingPoolSpend = Math.Min(request.HackingPoolSpend, session.HackingPoolRemaining),
            PrerolledMatrixRoll = request.PrerolledMatrixRoll,
            PrerolledSystemRoll = request.PrerolledSystemRoll,
        };

        var resolver = _registry.Resolve(request.Kind);
        var result = resolver.Resolve(context);

        session.HackingPoolRemaining -= context.HackingPoolSpend;

        // Charge a karma pool point if the dice dialog burned one to re-roll 1s. Clamped at 0.
        if (request.KarmaRerolledOnes && session.KarmaPoolRemaining > 0)
        {
            session.KarmaPoolRemaining -= 1;
            Log(LogLevel.Info, "Karma pool -1 (reroll ones).");
        }

        IReadOnlyList<SheafEvent> sheafEvents = Array.Empty<SheafEvent>();
        var tallyDelta = result.TallyDelta;
        if (session.CurrentHost is { } currentHost && tallyDelta > 0)
        {
            var oldTally = session.HostTallies.GetValueOrDefault(currentHost.Id);
            var newTally = SecurityTally.Increase(session, currentHost.Id, tallyDelta);
            sheafEvents = _sheafRunner.Evaluate(session, currentHost, oldTally, newTally);
        }

        Log(result.LogLevel, result.Summary, result.MatrixRoll?.ToSnapshot());

        foreach (var ev in sheafEvents)
        {
            Log(LogLevel.Warning,
                ev.Step.Action == SheafAction.LaunchIc && ev.Step.IcType is { } ic
                    ? $"Sheaf step triggered at tally {ev.Step.TallyTrigger}: {ic} rating {ev.Step.IcRating ?? 0}"
                    : $"Sheaf step triggered at tally {ev.Step.TallyTrigger}: {ev.Step.Action}");
        }

        MaybeStartCombat();
        Raise();
        return result with { SheafEvents = sheafEvents };
    }

    public CombatState StartCombat()
    {
        var state = _combat.StartCombat(Session);
        Log(LogLevel.Warning, $"Cybercombat engaged — round {state.RoundNumber}.");
        Raise();
        return state;
    }

    public IcActionResultBatch ResolveIcTurn()
    {
        var session = Session;
        if (_combat.State is null) MaybeStartCombat();

        var results = new List<(IcInstance, IcActionResult)>();
        foreach (var ic in session.ActiveIc.Where(ic => !ic.Crashed).ToList())
        {
            var actionResult = _combat.ResolveIcTurn(session, ic);
            results.Add((ic, actionResult));

            if (actionResult.TallyDelta > 0 && session.CurrentHost is { } host)
            {
                var oldTally = session.HostTallies.GetValueOrDefault(host.Id);
                var newTally = SecurityTally.Increase(session, host.Id, actionResult.TallyDelta);
                foreach (var ev in _sheafRunner.Evaluate(session, host, oldTally, newTally))
                {
                    Log(LogLevel.Warning,
                        ev.Step.Action == SheafAction.LaunchIc && ev.Step.IcType is { } newIc
                            ? $"Sheaf step triggered at tally {ev.Step.TallyTrigger}: {newIc} rating {ev.Step.IcRating ?? 0}"
                            : $"Sheaf step triggered at tally {ev.Step.TallyTrigger}: {ev.Step.Action}");
                }
            }
            Log(actionResult.LogLevel, actionResult.Summary, actionResult.Roll?.ToSnapshot());
        }
        Raise();
        return new IcActionResultBatch(results);
    }

    public CombatAttackResult DeckerAttack(IcInstance target, int attackUtilityRating, int combatPoolSpend)
    {
        if (_combat.State is null) StartCombat();
        var result = _combat.ResolveDeckerAttack(target, attackUtilityRating, combatPoolSpend);
        if (target.Crashed)
        {
            Session.ActiveOngoingOperations.RemoveAll(s => s.Contains(target.Definition.DisplayName, StringComparison.OrdinalIgnoreCase));
        }
        Session.CombatPoolRemaining = _combat.State?.CurrentActor?.CombatPoolRemaining ?? Session.CombatPoolRemaining;
        Log(result.LogLevel, result.Summary, result.AttackRoll?.ToSnapshot());
        if (Session.ActiveIc.All(ic => ic.Crashed))
        {
            _combat.EndCombat();
            Log(LogLevel.Success, "All IC down — combat resolved.");
        }
        Raise();
        return result;
    }

    public CombatAttackResult DeckerDefend(int combatPoolSpend)
    {
        if (_combat.State is null) StartCombat();
        var result = _combat.ResolveDeckerDefend(combatPoolSpend);
        Session.CombatPoolRemaining = _combat.State?.CurrentActor?.CombatPoolRemaining ?? Session.CombatPoolRemaining;
        Log(result.LogLevel, result.Summary);
        Raise();
        return result;
    }

    public CombatParticipant? AdvanceCombatActor()
    {
        if (_combat.State is null) return null;
        var next = _combat.AdvanceToNextActor();
        if (next is null) EndCombatRound();
        Raise();
        return next;
    }

    public void EndCombatRound()
    {
        if (_combat.State is null) return;
        _combat.EndRound(Session);
        if (_combat.State is null || _combat.State.IsFinished)
        {
            Log(LogLevel.Info, "Combat ended.");
        }
        else
        {
            Log(LogLevel.Info, $"New cybercombat round ({_combat.State.RoundNumber}).");
        }
        Raise();
    }

    private void MaybeStartCombat()
    {
        if (_combat.State is null && Session.ActiveIc.Any(ic => !ic.Crashed))
        {
            StartCombat();
        }
    }

    private void Log(LogLevel level, string message, RollSnapshot? roll = null)
    {
        Session.Log.Add(new LogEntry
        {
            Timestamp = DateTimeOffset.Now,
            Level = level,
            Message = message,
            Roll = roll,
        });
    }

    private void Raise() => SessionChanged?.Invoke(this, EventArgs.Empty);
}
