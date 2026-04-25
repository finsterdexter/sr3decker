using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SR3Decker.Avalonia.Services.Dialogs;
using SR3Decker.Avalonia.Services.UserSettings;
using SR3Decker.Avalonia.ViewModels.Dialogs;
using SR3Decker.Data.Grids;
using SR3Decker.Data.Hosts;
using SR3Decker.Data.Ic;
using SR3Decker.Data.Operations;
using SR3Decker.Data.Paydata;
using SR3Decker.Data.Session;
using SR3Decker.Database.Grids;
using SR3Decker.Database.Hosts;
using SR3Decker.Database.Jackpoints;
using SR3Decker.Database.Operations;
using SR3Decker.Simulation.Dice;
using SR3Decker.Simulation.Hosts;
using SR3Decker.Simulation.Operations;
using SR3Decker.Simulation.Session;
using Program = SR3Decker.Data.Programs.Program;

namespace SR3Decker.Avalonia.ViewModels.Tabs;

/// <summary>
/// Matrix tab — the main simulation dashboard. Replaces Host + Connect tabs.
/// State-aware: Offline → Grid → Host. Context-filtered action buttons.
/// </summary>
public partial class MatrixTabViewModel : ViewModelBase
{
    private static int _nextGridId = 1000;

    private readonly IMatrixSessionService _session;
    private readonly DeckerTabViewModel _deckerTab;
    private readonly JackpointRepository _jackpoints;
    private readonly GridRepository _grids;
    private readonly HostTemplateRepository _hosts;
    private readonly IDialogService _dialogs;
    private readonly SystemOperationRepository _operations;
    private readonly IUserSettingsService _settings;

    public MatrixTabViewModel(
        IMatrixSessionService session,
        DeckerTabViewModel deckerTab,
        JackpointRepository jackpoints,
        GridRepository grids,
        HostTemplateRepository hosts,
        IDialogService dialogs,
        SystemOperationRepository operations,
        IUserSettingsService settings)
    {
        _session = session;
        _deckerTab = deckerTab;
        _jackpoints = jackpoints;
        _grids = grids;
        _hosts = hosts;
        _dialogs = dialogs;
        _operations = operations;
        _settings = settings;

        JackpointOptions = new ObservableCollection<JackpointValue>(_jackpoints.All);
        GridOptions = new ObservableCollection<Grid>(_grids.All);
        EntryGridOptions = new ObservableCollection<Grid>(_grids.All.Where(g => g.Scope == GridScope.Ltg));
        HostOptions = new ObservableCollection<HostTemplate>(_hosts.All);
        SystemColors = new ObservableCollection<SystemColor>(new[] { SystemColor.Blue, SystemColor.Green, SystemColor.Orange, SystemColor.Red });
        HostArchetypeOptions = new ObservableCollection<HostGenerator.Archetype>(Enum.GetValues<HostGenerator.Archetype>());
        PathItems = new ObservableCollection<PathItemViewModel>();
        AvailableOperations = new ObservableCollection<SystemOperationSpec>();
        SubsystemReadouts = new ObservableCollection<SubsystemReadout>();
        Paydata = new ObservableCollection<PaydataFile>();
        IconRow = new ObservableCollection<HostIconChip>();
        UtilityOptions = new ObservableCollection<Program>();

        SelectedJackpoint = JackpointOptions.FirstOrDefault();
        SelectedEntryGrid = EntryGridOptions.FirstOrDefault(g => g.Name.Contains("Seattle")) ?? EntryGridOptions.FirstOrDefault();
        SelectedTraverseGrid = GridOptions.FirstOrDefault(g => g.Name.Contains("UCAS")) ?? GridOptions.FirstOrDefault();
        SelectedHost = HostOptions.FirstOrDefault();

        _session.SessionChanged += (_, _) => Refresh();
        _settings.SettingsChanged += (_, _) => Refresh();
        Refresh();
    }

    // --- Collections ---
    public ObservableCollection<JackpointValue> JackpointOptions { get; }
    public ObservableCollection<Grid> GridOptions { get; }
    public ObservableCollection<Grid> EntryGridOptions { get; }
    public ObservableCollection<HostTemplate> HostOptions { get; }
    public ObservableCollection<SystemColor> SystemColors { get; }
    public ObservableCollection<HostGenerator.Archetype> HostArchetypeOptions { get; }
    public ObservableCollection<PathItemViewModel> PathItems { get; }
    public ObservableCollection<SystemOperationSpec> AvailableOperations { get; }
    public ObservableCollection<SubsystemReadout> SubsystemReadouts { get; }
    public ObservableCollection<PaydataFile> Paydata { get; }
    public ObservableCollection<HostIconChip> IconRow { get; }
    public ObservableCollection<Program> UtilityOptions { get; }

    // --- Selected items ---
    [ObservableProperty] private JackpointValue? _selectedJackpoint;
    [ObservableProperty] private Grid? _selectedEntryGrid;
    [ObservableProperty] private Grid? _selectedTraverseGrid;
    [ObservableProperty] private HostTemplate? _selectedHost;
    [ObservableProperty] private SystemOperationSpec? _selectedOperation;
    [ObservableProperty] private Program? _selectedUtility;
    [ObservableProperty] private int _hackingPoolSpend;
    [ObservableProperty] private SystemColor _generatedHostColor = SystemColor.Green;
    [ObservableProperty] private HostGenerator.Archetype _generatedHostArchetype = HostGenerator.Archetype.General;

    // --- State ---
    [ObservableProperty] private MatrixLocation _currentLocation = MatrixLocation.Offline;
    [ObservableProperty] private bool _showOfflineView = true;
    [ObservableProperty] private bool _showGridView;
    [ObservableProperty] private bool _hasLocatedHost;
    [ObservableProperty] private bool _showHostView;
    [ObservableProperty] private string _pathSummary = "Offline";
    [ObservableProperty] private string _tallyText = "Tally: —";
    [ObservableProperty] private string _detectionFactorText = "DF: —";
    [ObservableProperty] private string _hostSummary = "";
    [ObservableProperty] private string _lastResult = "";
    [ObservableProperty] private bool _isJackedIn;
    [ObservableProperty] private bool _pendingCybercombat;
    [ObservableProperty] private string _pendingCombatText = "";
    [ObservableProperty] private IcInstance? _selectedIc;
    [ObservableProperty] private bool _showIcActionPanel;

    partial void OnSelectedHostChanged(HostTemplate? value) => HasLocatedHost = false;

    partial void OnSelectedIcChanged(IcInstance? value)
    {
        ShowIcActionPanel = value is not null;
    }

    // --- Commands: Connect ---

    [RelayCommand]
    private async Task JackInAsync()
    {
        var decker = _deckerTab.BuildDecker();
        if (decker is null || SelectedJackpoint is null)
        {
            LastResult = "Pick a cyberdeck and a jackpoint before jacking in.";
            return;
        }

        var entryGrid = SelectedEntryGrid ?? new Grid
        {
            Id = Interlocked.Increment(ref _nextGridId),
            Name = "Seattle LTG",
            Scope = GridScope.Ltg,
            Color = SystemColor.Green,
            SecurityRating = 4,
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

        var result = await ExecuteConnectOperationAsync(SystemOperationKind.LogonToLtg, targetGrid: entryGrid);
        LastResult = result?.Succeeded == true
            ? $"Jacked in at {jackpoint.Name} → Logged on to {entryGrid.Name}."
            : $"Jacked in at {jackpoint.Name} → Failed to log on to {entryGrid.Name}.";
    }

    [RelayCommand]
    private async Task TraverseAsync()
    {
        try
        {
            var grid = SelectedTraverseGrid;
            if (grid is null)
            {
                LastResult = "Pick a target grid to traverse.";
                return;
            }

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
                LastResult = $"Traversed to {grid.Name}.";
            }
            else
            {
                LastResult = $"Failed to traverse to {grid.Name}.";
            }
        }
        catch (InvalidOperationException)
        {
            LastResult = "Jack in first — no session to traverse.";
        }
    }

    [RelayCommand]
    private async Task LogOnAsync()
    {
        if (SelectedHost is null)
        {
            LastResult = "Pick a host to log on to.";
            return;
        }
        try
        {
            var host = SelectedHost.Host;
            var logonResult = await ExecuteConnectOperationAsync(SystemOperationKind.LogonToHost, targetHost: host);
            if (logonResult?.Succeeded == true)
            {
                _session.LogOntoHost(host);
                LastResult = $"Logged on to {host.Name}.";
            }
            else
            {
                LastResult = $"Failed to log on to {host.Name}.";
            }
        }
        catch (InvalidOperationException)
        {
            LastResult = "Jack in first.";
        }
    }

    [RelayCommand]
    private async Task LogOffAsync()
    {
        try
        {
            var session = _session.Session;
            var graceful = _session.ExecuteOperation(new OperationRequest
            {
                Kind = SystemOperationKind.GracefulLogoff,
                ActiveUtilities = session.Decker.LoadedPrograms.ToList(),
            });

            if (!graceful.Succeeded)
            {
                var confirm = await _dialogs.ConfirmAsync("Jack Out?", "Active IC prevents graceful logoff. Jack out and risk dump shock?");
                if (!confirm)
                {
                    LastResult = "Log off cancelled — IC still active.";
                    return;
                }

                var jack = _session.ExecuteOperation(new OperationRequest
                {
                    Kind = SystemOperationKind.JackOut,
                    ActiveUtilities = session.Decker.LoadedPrograms.ToList(),
                });
                LastResult = jack.Summary;
            }
            else
            {
                LastResult = graceful.Summary;
            }

            _session.LogOff();
        }
        catch (InvalidOperationException)
        {
            LastResult = "No active session.";
        }
    }

    [RelayCommand]
    private void GenerateHost()
    {
        var random = new System.Random();
        var host = HostGenerator.Generate(GeneratedHostColor, new DefaultRandomProvider(), GeneratedHostArchetype);
        var template = new HostTemplate { Id = host.Id, Host = host, Description = host.Description };
        HostOptions.Add(template);
        SelectedHost = template;
        LastResult = $"Generated {host.Name} ({host.Color}-{host.SecurityRating}).";
    }

    // --- Commands: Host operations ---

    [RelayCommand]
    private async Task ExecuteOperationAsync(SystemOperationSpec? spec)
    {
        if (spec is null) return;
        await ExecuteOperationCoreAsync(spec);
    }

    [RelayCommand]
    private async Task ExecuteOperationByKindAsync(string? kindName)
    {
        if (kindName is null) return;
        if (!Enum.TryParse<SystemOperationKind>(kindName, ignoreCase: true, out var kind))
        {
            LastResult = $"Unknown operation kind: {kindName}";
            return;
        }
        var spec = _operations.All.FirstOrDefault(o => o.Kind == kind);
        if (spec is null)
        {
            LastResult = $"Operation not found: {kindName}";
            return;
        }
        await ExecuteOperationCoreAsync(spec);
    }

    private async Task ExecuteOperationCoreAsync(SystemOperationSpec spec)
    {
        try
        {
            var session = _session.Session;
            var activeUtilities = session.Decker.LoadedPrograms;
            var utility = SelectedUtility
                ?? activeUtilities.FirstOrDefault(p =>
                    spec.RequiredUtility is not null &&
                    string.Equals(p.Name, spec.RequiredUtility, StringComparison.OrdinalIgnoreCase))
                ?? activeUtilities.FirstOrDefault();

            var targetSubsystemRating = spec.TargetSubsystem is { } sub && session.CurrentHost is { } host
                ? host.Subsystems.FirstOrDefault(s => s.Subsystem == sub)?.Rating ?? host.SecurityRating
                : (session.CurrentHost?.SecurityRating ?? session.CurrentGrid?.SecurityRating ?? session.Decker.Cyberdeck.Mpcp);

            var rollReq = new DiceRollRequest
            {
                OperationLabel = spec.DisplayName,
                BaseDice = utility?.Rating ?? session.Decker.ComputerSkill,
                TargetNumber = targetSubsystemRating,
                MaxPoolSpend = session.HackingPoolRemaining,
                DefaultPoolSpend = HackingPoolSpend,
                Description = spec.Description,
                HostSecurityRating = session.CurrentHost?.SecurityRating ?? session.CurrentGrid?.SecurityRating ?? 4,
                DetectionFactor = session.DetectionFactor,
                TallyModifierFromOperation = spec.TallyModifier,
            };
            var outcome = await _dialogs.ShowDiceRollAsync(rollReq);
            if (outcome is null || !outcome.Accepted)
            {
                LastResult = "Operation cancelled.";
                return;
            }

            var result = _session.ExecuteOperation(new OperationRequest
            {
                Kind = spec.Kind,
                Utility = utility,
                ActiveUtilities = activeUtilities.ToList(),
                HackingPoolSpend = outcome.PoolSpend,
                PrerolledMatrixRoll = outcome.RolledResult,
                PrerolledSystemRoll = outcome.OpposingSystemRoll,
                KarmaRerolledOnes = outcome.RerollOnes,
            });
            LastResult = result.Summary;

            if (spec.Kind == SystemOperationKind.LocateHost && result.Succeeded)
            {
                HasLocatedHost = true;
            }

            // Check for pending cybercombat after operation.
            if (_session.Session.PendingCybercombat)
            {
                await ShowHostileIcDialogAsync();
            }
        }
        catch (InvalidOperationException)
        {
            LastResult = "No active session.";
        }
    }

    [RelayCommand]
    private async Task SurgicalAttackAsync(IcInstance? target)
    {
        if (target is null) return;
        try
        {
            var session = _session.Session;
            var attackUtility = session.Decker.LoadedPrograms
                .FirstOrDefault(p => p.Type == Data.Programs.ProgramType.Offensive);
            if (attackUtility is null)
            {
                LastResult = "No attack utility loaded.";
                return;
            }

            var rollReq = new DiceRollRequest
            {
                OperationLabel = $"Attack {target.Definition.DisplayName}",
                BaseDice = attackUtility.Rating,
                TargetNumber = target.Rating,
                MaxPoolSpend = session.CombatPoolRemaining,
                DefaultPoolSpend = 0,
                Description = "Surgical attack on spotted IC outside of turn-based combat.",
            };
            var outcome = await _dialogs.ShowDiceRollAsync(rollReq);
            if (outcome is null || !outcome.Accepted)
            {
                LastResult = "Attack cancelled.";
                return;
            }

            var result = _session.SurgicalAttack(target, attackUtility.Rating, outcome.PoolSpend);
            LastResult = result.Summary;
        }
        catch (InvalidOperationException)
        {
            LastResult = "No active session.";
        }
    }

    [RelayCommand]
    private async Task EnterCybercombatAsync()
    {
        try
        {
            var state = _session.AcknowledgeCybercombat();
            // Show initiative results dialog, then switch to Cybercombat tab.
            // The shell VM handles tab visibility; we just log here.
            LastResult = $"Cybercombat engaged — Round {state.RoundNumber}. {string.Join(", ", state.Participants.Select(p => $"{p.Name}: {p.InitiativeRolled}"))}";
        }
        catch (InvalidOperationException)
        {
            LastResult = "No active session.";
        }
    }

    [RelayCommand]
    private async Task ResolveIcTurnAsync()
    {
        try
        {
            var batch = _session.ResolveIcTurn();
            LastResult = batch.Results.Count == 0
                ? "No IC to resolve."
                : string.Join(" • ", batch.Results.Select(r => r.Result.Summary));
        }
        catch (InvalidOperationException)
        {
            LastResult = "No active session.";
        }
    }

    [RelayCommand]
    private void SelectIc(HostIconChip? chip)
    {
        if (chip?.Ic is { } ic)
        {
            SelectedIc = ic;
        }
        else
        {
            SelectedIc = null;
        }
    }

    [RelayCommand]
    private async Task AttackSelectedIcAsync()
    {
        if (SelectedIc is null) return;
        await SurgicalAttackAsync(SelectedIc);
    }

    [RelayCommand]
    private async Task StartCombatWithSelectedIcAsync()
    {
        if (SelectedIc is null) return;
        try
        {
            var state = _session.AcknowledgeCybercombat();
            LastResult = $"Cybercombat engaged — Round {state.RoundNumber}. {string.Join(", ", state.Participants.Select(p => $"{p.Name}: {p.InitiativeRolled}"))}";
        }
        catch (InvalidOperationException)
        {
            LastResult = "No active session.";
        }
    }

    // --- Dialogs ---

    private async Task ShowHostileIcDialogAsync()
    {
        var session = _session.Session;
        var icList = string.Join("\n", session.PendingCombatIc.Select(ic => $"• {ic.Definition.DisplayName} r{ic.Rating}"));
        var confirm = await _dialogs.ConfirmAsync(
            "Hostile IC Detected!",
            $"The following IC has spotted you and is engaging:\n{icList}\n\nEnter cybercombat?");

        if (confirm)
        {
            await EnterCybercombatAsync();
        }
    }

    // --- Helpers ---

    private async Task<OperationResult?> ExecuteConnectOperationAsync(
        SystemOperationKind kind,
        Host? targetHost = null,
        Grid? targetGrid = null)
    {
        var session = _session.Session;
        var spec = _operations.GetByKind(kind);
        if (spec is null) return null;

        var activeUtilities = session.Decker.LoadedPrograms;
        var utility = activeUtilities.FirstOrDefault(p =>
            spec.RequiredUtility is not null &&
            string.Equals(p.Name, spec.RequiredUtility, StringComparison.OrdinalIgnoreCase))
            ?? activeUtilities.FirstOrDefault();

        var targetSubsystemRating = spec.TargetSubsystem is { } sub && targetHost is { } host
            ? host.Subsystems.FirstOrDefault(s => s.Subsystem == sub)?.Rating ?? host.SecurityRating
            : (targetHost?.SecurityRating ?? session.CurrentHost?.SecurityRating ?? targetGrid?.SecurityRating ?? session.CurrentGrid?.SecurityRating ?? session.Decker.Cyberdeck.Mpcp);

        var rollReq = new DiceRollRequest
        {
            OperationLabel = spec.DisplayName,
            BaseDice = utility?.Rating ?? session.Decker.ComputerSkill,
            TargetNumber = targetSubsystemRating,
            MaxPoolSpend = session.HackingPoolRemaining,
            DefaultPoolSpend = 0,
            Description = spec.Description,
            HostSecurityRating = targetHost?.SecurityRating ?? session.CurrentHost?.SecurityRating ?? targetGrid?.SecurityRating ?? session.CurrentGrid?.SecurityRating ?? 4,
            DetectionFactor = session.DetectionFactor,
            TallyModifierFromOperation = spec.TallyModifier,
        };

        var outcome = await _dialogs.ShowDiceRollAsync(rollReq);
        if (outcome is null || !outcome.Accepted) return null;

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

    private void Refresh()
    {
        try
        {
            var session = _session.Session;
            CurrentLocation = session.CurrentLocation;
            ShowOfflineView = CurrentLocation == MatrixLocation.Offline;
            ShowGridView = CurrentLocation == MatrixLocation.Grid;
            ShowHostView = CurrentLocation == MatrixLocation.Host;
            IsJackedIn = session.Path.Count > 0;
            PendingCybercombat = session.PendingCybercombat;
            PendingCombatText = session.PendingCybercombat
                ? $"Hostile IC: {string.Join(", ", session.PendingCombatIc.Select(ic => $"{ic.Definition.DisplayName} r{ic.Rating}"))}"
                : "";

            PathItems.Clear();
            for (var i = 0; i < session.Path.Count; i++)
            {
                PathItems.Add(PathItemViewModel.From(session.Path[i], i));
            }
            PathSummary = IsJackedIn
                ? string.Join(" → ", session.Path.Select(p => p switch
                {
                    JackpointSegment jp => jp.Jackpoint.Name,
                    GridSegment gs => gs.Grid.Name,
                    HostSegment hs => hs.Host.Name,
                    _ => "?"
                }))
                : "Offline";

            TallyText = $"Tally: {session.CurrentTally}";
            DetectionFactorText = $"DF: {session.DetectionFactor}";

            // Host state
            var host = session.CurrentHost;
            if (host is not null)
            {
                var knowledge = session.KnowledgeFor(host.Id);
                knowledge.GmOverride = _settings.GmMode;

                HostSummary = knowledge.IsHostAllInfoKnown || knowledge.IsHostSecurityRatingKnown
                    ? $"{host.Name} — {host.Color}-{host.SecurityRating}"
                    : knowledge.IsHostColorKnown
                        ? $"{host.Name} — {host.Color} [unknown rating]"
                        : $"{host.Name} — [unknown]";

                SubsystemReadouts.Clear();
                foreach (var sub in host.Subsystems)
                {
                    var typeKnown = knowledge.IsSubsystemTypeRevealed(sub.Subsystem);
                    var ratingKnown = knowledge.IsSubsystemRatingRevealed(sub.Subsystem);
                    SubsystemReadouts.Add(new SubsystemReadout
                    {
                        Subsystem = sub.Subsystem,
                        Display = ratingKnown ? $"{sub.Subsystem} {sub.Color}-{sub.Rating}" : typeKnown ? $"{sub.Subsystem} [unknown rating]" : $"{sub.Subsystem} [?]",
                        Revealed = typeKnown,
                    });
                }

                Paydata.Clear();
                foreach (var file in host.PaydataFiles.Where(f => knowledge.IsPaydataVisible(f.Id)))
                {
                    Paydata.Add(file);
                }

                // Build available operations based on location
                AvailableOperations.Clear();
                foreach (var op in _operations.All.Where(o => IsOperationAvailable(o, session)))
                {
                    AvailableOperations.Add(op);
                }
            }
            else
            {
                HostSummary = "";
                SubsystemReadouts.Clear();
                Paydata.Clear();
                AvailableOperations.Clear();
            }

            // Icon row — only show IC the decker has spotted
            IconRow.Clear();
            if (IsJackedIn)
            {
                IconRow.Add(new HostIconChip { Name = session.Decker.Name, IsDecker = true, IsHostile = false });
                foreach (var ic in session.ActiveIc.Where(ic => !ic.Crashed && ic.IsVisibleToDecker))
                {
                    IconRow.Add(new HostIconChip
                    {
                        Name = $"{ic.Definition.DisplayName} r{ic.Rating}",
                        IsDecker = false,
                        IsHostile = true,
                        VisibilityState = ic.VisibilityState,
                        Ic = ic,
                    });
                }
            }

            // Clear selected IC if it crashed or became hidden
            if (SelectedIc is { } sel && (sel.Crashed || !sel.IsVisibleToDecker))
            {
                SelectedIc = null;
            }

            UtilityOptions.Clear();
            if (IsJackedIn)
            {
                foreach (var p in session.Decker.LoadedPrograms)
                {
                    UtilityOptions.Add(p);
                }
            }
        }
        catch (InvalidOperationException)
        {
            CurrentLocation = MatrixLocation.Offline;
            ShowOfflineView = true;
            ShowGridView = false;
            ShowHostView = false;
            IsJackedIn = false;
            PendingCybercombat = false;
            PendingCombatText = "";
            PathSummary = "Offline";
            TallyText = "Tally: —";
            DetectionFactorText = "DF: —";
            HostSummary = "";
            SubsystemReadouts.Clear();
            Paydata.Clear();
            IconRow.Clear();
            AvailableOperations.Clear();
            UtilityOptions.Clear();
        }
    }

public sealed class PathItemViewModel
{
    public required int Order { get; init; }
    public required string Kind { get; init; }
    public required string Label { get; init; }
    public required bool IsActive { get; init; }

    public static PathItemViewModel From(Data.Grids.PathSegment segment, int order) => segment switch
    {
        Data.Grids.JackpointSegment jp => new PathItemViewModel
        {
            Order = order,
            Kind = "Jackpoint",
            Label = $"{jp.Jackpoint.Name} (v{jp.Jackpoint.Value})",
            IsActive = segment.ExitedAt is null,
        },
        Data.Grids.GridSegment gs => new PathItemViewModel
        {
            Order = order,
            Kind = $"{gs.Grid.Scope}",
            Label = $"{gs.Grid.Name} ({gs.Grid.Color}-{gs.Grid.SecurityRating})",
            IsActive = segment.ExitedAt is null,
        },
        Data.Grids.HostSegment hs => new PathItemViewModel
        {
            Order = order,
            Kind = "Host",
            Label = $"{hs.Host.Name} ({hs.Host.Color}-{hs.Host.SecurityRating})",
            IsActive = segment.ExitedAt is null,
        },
        _ => new PathItemViewModel { Order = order, Kind = "?", Label = "?", IsActive = false },
    };
}

public sealed class SubsystemReadout
{
    public required Subsystem Subsystem { get; init; }
    public required string Display { get; init; }
    public required bool Revealed { get; init; }
}

public sealed class HostIconChip
{
    public required string Name { get; init; }
    public required bool IsDecker { get; init; }
    public required bool IsHostile { get; init; }
    public IcVisibilityState VisibilityState { get; init; } = IcVisibilityState.Searching;
    public SR3Decker.Data.Ic.IcInstance? Ic { get; init; }
}

    private bool IsOperationAvailable(SystemOperationSpec op, MatrixSession session)
    {
        var location = session.CurrentLocation;

        // Grid-only ops
        var gridOnly = op.Kind is SystemOperationKind.LogonToLtg
            or SystemOperationKind.LogonToRtg
            or SystemOperationKind.LogonToPltg
            or SystemOperationKind.LocateHost
            or SystemOperationKind.MakeComcall
            or SystemOperationKind.TapComcall
            or SystemOperationKind.SpoofJackpoint
            or SystemOperationKind.PayOffPaydata;

        if (gridOnly && location != MatrixLocation.Grid) return false;

        // Host-only ops (have TargetSubsystem or are LogonToHost)
        var hostOnly = op.TargetSubsystem is not null || op.Kind == SystemOperationKind.LogonToHost;
        if (hostOnly && location != MatrixLocation.Host) return false;

        // Always available
        var always = op.Kind is SystemOperationKind.GracefulLogoff
            or SystemOperationKind.JackOut
            or SystemOperationKind.NullOperation
            or SystemOperationKind.SwapMemory;

        return always || location == MatrixLocation.Host || location == MatrixLocation.Grid;
    }
}


