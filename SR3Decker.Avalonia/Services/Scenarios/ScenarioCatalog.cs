using SR3Decker.Data.Scenarios;
using SR3Decker.Database.Scenarios;

namespace SR3Decker.Avalonia.Services.Scenarios;

/// <summary>
/// Exposes bundled sample scenarios from the sidecar DB. Previously hardcoded in C#;
/// now loaded from the <c>scenarios</c> table so GMs can add presets without recompiling.
/// </summary>
public sealed class ScenarioCatalog
{
    public IReadOnlyList<MatrixScenario> All { get; }

    public ScenarioCatalog(ScenarioRepository repository)
    {
        All = repository.All;
    }
}
