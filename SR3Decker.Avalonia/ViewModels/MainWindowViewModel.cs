using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SR3Decker.Avalonia.Services.Dialogs;
using SR3Decker.Avalonia.Services.SessionPersistence;
using SR3Decker.Simulation.Session;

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
        try
        {
            var path = _fileService.CurrentFilePath
                ?? await _dialogs.PickSaveFileAsync("Save Matrix Session", "session.sr3matrix", ".sr3matrix");
            if (path is null) return;
            await _fileService.SaveAsync(path, _session.Session);
        }
        catch (InvalidOperationException)
        {
            await _dialogs.ShowMessageAsync("Save", "No active session to save.");
        }
    }

    [RelayCommand]
    private async Task SaveSessionAsAsync()
    {
        try
        {
            var path = await _dialogs.PickSaveFileAsync("Save Matrix Session As...", "session.sr3matrix", ".sr3matrix");
            if (path is null) return;
            await _fileService.SaveAsync(path, _session.Session);
        }
        catch (InvalidOperationException)
        {
            await _dialogs.ShowMessageAsync("Save", "No active session to save.");
        }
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
        await _dialogs.ShowMessageAsync("Load", "Session restored from file.");
    }

    [RelayCommand]
    private Task OpenOptionsAsync() => _dialogs.ShowOptionsAsync();
}
