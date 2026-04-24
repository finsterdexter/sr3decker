using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SR3Decker.Avalonia.Services.Dialogs;
using SR3Decker.Avalonia.Services.SessionPersistence;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Session;
using SR3Decker.Simulation.Tests;

namespace SR3Decker.Avalonia.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly IMatrixSessionService _session;
    private readonly IMatrixFileService _fileService;
    private readonly IDialogService _dialogs;

    public MainWindowViewModel(
        MatrixShellViewModel shell,
        IMatrixSessionService session,
        IMatrixFileService fileService,
        IDialogService dialogs)
    {
        Shell = shell;
        _session = session;
        _fileService = fileService;
        _dialogs = dialogs;
    }

    [ObservableProperty]
    private string _title = "SR3Decker — Shadowrun 3rd Edition Matrix Simulator";

    public MatrixShellViewModel Shell { get; }

    [RelayCommand]
    private void NewSession()
    {
        try { _session.LogOff(); } catch (InvalidOperationException) { /* no session yet */ }
    }

    [RelayCommand]
    private async Task SaveSessionAsync()
    {
        var path = _fileService.CurrentFilePath
            ?? await _dialogs.PickSaveFileAsync("Save Matrix Session", "session.sr3matrix", ".sr3matrix");
        if (path is null) return;
        var session = GetSessionToSave();
        if (session is null)
        {
            await _dialogs.ShowMessageAsync("Save", "Nothing to save — finish the Decker tab first.");
            return;
        }
        await _fileService.SaveAsync(path, session);
    }

    [RelayCommand]
    private async Task SaveSessionAsAsync()
    {
        var path = await _dialogs.PickSaveFileAsync("Save Matrix Session As...", "session.sr3matrix", ".sr3matrix");
        if (path is null) return;
        var session = GetSessionToSave();
        if (session is null)
        {
            await _dialogs.ShowMessageAsync("Save", "Nothing to save — finish the Decker tab first.");
            return;
        }
        await _fileService.SaveAsync(path, session);
    }

    /// <summary>
    /// Returns the active session if one exists, otherwise builds a minimal session
    /// from the current Decker tab configuration so decker loadouts can be saved
    /// before jacking in.
    /// </summary>
    private MatrixSession? GetSessionToSave()
    {
        if (_session.IsActive) return _session.Session;

        var decker = Shell.DeckerVm.BuildDecker();
        if (decker is null) return null;

        return new MatrixSession
        {
            Decker = decker,
            HackingPoolRemaining = decker.HackingPoolMax,
            CombatPoolRemaining = decker.CombatPoolMax,
            KarmaPoolRemaining = decker.KarmaPoolMax,
            DetectionFactor = DetectionFactor.Compute(decker, decker.LoadedPrograms),
        };
    }

    [RelayCommand]
    private async Task LoadSessionAsync()
    {
        var path = await _dialogs.PickOpenFileAsync("Load Matrix Session", ".sr3matrix");
        if (path is null) return;
        var snapshot = await _fileService.LoadAsync(path);
        if (snapshot is null)
        {
            await _dialogs.ShowMessageAsync("Load", "Session file is empty or malformed.");
            return;
        }
        _session.RestoreSession(snapshot.Session);

        // If the saved session had no active path (decker-config-only save),
        // populate the Decker tab so the player can tweak before jacking in.
        if (snapshot.Session.Path.Count == 0)
        {
            Shell.DeckerVm.LoadFromDecker(snapshot.Session.Decker);
        }

        await _dialogs.ShowMessageAsync("Load", "Session restored from file.");
    }

    [RelayCommand]
    private Task OpenOptionsAsync() => _dialogs.ShowOptionsAsync();
}
