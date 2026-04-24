namespace SR3Decker.Avalonia.Services.UserSettings;

/// <summary>App-wide user preferences, persisted between sessions in a JSON file under the user profile.</summary>
public interface IUserSettingsService
{
    bool GmMode { get; set; }
    bool RevealSheafByDefault { get; set; }
    bool ShowRulebookHyperlinks { get; set; }
    Task LoadAsync(CancellationToken ct = default);
    Task SaveAsync(CancellationToken ct = default);
    event EventHandler? SettingsChanged;
}
