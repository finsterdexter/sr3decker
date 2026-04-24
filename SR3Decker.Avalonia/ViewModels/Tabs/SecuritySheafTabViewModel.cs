using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SR3Decker.Avalonia.Services.UserSettings;
using SR3Decker.Data.Hosts;
using SR3Decker.Data.Ic;
using SR3Decker.Database.Hosts;
using SR3Decker.Simulation.Dice;
using SR3Decker.Simulation.Security;
using SR3Decker.Simulation.Session;

namespace SR3Decker.Avalonia.ViewModels.Tabs;

/// <summary>
/// GM view of the current host's sheaf. Default reveal state follows user settings.
/// In GM mode, steps are editable, sheaves can be imported from templates, generated
/// procedurally, and IC/tally can be injected mid-session for scenario tuning.
/// </summary>
public partial class SecuritySheafTabViewModel : ViewModelBase
{
    private readonly IMatrixSessionService _session;
    private readonly IUserSettingsService _settings;
    private readonly HostTemplateRepository _templates;
    private readonly IRandomProvider _random;

    public SecuritySheafTabViewModel(
        IMatrixSessionService session,
        IUserSettingsService settings,
        HostTemplateRepository templates,
        IRandomProvider random)
    {
        _session = session;
        _settings = settings;
        _templates = templates;
        _random = random;

        EditableSteps = new ObservableCollection<EditableSheafStep>();
        HostTemplates = new ObservableCollection<HostTemplate>(_templates.All);
        IcTypes = new ObservableCollection<IcType>(Enum.GetValues<IcType>());
        SheafActions = new ObservableCollection<SheafAction>(Enum.GetValues<SheafAction>());

        IsRevealed = settings.RevealSheafByDefault || settings.GmMode;
        GmMode = settings.GmMode;

        _session.SessionChanged += (_, _) => RefreshFromSession();
        _settings.SettingsChanged += (_, _) => RefreshFromSettings();
        RefreshFromSession();
    }

    public ObservableCollection<EditableSheafStep> EditableSteps { get; }
    public ObservableCollection<HostTemplate> HostTemplates { get; }
    public ObservableCollection<IcType> IcTypes { get; }
    public ObservableCollection<SheafAction> SheafActions { get; }

    [ObservableProperty] private bool _isRevealed;
    [ObservableProperty] private bool _gmMode;
    [ObservableProperty] private string? _hostLabel;
    [ObservableProperty] private HostTemplate? _selectedTemplate;

    [ObservableProperty] private int _newStepTally = 5;
    [ObservableProperty] private SheafAction _newStepAction = SheafAction.LaunchIc;
    [ObservableProperty] private IcType _newStepIcType = IcType.Probe;
    [ObservableProperty] private int _newStepIcRating = 4;

    [ObservableProperty] private IcType _injectIcType = IcType.Probe;
    [ObservableProperty] private int _injectIcRating = 4;
    [ObservableProperty] private int _tallyAdjustmentDelta;

    [RelayCommand]
    private void ImportTemplate()
    {
        if (SelectedTemplate is null) return;
        try { _session.ReplaceCurrentHostSheaf(SelectedTemplate.Host.Sheaf); }
        catch (InvalidOperationException) { /* no session */ }
    }

    [RelayCommand]
    private void AddStep()
    {
        EditableSteps.Add(new EditableSheafStep
        {
            TallyTrigger = NewStepTally,
            Action = NewStepAction,
            IcType = NewStepAction == SheafAction.LaunchIc ? NewStepIcType : null,
            IcRating = NewStepAction == SheafAction.LaunchIc ? NewStepIcRating : null,
        });
    }

    [RelayCommand]
    private void RemoveStep(EditableSheafStep step) => EditableSteps.Remove(step);

    [RelayCommand]
    private void ApplyEdits()
    {
        var newSheaf = new SecuritySheaf
        {
            Steps = EditableSteps.OrderBy(s => s.TallyTrigger).Select(s => new SheafStep
            {
                TallyTrigger = s.TallyTrigger,
                Action = s.Action,
                IcType = s.Action == SheafAction.LaunchIc ? s.IcType : null,
                IcRating = s.Action == SheafAction.LaunchIc ? s.IcRating : null,
                Notes = s.Notes,
            }).ToList(),
        };
        try { _session.ReplaceCurrentHostSheaf(newSheaf); }
        catch (InvalidOperationException) { /* no session */ }
    }

    [RelayCommand]
    private void GenerateSheaf()
    {
        try
        {
            var host = _session.Session.CurrentHost;
            if (host is null) return;
            var sheaf = SecuritySheafGenerator.Generate(host, _random);
            _session.ReplaceCurrentHostSheaf(sheaf);
        }
        catch (InvalidOperationException) { /* no session */ }
    }

    [RelayCommand]
    private void InjectIc()
    {
        try { _session.InjectIc(InjectIcType, InjectIcRating); }
        catch (InvalidOperationException) { /* no session */ }
    }

    [RelayCommand]
    private void AdjustTally()
    {
        try { _session.AdjustTally(TallyAdjustmentDelta); }
        catch (InvalidOperationException) { /* no session */ }
    }

    private void RefreshFromSession()
    {
        try
        {
            EditableSteps.Clear();
            var host = _session.Session.CurrentHost;
            HostLabel = host?.Name ?? "No host.";
            if (host is null) return;
            foreach (var step in host.Sheaf.Steps.OrderBy(s => s.TallyTrigger))
            {
                EditableSteps.Add(EditableSheafStep.From(step));
            }
        }
        catch (InvalidOperationException)
        {
            HostLabel = "No session.";
        }
    }

    private void RefreshFromSettings()
    {
        GmMode = _settings.GmMode;
        if (_settings.GmMode) IsRevealed = true;
    }
}

public partial class EditableSheafStep : ViewModelBase
{
    [ObservableProperty] private int _tallyTrigger;
    [ObservableProperty] private SheafAction _action;
    [ObservableProperty] private IcType? _icType;
    [ObservableProperty] private int? _icRating;
    [ObservableProperty] private string? _notes;

    public static EditableSheafStep From(SheafStep step) => new()
    {
        TallyTrigger = step.TallyTrigger,
        Action = step.Action,
        IcType = step.IcType,
        IcRating = step.IcRating,
        Notes = step.Notes,
    };
}
