using SR3Decker.Avalonia.ViewModels.Dialogs;

namespace SR3Decker.Avalonia.Services.Dialogs;

/// <summary>Abstraction for modal dialogs and file pickers — lets VMs trigger UI without holding Window refs.</summary>
public interface IDialogService
{
    Task<string?> PickOpenFileAsync(string title, string extension);
    Task<string?> PickSaveFileAsync(string title, string suggestedFileName, string extension);
    Task ShowOptionsAsync();
    Task<DiceRollOutcome?> ShowDiceRollAsync(DiceRollRequest request);
    Task ShowMessageAsync(string title, string message);
    Task<bool> ConfirmAsync(string title, string message);
}
