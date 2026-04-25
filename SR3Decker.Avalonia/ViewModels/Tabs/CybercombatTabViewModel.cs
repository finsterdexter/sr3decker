using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SR3Decker.Avalonia.Services.Dialogs;
using SR3Decker.Data.Ic;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Combat;
using SR3Decker.Simulation.Session;
using Program = SR3Decker.Data.Programs.Program;

namespace SR3Decker.Avalonia.ViewModels.Tabs;

/// <summary>Active-combat tab. Shown when any IC is live. Drives initiative, decker actions, round end.</summary>
public partial class CybercombatTabViewModel : ViewModelBase
{
    private readonly IMatrixSessionService _session;
    private readonly IDialogService _dialogs;
    private bool _wasInCombat;
    private int _lastLogCount;

    public CybercombatTabViewModel(IMatrixSessionService session, IDialogService dialogs)
    {
        _session = session;
        _dialogs = dialogs;
        _session.SessionChanged += (_, _) => RefreshFromSession();
        InitiativeOrder = new ObservableCollection<CombatParticipant>();
        ActiveIc = new ObservableCollection<IcInstance>();
        AttackTargets = new ObservableCollection<IcInstance>();
        AvailableAttackUtilities = new ObservableCollection<Program>();
        CombatLog = new ObservableCollection<LogEntry>();
    }

    public ObservableCollection<CombatParticipant> InitiativeOrder { get; }
    public ObservableCollection<IcInstance> ActiveIc { get; }
    public ObservableCollection<IcInstance> AttackTargets { get; }
    public ObservableCollection<Program> AvailableAttackUtilities { get; }
    public ObservableCollection<LogEntry> CombatLog { get; }

    [ObservableProperty] private IcInstance? _selectedTarget;
    [ObservableProperty] private Program? _selectedAttackUtility;
    [ObservableProperty] private int _combatPoolSpend;
    [ObservableProperty] private int _combatPoolRemaining;
    [ObservableProperty] private string? _currentActorLabel;
    [ObservableProperty] private string? _roundLabel;
    [ObservableProperty] private string? _lastAction;
    [ObservableProperty] private int _traceProgress;
    [ObservableProperty] private bool _inCombat;

    // Damage summary — consolidated readout for the tab.
    [ObservableProperty] private int _personaBoxes;
    [ObservableProperty] private int _personaBoxesMax = 10;
    [ObservableProperty] private string? _personaWoundLabel;
    [ObservableProperty] private int _deckBoxes;
    [ObservableProperty] private int _deckBoxesMax = 10;
    [ObservableProperty] private string? _deckWoundLabel;
    [ObservableProperty] private string? _deckConditionLabel;

    /// <summary>Fired when combat ends so the shell can switch back to the Matrix tab.</summary>
    public event EventHandler? RequestSwitchToMatrixTab;

    [RelayCommand]
    private void StartCombat()
    {
        try
        {
            _session.StartCombat();
            LastAction = "Combat started.";
        }
        catch (InvalidOperationException ex)
        {
            LastAction = ex.Message;
        }
    }

    [RelayCommand]
    private void Attack()
    {
        if (SelectedTarget is null || SelectedAttackUtility is null) return;
        try
        {
            var result = _session.DeckerAttack(SelectedTarget, SelectedAttackUtility.Rating, CombatPoolSpend);
            LastAction = result.Summary;
        }
        catch (InvalidOperationException ex)
        {
            LastAction = ex.Message;
        }
    }

    [RelayCommand]
    private void Defend()
    {
        try
        {
            var result = _session.DeckerDefend(CombatPoolSpend);
            LastAction = result.Summary;
        }
        catch (InvalidOperationException ex)
        {
            LastAction = ex.Message;
        }
    }

    [RelayCommand]
    private void AdvanceActor()
    {
        try
        {
            _session.AdvanceCombatActor();
        }
        catch (InvalidOperationException ex)
        {
            LastAction = ex.Message;
        }
    }

    [RelayCommand]
    private void ResolveIcTurn()
    {
        try
        {
            var batch = _session.ResolveIcTurn();
            LastAction = batch.Results.Count == 0
                ? "No IC to resolve."
                : string.Join(" • ", batch.Results.Select(r => r.Result.Summary));
        }
        catch (InvalidOperationException ex)
        {
            LastAction = ex.Message;
        }
    }

    [RelayCommand]
    private void EndRound()
    {
        _session.EndCombatRound();
    }

    private void RefreshFromSession()
    {
        try
        {
            var session = _session.Session;
            var inCombatNow = _session.Combat.State is not null;

            // Detect combat end transition.
            if (_wasInCombat && !inCombatNow)
            {
                _ = ShowCombatEndedAsync();
            }
            _wasInCombat = inCombatNow;

            InCombat = inCombatNow;
            CombatPoolRemaining = session.CombatPoolRemaining;
            TraceProgress = session.RealWorldTraceProgress;

            // Damage summary — wound modifiers per SR3 core p.126 applied to boxes filled.
            PersonaBoxes = session.PersonaStun.BoxesFilled;
            PersonaBoxesMax = session.PersonaStun.TrackSize;
            PersonaWoundLabel = WoundLabel(PersonaBoxes, PersonaBoxesMax);
            DeckBoxes = session.DeckPhysical.BoxesFilled;
            DeckBoxesMax = session.DeckPhysical.TrackSize;
            DeckWoundLabel = WoundLabel(DeckBoxes, DeckBoxesMax);
            DeckConditionLabel = DeckBoxes >= DeckBoxesMax
                ? "DECK CRASHED"
                : DeckBoxes > 0 ? "Damaged" : "Nominal";

            ActiveIc.Clear();
            AttackTargets.Clear();
            foreach (var ic in session.ActiveIc.Where(ic => !ic.Crashed))
            {
                ActiveIc.Add(ic);
                AttackTargets.Add(ic);
            }

            AvailableAttackUtilities.Clear();
            foreach (var p in session.Decker.LoadedPrograms
                .Where(p => p.Type is Data.Programs.ProgramType.Offensive))
            {
                AvailableAttackUtilities.Add(p);
            }

            InitiativeOrder.Clear();
            if (_session.Combat.State is { } state)
            {
                foreach (var p in state.Participants.OrderByDescending(p => p.InitiativeRemaining))
                {
                    InitiativeOrder.Add(p);
                }
                CurrentActorLabel = state.CurrentActor?.ToString() ?? "—";
                RoundLabel = $"Round {state.RoundNumber}";
            }
            else
            {
                CurrentActorLabel = "Not in combat.";
                RoundLabel = "";
            }

            // Sync combat log from session entries tagged "Combat".
            var log = session.Log;
            for (var i = _lastLogCount; i < log.Count; i++)
            {
                if (string.Equals(log[i].Category, "Combat", StringComparison.OrdinalIgnoreCase))
                {
                    CombatLog.Add(log[i]);
                }
            }
            _lastLogCount = log.Count;
        }
        catch (InvalidOperationException)
        {
            InCombat = false;
            CurrentActorLabel = "No session.";
            _wasInCombat = false;
        }
    }

    private async Task ShowCombatEndedAsync()
    {
        await _dialogs.ShowMessageAsync("Combat Ended", "All IC have been neutralized. Combat is over.");
        RequestSwitchToMatrixTab?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// SR3 wound-modifier brackets (core p.126): L (1–2) → +0, M (3–5) → +1, S (6–9) → +2,
    /// D (10) → +3. The label is used purely for display.
    /// </summary>
    private static string WoundLabel(int boxes, int max) => boxes switch
    {
        <= 0 => "Unhurt (+0)",
        < 3 => "Light (+0)",
        < 6 => "Moderate (+1)",
        < 10 => "Serious (+2)",
        _ => boxes >= max ? "Deadly (+4)" : "Deadly (+3)",
    };
}
