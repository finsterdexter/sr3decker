using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SR3Decker.Avalonia.Services.Dialogs;
using SR3Decker.Avalonia.Services.Rulebook;
using SR3Decker.Avalonia.Services.UserSettings;
using SR3Decker.Data.Books;
using SR3Decker.Avalonia.ViewModels.Dialogs;
using SR3Decker.Data.Hosts;
using SR3Decker.Data.Ic;
using SR3Decker.Data.Operations;
using SR3Decker.Data.Paydata;
using SR3Decker.Database.Operations;
using SR3Decker.Simulation.Operations;
using SR3Decker.Simulation.Session;
using Program = SR3Decker.Data.Programs.Program;

namespace SR3Decker.Avalonia.ViewModels.Tabs;

/// <summary>
/// Host tab — shows discovered host info, icon row, paydata, and Actions grouped by subsystem.
/// Subsystem colour/rating visibility follows HostKnowledge, overridden by GM mode.
/// </summary>
public partial class HostTabViewModel : ViewModelBase
{
    private readonly IMatrixSessionService _session;
    private readonly SystemOperationRepository _operations;
    private readonly IDialogService _dialogs;
    private readonly IUserSettingsService _settings;
    private readonly IRulebookLinkService _rulebookLinks;

    public HostTabViewModel(
        IMatrixSessionService session,
        SystemOperationRepository operations,
        IDialogService dialogs,
        IUserSettingsService settings,
        IRulebookLinkService rulebookLinks)
    {
        _session = session;
        _operations = operations;
        _dialogs = dialogs;
        _settings = settings;
        _rulebookLinks = rulebookLinks;

        OperationGroups = new ObservableCollection<SubsystemOperationGroup>();
        IconRow = new ObservableCollection<HostIconChip>();
        Paydata = new ObservableCollection<PaydataFile>();
        SubsystemReadouts = new ObservableCollection<SubsystemReadout>();
        UtilityOptions = new ObservableCollection<Program>();
        BuildOperationGroups();

        _session.SessionChanged += (_, _) => RefreshFromSession();
        _settings.SettingsChanged += (_, _) =>
        {
            BuildOperationGroups();
            RefreshFromSession();
        };
        RefreshFromSession();
    }

    public ObservableCollection<SubsystemOperationGroup> OperationGroups { get; }
    public ObservableCollection<OperationListItem> AllOperations { get; } = new();
    public ObservableCollection<HostIconChip> IconRow { get; }
    public ObservableCollection<PaydataFile> Paydata { get; }
    public ObservableCollection<SubsystemReadout> SubsystemReadouts { get; }
    public ObservableCollection<Program> UtilityOptions { get; }

    [ObservableProperty] private OperationListItem? _selectedOperationItem;
    public SystemOperationSpec? SelectedOperation => SelectedOperationItem?.Spec;
    partial void OnSelectedOperationItemChanged(OperationListItem? value) => OnPropertyChanged(nameof(SelectedOperation));
    [ObservableProperty] private Program? _selectedUtility;
    [ObservableProperty] private int _hackingPoolSpend;
    [ObservableProperty] private string? _hostSummary;
    [ObservableProperty] private string? _currentTally;
    [ObservableProperty] private string? _detectionFactor;
    [ObservableProperty] private string? _lastResult;

    [RelayCommand]
    private async Task ExecuteOperationAsync()
    {
        if (SelectedOperation is null) return;
        try
        {
            var session = _session.Session;
            var activeUtilities = session.Decker.LoadedPrograms;
            var utility = SelectedUtility
                ?? activeUtilities.FirstOrDefault(p =>
                    SelectedOperation.RequiredUtility is not null &&
                    string.Equals(p.Name, SelectedOperation.RequiredUtility, StringComparison.OrdinalIgnoreCase))
                ?? activeUtilities.FirstOrDefault();

            var targetSubsystemRating = SelectedOperation.TargetSubsystem is { } sub && session.CurrentHost is { } host
                ? host.Subsystems.FirstOrDefault(s => s.Subsystem == sub)?.Rating ?? host.SecurityRating
                : (session.CurrentHost?.SecurityRating ?? 4);

            var rollReq = new DiceRollRequest
            {
                OperationLabel = SelectedOperation.DisplayName,
                BaseDice = utility?.Rating ?? session.Decker.ComputerSkill,
                TargetNumber = targetSubsystemRating,
                MaxPoolSpend = session.HackingPoolRemaining,
                DefaultPoolSpend = HackingPoolSpend,
                Description = SelectedOperation.Description,
                HostSecurityRating = session.CurrentHost?.SecurityRating ?? 4,
                DetectionFactor = session.DetectionFactor,
                TallyModifierFromOperation = SelectedOperation.TallyModifier,
            };
            var outcome = await _dialogs.ShowDiceRollAsync(rollReq);
            if (outcome is null || !outcome.Accepted)
            {
                LastResult = "Operation cancelled.";
                return;
            }

            var result = _session.ExecuteOperation(new OperationRequest
            {
                Kind = SelectedOperation.Kind,
                Utility = utility,
                ActiveUtilities = activeUtilities.ToList(),
                HackingPoolSpend = outcome.PoolSpend,
                PrerolledMatrixRoll = outcome.RolledResult,
                PrerolledSystemRoll = outcome.OpposingSystemRoll,
                KarmaRerolledOnes = outcome.RerollOnes,
            });
            LastResult = result.Summary;
        }
        catch (InvalidOperationException)
        {
            LastResult = "No active session — connect to a host first.";
        }
    }

    [RelayCommand]
    private void OpenRuleLink(OperationListItem? item)
    {
        if (item?.Citation is null) return;
        if (!_rulebookLinks.HasLink(item.Citation)) return;
        try { _rulebookLinks.Open(item.Citation); }
        catch (Exception ex) { LastResult = $"Could not open rulebook: {ex.Message}"; }
    }

    [RelayCommand]
    private void ResolveIcTurn()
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

    private void BuildOperationGroups()
    {
        OperationGroups.Clear();
        AllOperations.Clear();
        var showCitations = _settings.ShowRulebookHyperlinks;
        var groups = _operations.All
            .GroupBy(o => o.TargetSubsystem)
            .OrderBy(g => g.Key.HasValue ? (int)g.Key.Value : 99);
        foreach (var g in groups)
        {
            var label = g.Key?.ToString() ?? "Ungated";
            var items = g.OrderBy(o => o.DisplayName).Select(spec => new OperationListItem
            {
                Spec = spec,
                TooltipText = showCitations ? BuildCitation(spec) : null,
                Citation = spec.Source,
                HasRuleLink = showCitations && _rulebookLinks.HasLink(spec.Source),
            }).ToList();
            OperationGroups.Add(new SubsystemOperationGroup
            {
                Label = label,
                Operations = new ObservableCollection<OperationListItem>(items),
            });
            foreach (var item in items) AllOperations.Add(item);
        }
        SelectedOperationItem ??= AllOperations.FirstOrDefault(i =>
            i.Spec.Kind == Data.Operations.SystemOperationKind.AnalyzeHost)
            ?? AllOperations.FirstOrDefault();
    }

    private static string? BuildCitation(SystemOperationSpec spec)
    {
        var citation = spec.Source is { } src ? $" ({src})" : "";
        var body = string.IsNullOrWhiteSpace(spec.Description)
            ? spec.DisplayName
            : spec.Description;
        return $"{body}{citation}";
    }

    private void RefreshFromSession()
    {
        try
        {
            var session = _session.Session;
            var host = session.CurrentHost;

            if (host is null)
            {
                HostSummary = "Not logged on to a host.";
                CurrentTally = "Tally: —";
                DetectionFactor = "DF: —";
                SubsystemReadouts.Clear();
                Paydata.Clear();
                IconRow.Clear();
                UtilityOptions.Clear();
                return;
            }

            var knowledge = session.KnowledgeFor(host.Id);
            knowledge.GmOverride = _settings.GmMode;

            HostSummary = knowledge.IsHostAllInfoKnown || knowledge.IsHostSecurityRatingKnown
                ? $"{host.Name} — {host.Color}-{host.SecurityRating}"
                : knowledge.IsHostColorKnown
                    ? $"{host.Name} — {host.Color} [unknown rating]"
                    : $"{host.Name} — [unknown]";
            CurrentTally = $"Tally: {session.CurrentTally}";
            DetectionFactor = $"DF: {session.DetectionFactor}";

            SubsystemReadouts.Clear();
            foreach (var sub in host.Subsystems)
            {
                var typeKnown = knowledge.IsSubsystemTypeRevealed(sub.Subsystem);
                var ratingKnown = knowledge.IsSubsystemRatingRevealed(sub.Subsystem);
                SubsystemReadouts.Add(new SubsystemReadout
                {
                    Subsystem = sub.Subsystem,
                    Display = ratingKnown
                        ? $"{sub.Subsystem} {sub.Color}-{sub.Rating}"
                        : typeKnown
                            ? $"{sub.Subsystem} [unknown rating]"
                            : $"{sub.Subsystem} [?]",
                    Revealed = typeKnown,
                });
            }

            Paydata.Clear();
            foreach (var file in host.PaydataFiles.Where(f => knowledge.IsPaydataVisible(f.Id)))
            {
                Paydata.Add(file);
            }

            IconRow.Clear();
            IconRow.Add(new HostIconChip
            {
                Name = session.Decker.Name,
                IsDecker = true,
                IsHostile = false,
            });
            foreach (var ic in session.ActiveIc.Where(ic => !ic.Crashed && knowledge.IsIconVisible(ic.Definition.DisplayName)))
            {
                IconRow.Add(new HostIconChip
                {
                    Name = $"{ic.Definition.DisplayName} r{ic.Rating}",
                    IsDecker = false,
                    IsHostile = true,
                });
            }

            UtilityOptions.Clear();
            foreach (var p in session.Decker.LoadedPrograms)
            {
                UtilityOptions.Add(p);
            }
        }
        catch (InvalidOperationException)
        {
            HostSummary = "No active session.";
            CurrentTally = "Tally: —";
            DetectionFactor = "DF: —";
        }
    }
}

public sealed class SubsystemOperationGroup
{
    public required string Label { get; init; }
    public required ObservableCollection<OperationListItem> Operations { get; init; }
}

/// <summary>Wraps a SystemOperationSpec for display — carries the computed tooltip when rulebook citations are enabled.</summary>
public sealed class OperationListItem
{
    public required SystemOperationSpec Spec { get; init; }
    public string? TooltipText { get; init; }
    public BookReference? Citation { get; init; }
    public bool HasRuleLink { get; init; }
    public string DisplayName => Spec.DisplayName;
    public string CitationDisplay => Citation is null ? "" : Citation.ToString();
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
}
