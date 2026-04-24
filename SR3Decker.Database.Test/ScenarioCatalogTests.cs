using SR3Decker.Data.Scenarios;
using SR3Decker.Avalonia.Services.Scenarios;
using SR3Decker.Data.Hosts;
using SR3Decker.Database.Connection;
using SR3Decker.Database.Hosts;
using SR3Decker.Database.Scenarios;

namespace SR3Decker.Database.Test;

public sealed class ScenarioCatalogTests : IClassFixture<DatabaseFixture>
{
    private readonly DatabaseFixture _fixture;

    public ScenarioCatalogTests(DatabaseFixture fixture) => _fixture = fixture;

    private ScenarioCatalog BuildCatalog()
    {
        var initializer = new SidecarDatabaseInitializer(_fixture.OptionsSnapshot);
        var hosts = new HostTemplateRepository(_fixture.OptionsSnapshot, initializer);
        var scenarios = new ScenarioRepository(_fixture.OptionsSnapshot, initializer, hosts);
        return new ScenarioCatalog(scenarios);
    }

    private ScenarioRepository BuildScenarios()
    {
        var initializer = new SidecarDatabaseInitializer(_fixture.OptionsSnapshot);
        var hosts = new HostTemplateRepository(_fixture.OptionsSnapshot, initializer);
        return new ScenarioRepository(_fixture.OptionsSnapshot, initializer, hosts);
    }

    [Fact]
    public void All_Has_One_Scenario_Per_HostTemplate()
    {
        var scenarios = BuildScenarios();
        var catalog = new ScenarioCatalog(scenarios);

        Assert.Equal(scenarios.All.Count, catalog.All.Count);
        Assert.NotEmpty(catalog.All);
    }

    [Fact]
    public void Every_Scenario_Has_Required_Preset_Shape()
    {
        var catalog = BuildCatalog();

        Assert.All(catalog.All, s =>
        {
            Assert.False(string.IsNullOrWhiteSpace(s.Name));
            Assert.False(string.IsNullOrWhiteSpace(s.Description));
            Assert.NotNull(s.Host);
            Assert.False(string.IsNullOrWhiteSpace(s.EntryLtgName));
            Assert.InRange(s.EntryLtgRating, 1, 15);
            Assert.False(string.IsNullOrWhiteSpace(s.DefaultJackpointName));
            Assert.InRange(s.DefaultJackpointValue, 1, 10);
        });
    }

    [Fact]
    public void Red_Hosts_Get_Black_Operation_Preset()
    {
        var catalog = BuildCatalog();
        var reds = catalog.All.Where(s => s.Host.Color == SystemColor.Red).ToList();

        if (reds.Count == 0) return;

        Assert.All(reds, s =>
        {
            Assert.StartsWith("Black operation", s.Name);
            Assert.Equal(SystemColor.Red, s.EntryLtgColor);
            Assert.True(s.EntryLtgRating >= 8);
        });
    }

    [Fact]
    public void Blue_Hosts_Get_Quick_Job_Preset()
    {
        var catalog = BuildCatalog();
        var blues = catalog.All.Where(s => s.Host.Color == SystemColor.Blue).ToList();

        if (blues.Count == 0) return;

        Assert.All(blues, s =>
        {
            Assert.StartsWith("Quick job", s.Name);
            Assert.Equal(SystemColor.Green, s.EntryLtgColor);
        });
    }
}
