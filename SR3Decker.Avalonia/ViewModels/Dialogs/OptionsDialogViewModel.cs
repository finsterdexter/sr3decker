using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SR3Decker.Avalonia.Services.UserSettings;

namespace SR3Decker.Avalonia.ViewModels.Dialogs;

/// <summary>Tools → Options. Toggles GM mode + sheaf reveal default and persists to disk.</summary>
public partial class OptionsDialogViewModel : ViewModelBase
{
    private readonly IUserSettingsService _settings;

    public OptionsDialogViewModel(IUserSettingsService settings)
    {
        _settings = settings;
        GmMode = _settings.GmMode;
        RevealSheafByDefault = _settings.RevealSheafByDefault;
        ShowRulebookHyperlinks = _settings.ShowRulebookHyperlinks;
    }

    [ObservableProperty] private bool _gmMode;
    [ObservableProperty] private bool _revealSheafByDefault;
    [ObservableProperty] private bool _showRulebookHyperlinks;

    public event EventHandler? Closed;

    [RelayCommand]
    private async Task SaveAsync()
    {
        _settings.GmMode = GmMode;
        _settings.RevealSheafByDefault = RevealSheafByDefault;
        _settings.ShowRulebookHyperlinks = ShowRulebookHyperlinks;
        await _settings.SaveAsync();
        Closed?.Invoke(this, EventArgs.Empty);
    }

    [RelayCommand]
    private void Cancel() => Closed?.Invoke(this, EventArgs.Empty);
}
