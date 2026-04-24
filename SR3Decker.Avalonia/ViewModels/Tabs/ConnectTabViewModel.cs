using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SR3Decker.Avalonia.Services.Dialogs;
using SR3Decker.Data.Scenarios;
using SR3Decker.Avalonia.Services.Scenarios;
using SR3Decker.Avalonia.ViewModels.Dialogs;
using SR3Decker.Data.Grids;
using SR3Decker.Data.Hosts;
using SR3Decker.Data.Operations;
using SR3Decker.Database.Hosts;
using SR3Decker.Database.Jackpoints;
using SR3Decker.Database.Operations;
using SR3Decker.Simulation.Operations;
using SR3Decker.Simulation.Session;
using Program = SR3Decker.Data.Programs.Program;

namespace SR3Decker.Avalonia.ViewModels.Tabs;

/// <summary>
/// Connect tab: SR3-style three-step flow — Jack In (establishes jackpoint + entry LTG),
/// Traverse (hops through RTG/LTG/PLTG to approach the target host), Log On (enters the host).
/// Every hop is resolved as a Matrix Operation with a visible dice roll.
/// Path visualization tree reflects the live <see cref="MatrixSession.Path"/> so the player
/// can see where they are.
/// </summary>
public partial class ConnectTabViewModel : ViewModelBase
{
    private static int _nextGridId = 1000;

    private readonly IMatrixSessionService _session;
    private readonly DeckerTabViewModel _deckerTab;
    private readonly JackpointRepository _jackpoints;
    private readonly HostTemplateRepository _hosts;
    private readonly ScenarioCatalog _scenarios;
    private readonly IDialogService _dialogs;
    private readonly SystemOperationRepository _operations;

    public ConnectTabViewModel(
        IMatrixSessionService session,
        DeckerTabViewModel deckerTab,
        JackpointRepository jackpoints,
        HostTemplateRepository hosts,
        ScenarioCatalog scenarios,
        IDialogService dialogs,
        SystemOperationRepository operations)
    {
        _session = session;
        _deckerTab = deckerTab;
        _jackpoints = jackpoints;
        _hosts = hosts;
        _scenarios = scenarios;
        _dialogs = dialogs;
        _operations = operations;

        JackpointOptions = new ObservableCollection<JackpointValue>(_jackpoints.All);
        HostOptions = new ObservableCollection<HostTemplate>(_hosts.All);
        GridScopes = new ObservableCollection<GridScope>(Enum.GetValues<GridScope>());
        SystemColors = new ObservableCollection<SystemColor>(new[]
        {
            SystemColor.Blue, SystemColor.Green, SystemColor.Orange, SystemColor.Red,
        });
        PathItems = new ObservableCollection<PathItemViewModel>();
        Scenarios = new ObservableCollection<MatrixScenario>(_scenarios.All);

        SelectedJackpoint = JackpointOptions.FirstOrDefault();
        SelectedHost = HostOptions.FirstOrDefault();
        SelectedScenario = Scenarios.FirstOrDefault();

        _session.SessionChanged += (_, _) => RefreshPath();
        RefreshPath();
    }

    public ObservableCollection<JackpointValue> JackpointOptions { get; }
    public ObservableCollection<HostTemplate> HostOptions { get; }
    public ObservableCollection<GridScope> GridScopes { get; }
    public ObservableCollection<SystemColor> SystemColors { get; }
    public ObservableCollection<PathItemViewModel> PathItems { get; }
    public ObservableCollection<MatrixScenario> Scenarios { get; }

    [ObservableProperty] private JackpointValue? _selectedJackpoint;
    [ObservableProperty] private HostTemplate? _selectedHost;
    [ObservableProperty] private MatrixScenario? _selectedScenario;
    [ObservableProperty] private string _status = "Not connected.";

    [ObservableProperty] private string _entryLtgName = "Seattle LTG";
    [ObservableProperty] private SystemColor _entryLtgColor = SystemColor.Green;
    [ObservableProperty] private int _entryLtgRating = 4;

    [ObservableProperty] private string _traverseGridName = "UCAS RTG";
    [ObservableProperty] private GridScope _traverseGridScope = GridScope.Rtg;
    [ObservableProperty] private SystemColor _traverseGridColor = SystemColor.Orange;
    [ObservableProperty] private int _traverseGridRating = 7;

    [ObservableProperty] private bool _isJackedIn;

    [RelayCommand]
    private async Task JackInAsync()
    {
        var decker = _deckerTab.BuildDecker();
        if (decker is null || SelectedJackpoint is null)
        {
            Status = "Pick a cyberdeck and a jackpoint before jacking in.";
            return;
        }

        var entryGrid = new Grid
        {
            Id = Interlocked.Increment(ref _nextGridId),
            Name = EntryLtgName,
            Scope = GridScope.Ltg,
            Color = EntryLtgColor,
            SecurityRating = EntryLtgRating,
        };
        var jackpoint = new Jackpoint
        {
            Id = SelectedJackpoint.Id,
            Name = SelectedJackpoint.Name,
            Type = SelectedJackpoint.Type,
            Value = SelectedJackpoint.Value,
            Grid = entryGrid,
        };

        _session.StartSession(decker, jackpoint);

        // Step 1: Log On to LTG — resolved with visible dice (SR3 core p.215).
        var result = await ExecuteConnectOperationAsync(SystemOperationKind.LogonToLtg, targetGrid: entryGrid);
        if (result?.Succeeded == true)
        {
            IsJackedIn = true;
            Status = $"Jacked in at {jackpoint.Name} → Logged on to {entryGrid.Name}.";
        }
        else
        {
            Status = $"Jacked in at {jackpoint.Name} → Failed to log on to {entryGrid.Name}.";
        }
    }

    [RelayCommand]
    private async Task TraverseAsync()
    {
        try
        {
            var grid = new Grid
            {
                Id = Interlocked.Increment(ref _nextGridId),
                Name = TraverseGridName,
                Scope = TraverseGridScope,
                Color = TraverseGridColor,
                SecurityRating = TraverseGridRating,
            };

            var kind = grid.Scope switch
            {
                GridScope.Ltg => SystemOperationKind.LogonToLtg,
                GridScope.Rtg => SystemOperationKind.LogonToRtg,
                GridScope.Pltg => SystemOperationKind.LogonToPltg,
                _ => SystemOperationKind.LogonToLtg,
            };

            var result = await ExecuteConnectOperationAsync(kind, targetGrid: grid);
            if (result?.Succeeded == true)
            {
                _session.TraverseGrid(grid);
                Status = $"Traversed to {grid.Name} ({grid.Scope} {grid.Color}-{grid.SecurityRating}).";
            }
            else
            {
                Status = $"Failed to traverse to {grid.Name}.";
            }
        }
        catch (InvalidOperationException)
        {
            Status = "Jack in first — no session to traverse.";
        }
    }

    [RelayCommand]
    private async Task LogOnAsync()
    {
        if (SelectedHost is null)
        {
            Status = "Pick a host to log on to.";
            return;
        }
        try
        {
            var host = SelectedHost.Host;

            // Step 1: Locate Host (SR3 core p.216).
            var locateResult = await ExecuteConnectOperationAsync(SystemOperationKind.LocateHost);
            if (locateResult?.Succeeded != true)
            {
                Status = "Failed to locate host.";
                return;
            }

            // Step 2: Log On to Host (SR3 core p.215).
            var logonResult = await ExecuteConnectOperationAsync(SystemOperationKind.LogonToHost, targetHost: host);
            if (logonResult?.Succeeded == true)
            {
                _session.LogOntoHost(host);
                Status = $"Logged on to {host.Name}.";
            }
            else
            {
                Status = $"Failed to log on to {host.Name}.";
            }
        }
        catch (InvalidOperationException)
        {
            Status = "Jack in first — no session to log on from.";
        }
    }

    [RelayCommand]
    private void LoadScenario()
    {
        if (SelectedScenario is null)
        {
            Status = "Pick a scenario to load.";
            return;
        }

        var decker = _deckerTab.BuildDecker();
        if (decker is null)
        {
            Status = "Finish the Decker tab before loading a scenario.";
            return;
        }

        var scenario = SelectedScenario;

        try { _session.LogOff(); } catch (InvalidOperationException) { }

        var entryGrid = new Grid
        {
            Id = Interlocked.Increment(ref _nextGridId),
            Name = scenario.EntryLtgName,
            Scope = GridScope.Ltg,
            Color = scenario.EntryLtgColor,
            SecurityRating = scenario.EntryLtgRating,
        };
        var jackpoint = new Jackpoint
        {
            Id = Interlocked.Increment(ref _nextGridId),
            Name = scenario.DefaultJackpointName,
            Type = scenario.DefaultJackpointType,
            Value = scenario.DefaultJackpointValue,
            Grid = entryGrid,
        };

        _session.StartSession(decker, jackpoint);
        _session.LogOntoHost(scenario.Host);

        EntryLtgName = scenario.EntryLtgName;
        EntryLtgColor = scenario.EntryLtgColor;
        EntryLtgRating = scenario.EntryLtgRating;
        IsJackedIn = true;
        Status = $"Scenario loaded: {scenario.Name}.";
    }

    [RelayCommand]
    private async Task LogOffAsync()
    {
        try
        {
            var session = _session.Session;

            // Attempt graceful logoff first — blocked if IC is active.
            var graceful = _session.ExecuteOperation(new OperationRequest
            {
                Kind = SystemOperationKind.GracefulLogoff,
                ActiveUtilities = session.Decker.LoadedPrograms.ToList(),
            });

            if (!graceful.Succeeded)
            {
                var confirm = await _dialogs.ConfirmAsync(
                    "Jack Out?",
                    "Active IC prevents graceful logoff. Jack out and risk dump shock?");
                if (!confirm)
                {
                    Status = "Log off cancelled — IC still active.";
                    return;
                }

                var jack = _session.ExecuteOperation(new OperationRequest
                {
                    Kind = SystemOperationKind.JackOut,
                    ActiveUtilities = session.Decker.LoadedPrograms.ToList(),
                });
                Status = jack.Summary;
            }
            else
            {
                Status = graceful.Summary;
            }

            _session.LogOff();
        }
        catch (InvalidOperationException)
        {
            Status = "No active session.";
        }
    }

    /// <summary>
    /// Executes a Matrix Operation for the connect flow, showing the dice roll dialog.
    /// </summary>
    private async Task<OperationResult?> ExecuteConnectOperationAsync(
        SystemOperationKind kind,
        Host? targetHost = null,
        Grid? targetGrid = null)
    {
        var session = _session.Session;
        var spec = _operations.GetByKind(kind);
        if (spec is null)
        {
            Status = $"Operation {kind} is not registered.";
            return null;
        }

        var activeUtilities = session.Decker.LoadedPrograms;
        var utility = activeUtilities.FirstOrDefault(p =>
            spec.RequiredUtility is not null &&
            string.Equals(p.Name, spec.RequiredUtility, StringComparison.OrdinalIgnoreCase))
            ?? activeUtilities.FirstOrDefault();

        // Compute TN: target subsystem rating, target/current host rating, target/current grid rating, or MPCP.
        var targetSubsystemRating = spec.TargetSubsystem is { } sub && targetHost is { } host
            ? host.Subsystems.FirstOrDefault(s => s.Subsystem == sub)?.Rating ?? host.SecurityRating
            : (targetHost?.SecurityRating
                ?? session.CurrentHost?.SecurityRating
                ?? targetGrid?.SecurityRating
                ?? session.CurrentGrid?.SecurityRating
                ?? session.Decker.Cyberdeck.Mpcp);

        var hostSecurityRating = targetHost?.SecurityRating
            ?? session.CurrentHost?.SecurityRating
            ?? targetGrid?.SecurityRating
            ?? session.CurrentGrid?.SecurityRating
            ?? 4;

        var rollReq = new DiceRollRequest
        {
            OperationLabel = spec.DisplayName,
            BaseDice = utility?.Rating ?? session.Decker.ComputerSkill,
            TargetNumber = targetSubsystemRating,
            MaxPoolSpend = session.HackingPoolRemaining,
            DefaultPoolSpend = 0,
            Description = spec.Description,
            HostSecurityRating = hostSecurityRating,
            DetectionFactor = session.DetectionFactor,
            TallyModifierFromOperation = spec.TallyModifier,
        };

        var outcome = await _dialogs.ShowDiceRollAsync(rollReq);
        if (outcome is null || !outcome.Accepted)
        {
            return null;
        }

        return _session.ExecuteOperation(new OperationRequest
        {
            Kind = kind,
            Utility = utility,
            ActiveUtilities = activeUtilities.ToList(),
            HackingPoolSpend = outcome.PoolSpend,
            PrerolledMatrixRoll = outcome.RolledResult,
            PrerolledSystemRoll = outcome.OpposingSystemRoll,
            KarmaRerolledOnes = outcome.RerollOnes,
            TargetHost = targetHost,
            TargetGrid = targetGrid,
        });
    }

    private void RefreshPath()
    {
        PathItems.Clear();
        try
        {
            var session = _session.Session;
            IsJackedIn = session.Path.Count > 0;
            for (var i = 0; i < session.Path.Count; i++)
            {
                PathItems.Add(PathItemViewModel.From(session.Path[i], i));
            }
        }
        catch (InvalidOperationException)
        {
            IsJackedIn = false;
        }
    }
}

/// <summary>One node in the path-visualization tree — one per PathSegment in the live session.</summary>
public sealed class PathItemViewModel
{
    public required int Order { get; init; }
    public required string Kind { get; init; }
    public required string Label { get; init; }
    public required bool IsActive { get; init; }

    public static PathItemViewModel From(PathSegment segment, int order) => segment switch
    {
        JackpointSegment jp => new PathItemViewModel
        {
            Order = order,
            Kind = "Jackpoint",
            Label = $"{jp.Jackpoint.Name} (v{jp.Jackpoint.Value})",
            IsActive = segment.ExitedAt is null,
        },
        GridSegment gs => new PathItemViewModel
        {
            Order = order,
            Kind = $"{gs.Grid.Scope}",
            Label = $"{gs.Grid.Name} ({gs.Grid.Color}-{gs.Grid.SecurityRating})",
            IsActive = segment.ExitedAt is null,
        },
        HostSegment hs => new PathItemViewModel
        {
            Order = order,
            Kind = "Host",
            Label = $"{hs.Host.Name} ({hs.Host.Color}-{hs.Host.SecurityRating})",
            IsActive = segment.ExitedAt is null,
        },
        _ => new PathItemViewModel { Order = order, Kind = "?", Label = "?", IsActive = false },
    };
}
