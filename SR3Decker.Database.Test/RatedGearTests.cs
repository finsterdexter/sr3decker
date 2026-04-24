using SR3Decker.Database.Gear;

namespace SR3Decker.Database.Test;

public sealed class RatedGearTests : IClassFixture<DatabaseFixture>
{
    private readonly DatabaseFixture _fixture;

    public RatedGearTests(DatabaseFixture fixture) => _fixture = fixture;

    [Fact]
    public void All_Loads_Non_Empty_Catalog()
    {
        var repo = new RatedGearRepository(_fixture.OptionsSnapshot);

        Assert.NotEmpty(repo.All);
        Assert.All(repo.All, row => Assert.False(string.IsNullOrWhiteSpace(row.GearName)));
    }

    [Fact]
    public void Chemical_Seal_Variants_Present_With_All_Ratings()
    {
        // sr3gen seeds Chemical Seal Rating [1..6]; each has one gear_rated row.
        var repo = new RatedGearRepository(_fixture.OptionsSnapshot);
        var seals = repo.ByGearName("Chemical Seal").ToList();

        Assert.NotEmpty(seals);
        var ratingsSeen = seals.Select(s => s.Rating).Where(r => r is not null).ToHashSet();
        Assert.Contains("1", ratingsSeen);
        Assert.Contains("6", ratingsSeen);
    }

    [Fact]
    public void ByGearId_Returns_Only_Matching_Rows()
    {
        var repo = new RatedGearRepository(_fixture.OptionsSnapshot);
        var firstRow = repo.All.First();
        var matches = repo.ByGearId(firstRow.GearId).ToList();

        Assert.NotEmpty(matches);
        Assert.All(matches, r => Assert.Equal(firstRow.GearId, r.GearId));
    }
}
