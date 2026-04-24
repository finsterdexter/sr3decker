using System.Text.Json;

namespace SR3Decker.Avalonia.Services.UserSettings;

/// <summary>
/// Persists user settings to <c>~/.config/sr3decker/settings.json</c> (or the platform equivalent).
/// The fields themselves are small enough that we load synchronously on first access.
/// </summary>
public sealed class UserSettingsService : IUserSettingsService
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    private readonly string _path;
    private SettingsDto _dto = new();

    public UserSettingsService()
    {
        var configDir = Environment.GetFolderPath(
            Environment.SpecialFolder.ApplicationData,
            Environment.SpecialFolderOption.Create);
        var appDir = Path.Combine(configDir, "sr3decker");
        Directory.CreateDirectory(appDir);
        _path = Path.Combine(appDir, "settings.json");
    }

    public bool GmMode
    {
        get => _dto.GmMode;
        set { if (_dto.GmMode != value) { _dto.GmMode = value; Raise(); } }
    }

    public bool RevealSheafByDefault
    {
        get => _dto.RevealSheafByDefault;
        set { if (_dto.RevealSheafByDefault != value) { _dto.RevealSheafByDefault = value; Raise(); } }
    }

    public bool ShowRulebookHyperlinks
    {
        get => _dto.ShowRulebookHyperlinks;
        set { if (_dto.ShowRulebookHyperlinks != value) { _dto.ShowRulebookHyperlinks = value; Raise(); } }
    }

    public event EventHandler? SettingsChanged;

    public async Task LoadAsync(CancellationToken ct = default)
    {
        if (!File.Exists(_path)) return;
        await using var stream = File.OpenRead(_path);
        var loaded = await JsonSerializer.DeserializeAsync<SettingsDto>(stream, JsonOptions, ct);
        if (loaded is not null)
        {
            _dto = loaded;
            Raise();
        }
    }

    public async Task SaveAsync(CancellationToken ct = default)
    {
        await using var stream = File.Create(_path);
        await JsonSerializer.SerializeAsync(stream, _dto, JsonOptions, ct);
    }

    private void Raise() => SettingsChanged?.Invoke(this, EventArgs.Empty);

    private sealed class SettingsDto
    {
        public bool GmMode { get; set; }
        public bool RevealSheafByDefault { get; set; }
        public bool ShowRulebookHyperlinks { get; set; }
    }
}
