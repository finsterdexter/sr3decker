using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SR3Decker.Avalonia.ViewModels.Tabs;
using SR3Decker.Simulation.Session;

namespace SR3Decker.Avalonia.ViewModels;

/// <summary>
/// Shell view-model: owns the tab VMs and the persistent status-bar state.
/// Every tab subscribes to SessionChanged; this VM also listens and refreshes the status bar.
/// Cybercombat tab visibility follows whether combat is active.
/// </summary>
public partial class MatrixShellViewModel : ViewModelBase
{
    private readonly IMatrixSessionService _session;

    public MatrixShellViewModel(
        IMatrixSessionService session,
        DeckerTabViewModel deckerVm,
        MatrixTabViewModel matrixVm,
        CybercombatTabViewModel combatVm,
        SecuritySheafTabViewModel sheafVm,
        LogTabViewModel logVm)
    {
        _session = session;
        DeckerVm = deckerVm;
        MatrixVm = matrixVm;
        CombatVm = combatVm;
        SheafVm = sheafVm;
        LogVm = logVm;

        CombatVm.RequestSwitchToMatrixTab += (_, _) => SelectedTabIndex = 1; // Matrix tab

        _session.SessionChanged += (_, _) => RefreshStatusBar();
        RefreshStatusBar();
    }

    public DeckerTabViewModel DeckerVm { get; }
    public MatrixTabViewModel MatrixVm { get; }
    public CybercombatTabViewModel CombatVm { get; }
    public SecuritySheafTabViewModel SheafVm { get; }
    public LogTabViewModel LogVm { get; }

    [ObservableProperty] private string _path = "Offline";
    [ObservableProperty] private string _tally = "Tally: —";
    [ObservableProperty] private string _detectionFactor = "DF: —";
    [ObservableProperty] private string _hackingPool = "Hacking: —";
    [ObservableProperty] private string _combatPool = "Combat: —";
    [ObservableProperty] private string _karmaPool = "Karma: —";
    [ObservableProperty] private string _personaDamage = "Stun: 0/10";
    [ObservableProperty] private string _deckDamage = "Deck: 0/10";
    [ObservableProperty] private bool _cybercombatTabVisible;
    [ObservableProperty] private bool _sessionActive;
    [ObservableProperty] private int _selectedTabIndex;

    /// <summary>Active masking/running utilities — rendered as a chip row in the status bar.</summary>
    public ObservableCollection<string> RunningUtilities { get; } = new();

    [RelayCommand]
    private void RefreshHackingPool()
    {
        try { _session.RefreshHackingPool(); } catch (InvalidOperationException) { /* no session */ }
    }

    [RelayCommand]
    private void RefreshCombatPool()
    {
        try { _session.RefreshCombatPool(); } catch (InvalidOperationException) { /* no session */ }
    }

    [RelayCommand]
    private void RefreshKarmaPool()
    {
        try { _session.RefreshKarmaPool(); } catch (InvalidOperationException) { /* no session */ }
    }

    private void RefreshStatusBar()
    {
        try
        {
            var session = _session.Session;
            SessionActive = true;
            var pathParts = session.Path.Select(FormatSegment).ToArray();
            Path = pathParts.Length == 0 ? "Offline" : string.Join(" → ", pathParts);
            Tally = $"Tally: {session.CurrentTally}";
            DetectionFactor = $"DF: {session.DetectionFactor}";
            HackingPool = $"Hacking: {session.HackingPoolRemaining}/{session.Decker.HackingPoolMax}";
            CombatPool = $"Combat: {session.CombatPoolRemaining}/{session.Decker.CombatPoolMax}";
            KarmaPool = $"Karma: {session.KarmaPoolRemaining}/{session.Decker.KarmaPoolMax}";
            PersonaDamage = $"Stun: {session.PersonaStun.BoxesFilled}/{session.PersonaStun.TrackSize}";
            DeckDamage = $"Deck: {session.DeckPhysical.BoxesFilled}/{session.DeckPhysical.TrackSize}";
            CybercombatTabVisible = session.ActiveIc.Any(ic => !ic.Crashed) || _session.Combat.State is not null;

            RunningUtilities.Clear();
            foreach (var name in GetActiveMaskingUtilities(session))
            {
                RunningUtilities.Add(name);
            }
            foreach (var op in session.ActiveOngoingOperations.Distinct())
            {
                RunningUtilities.Add(op);
            }
        }
        catch (InvalidOperationException)
        {
            SessionActive = false;
            Path = "Offline";
            HackingPool = "Hacking: —";
            CombatPool = "Combat: —";
            KarmaPool = "Karma: —";
            CybercombatTabVisible = false;
            RunningUtilities.Clear();
        }
    }

    private static string FormatSegment(Data.Grids.PathSegment segment) => segment switch
    {
        Data.Grids.JackpointSegment jp => jp.Jackpoint.Name,
        Data.Grids.GridSegment gs => gs.Grid.Name,
        Data.Grids.HostSegment hs => hs.Host.Name,
        _ => "?",
    };

    private static readonly string[] MaskingUtilityNames =
        { "Sleaze", "Cloak", "Camo", "Decoy" };

    private static IEnumerable<string> GetActiveMaskingUtilities(Data.Session.MatrixSession session)
    {
        foreach (var p in session.Decker.LoadedPrograms)
        {
            if (MaskingUtilityNames.Contains(p.Name, StringComparer.OrdinalIgnoreCase))
            {
                yield return $"{p.Name} r{p.Rating}";
            }
        }
    }
}
