using SR3Decker.Data.Decker;
using SR3Decker.Data.Grids;
using SR3Decker.Data.Hosts;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Tests;

namespace SR3Decker.Simulation.Session;

/// <summary>
/// Fluent builder for a <see cref="MatrixSession"/>. Used by <see cref="MatrixSessionService"/>
/// internally and by tests that want a ready-to-go session without wiring the full service stack.
/// Analog to sr3gen's CharacterBuilder.
/// </summary>
public sealed class MatrixSessionBuilder
{
    private Decker? _decker;
    private Jackpoint? _jackpoint;
    private readonly List<Grid> _additionalGrids = new();
    private Host? _host;
    private int _hackingPool;
    private int _combatPool;
    private int _karmaPool;
    private int _detectionFactor;
    private bool _autoComputeDf = true;

    public MatrixSessionBuilder WithDecker(Decker decker)
    {
        _decker = decker;
        _hackingPool = decker.HackingPoolMax;
        _combatPool = decker.CombatPoolMax;
        _karmaPool = decker.KarmaPoolMax;
        return this;
    }

    public MatrixSessionBuilder ConnectJackpoint(Jackpoint jackpoint)
    {
        _jackpoint = jackpoint;
        return this;
    }

    public MatrixSessionBuilder TraverseGrid(Grid grid)
    {
        _additionalGrids.Add(grid);
        return this;
    }

    public MatrixSessionBuilder LogOntoHost(Host host)
    {
        _host = host;
        return this;
    }

    public MatrixSessionBuilder WithDetectionFactor(int value)
    {
        _detectionFactor = value;
        _autoComputeDf = false;
        return this;
    }

    public MatrixSessionBuilder WithPools(int? hacking = null, int? combat = null, int? karma = null)
    {
        if (hacking.HasValue) _hackingPool = hacking.Value;
        if (combat.HasValue) _combatPool = combat.Value;
        if (karma.HasValue) _karmaPool = karma.Value;
        return this;
    }

    public MatrixSession Build()
    {
        if (_decker is null) throw new InvalidOperationException("WithDecker must be called.");
        if (_jackpoint is null) throw new InvalidOperationException("ConnectJackpoint must be called.");

        var df = _autoComputeDf
            ? Tests.DetectionFactor.Compute(_decker, _decker.LoadedPrograms)
            : _detectionFactor;

        var session = new MatrixSession
        {
            Decker = _decker,
            HackingPoolRemaining = _hackingPool,
            CombatPoolRemaining = _combatPool,
            KarmaPoolRemaining = _karmaPool,
            DetectionFactor = df,
        };

        session.Path.Add(new JackpointSegment(_jackpoint) { EnteredAt = DateTimeOffset.Now });
        session.Path.Add(new GridSegment(_jackpoint.Grid) { EnteredAt = DateTimeOffset.Now });
        foreach (var grid in _additionalGrids)
        {
            session.Path.Add(new GridSegment(grid) { EnteredAt = DateTimeOffset.Now });
        }
        if (_host is not null)
        {
            session.Path.Add(new HostSegment(_host) { EnteredAt = DateTimeOffset.Now });
        }
        return session;
    }
}
