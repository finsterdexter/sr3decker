using SR3Decker.Data.Grids;
using SR3Decker.Data.Hosts;
using SR3Decker.Database.Hosts;

namespace SR3Decker.Avalonia.Services.Scenarios;

/// <summary>
/// Builds the bundled sample scenarios the Connect tab offers as a quick-start. One scenario
/// per <see cref="HostTemplate"/>, with matching jackpoint + entry-LTG presets picked from the
/// target host's colour band.
/// </summary>
public sealed class ScenarioCatalog
{
    public IReadOnlyList<MatrixScenario> All { get; }

    public ScenarioCatalog(HostTemplateRepository hosts)
    {
        All = hosts.All.Select(Build).ToList();
    }

    private static MatrixScenario Build(HostTemplate template) => template.Host.Color switch
    {
        SystemColor.Blue => new MatrixScenario
        {
            Name = $"Quick job: {template.Host.Name}",
            Description = $"Neighborhood-level decking job against {template.Host.Name}. Short run, low risk.",
            Host = template.Host,
            EntryLtgName = "Seattle LTG",
            EntryLtgColor = SystemColor.Green,
            EntryLtgRating = 4,
            DefaultJackpointName = "Public Terminal",
            DefaultJackpointType = JackpointType.Hardwired,
            DefaultJackpointValue = 3,
        },
        SystemColor.Green => new MatrixScenario
        {
            Name = $"Corporate run: {template.Host.Name}",
            Description = $"Mid-security corporate extraction — {template.Host.Name}. Traverse an RTG if you want a cleaner datatrail.",
            Host = template.Host,
            EntryLtgName = "Seattle LTG",
            EntryLtgColor = SystemColor.Green,
            EntryLtgRating = 5,
            DefaultJackpointName = "Private Hardline",
            DefaultJackpointType = JackpointType.Hardwired,
            DefaultJackpointValue = 5,
        },
        SystemColor.Orange => new MatrixScenario
        {
            Name = $"High-risk run: {template.Host.Name}",
            Description = $"Restricted research node — {template.Host.Name}. Bring Sleaze, Attack, and a spare Deception.",
            Host = template.Host,
            EntryLtgName = "Restricted LTG",
            EntryLtgColor = SystemColor.Orange,
            EntryLtgRating = 7,
            DefaultJackpointName = "Datajack (High-End)",
            DefaultJackpointType = JackpointType.Datajack,
            DefaultJackpointValue = 6,
        },
        SystemColor.Red => new MatrixScenario
        {
            Name = $"Black operation: {template.Host.Name}",
            Description = $"Military-grade node — {template.Host.Name}. Expect lethal Black IC on the sheaf.",
            Host = template.Host,
            EntryLtgName = "Restricted LTG",
            EntryLtgColor = SystemColor.Red,
            EntryLtgRating = 9,
            DefaultJackpointName = "Datajack (High-End)",
            DefaultJackpointType = JackpointType.Datajack,
            DefaultJackpointValue = 6,
        },
        _ => new MatrixScenario
        {
            Name = template.Host.Name,
            Description = template.Description ?? "Custom host scenario.",
            Host = template.Host,
            EntryLtgName = "Seattle LTG",
            EntryLtgColor = SystemColor.Green,
            EntryLtgRating = 4,
            DefaultJackpointName = "Datajack (Standard)",
            DefaultJackpointType = JackpointType.Datajack,
            DefaultJackpointValue = 4,
        },
    };
}
