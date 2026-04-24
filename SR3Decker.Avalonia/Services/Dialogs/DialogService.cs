using Avalonia.Controls;
using Avalonia.Platform.Storage;
using SR3Decker.Avalonia.Services.UserSettings;
using SR3Decker.Avalonia.ViewModels.Dialogs;
using SR3Decker.Avalonia.Views.Dialogs;
using SR3Decker.Simulation.Dice;

namespace SR3Decker.Avalonia.Services.Dialogs;

/// <summary>
/// Avalonia-hosted dialog service. The app grabs a reference to the main window after
/// it's created and hands it to this service so modal dialogs / file pickers have a parent.
/// </summary>
public sealed class DialogService : IDialogService
{
    private readonly IUserSettingsService _settings;
    private readonly DiceRoller _dice;
    private Window? _owner;

    public DialogService(IUserSettingsService settings, DiceRoller dice)
    {
        _settings = settings;
        _dice = dice;
    }

    public void SetOwner(Window owner) => _owner = owner;

    public async Task<string?> PickOpenFileAsync(string title, string extension)
    {
        if (_owner is null) return null;
        var files = await _owner.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = title,
            AllowMultiple = false,
            FileTypeFilter = new[]
            {
                new FilePickerFileType(extension.TrimStart('.').ToUpperInvariant())
                {
                    Patterns = new[] { "*." + extension.TrimStart('.') },
                },
            },
        });
        return files.FirstOrDefault()?.TryGetLocalPath();
    }

    public async Task<string?> PickSaveFileAsync(string title, string suggestedFileName, string extension)
    {
        if (_owner is null) return null;
        var file = await _owner.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = title,
            SuggestedFileName = suggestedFileName,
            DefaultExtension = extension.TrimStart('.'),
        });
        return file?.TryGetLocalPath();
    }

    public async Task ShowOptionsAsync()
    {
        if (_owner is null) return;
        var vm = new OptionsDialogViewModel(_settings);
        var dialog = new OptionsDialog(vm);
        await dialog.ShowDialog(_owner);
    }

    public async Task<DiceRollOutcome?> ShowDiceRollAsync(DiceRollRequest request)
    {
        if (_owner is null) return null;
        var vm = new DiceRollDialogViewModel(request, _dice);
        var dialog = new DiceRollDialog(vm);
        await dialog.ShowDialog(_owner);
        return vm.Outcome;
    }

    public async Task ShowMessageAsync(string title, string message)
    {
        if (_owner is null) return;

        var dialog = new Window
        {
            Title = title,
            Width = 360,
            Height = 160,
            CanResize = false,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Content = new TextBlock
            {
                Text = message,
                Margin = new global::Avalonia.Thickness(24),
                TextWrapping = global::Avalonia.Media.TextWrapping.Wrap,
            },
        };
        await dialog.ShowDialog(_owner);
    }

    public Task<bool> ConfirmAsync(string title, string message)
    {
        // Minimal impl: treat confirms as auto-accept for now; UI can swap in a real prompt later.
        _ = title; _ = message;
        return Task.FromResult(true);
    }
}
