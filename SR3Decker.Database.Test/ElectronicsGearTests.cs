using SR3Decker.Database.Gear;

namespace SR3Decker.Database.Test;

public sealed class ElectronicsGearTests : IClassFixture<DatabaseFixture>
{
    private readonly DatabaseFixture _fixture;

    public ElectronicsGearTests(DatabaseFixture fixture) => _fixture = fixture;

    [Fact]
    public void All_Loads_Non_Empty_Catalog()
    {
        var repo = new ElectronicsGearRepository(_fixture.OptionsSnapshot);

        Assert.NotEmpty(repo.All);
        Assert.All(repo.All, row => Assert.False(string.IsNullOrWhiteSpace(row.GearName)));
    }

    [Fact]
    public void Distinct_Types_Include_Known_Electronics_Categories()
    {
        var repo = new ElectronicsGearRepository(_fixture.OptionsSnapshot);
        var types = repo.DistinctTypes().ToList();

        // sr3gen electronics types cover skillsoft families + signal utilities.
        Assert.Contains(types, t => t.Equals("Active", StringComparison.OrdinalIgnoreCase));
        Assert.Contains(types, t => t.Equals("Know", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void ByType_Filters_To_Matching_Rows()
    {
        var repo = new ElectronicsGearRepository(_fixture.OptionsSnapshot);
        var activeSofts = repo.ByType("Active").ToList();

        Assert.NotEmpty(activeSofts);
        Assert.All(activeSofts, e => Assert.Equal("Active", e.Type, ignoreCase: true));
    }

    [Fact]
    public void ByGearId_Returns_Only_Matching_Rows()
    {
        var repo = new ElectronicsGearRepository(_fixture.OptionsSnapshot);
        var first = repo.All.First();
        var matches = repo.ByGearId(first.GearId).ToList();

        Assert.NotEmpty(matches);
        Assert.All(matches, e => Assert.Equal(first.GearId, e.GearId));
    }
}
