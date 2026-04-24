using SR3Decker.Database.Decks;

namespace SR3Decker.Database.Test;

/// <summary>Sanity tests for the Cyberdeck-system-additions read path.</summary>
public sealed class CyberdeckAdditionsTests : IClassFixture<DatabaseFixture>
{
    private readonly DatabaseFixture _fixture;

    public CyberdeckAdditionsTests(DatabaseFixture fixture) => _fixture = fixture;

    [Fact]
    public void All_Loads_A_Non_Empty_Catalog()
    {
        var repo = new CyberdeckAdditionRepository(_fixture.OptionsSnapshot);

        Assert.NotEmpty(repo.All);
        Assert.All(repo.All, add =>
        {
            Assert.False(string.IsNullOrWhiteSpace(add.Name));
            Assert.StartsWith("Cyberdeck system additions", add.CategoryTree);
        });
    }

    [Fact]
    public void Category_Partitioning_Includes_Known_Groups()
    {
        var repo = new CyberdeckAdditionRepository(_fixture.OptionsSnapshot);
        var categories = repo.DistinctCategories().ToList();

        Assert.Contains("Off-line Storage", categories);
        Assert.Contains("Credistick Readers", categories);
        Assert.Contains("Transceiver", categories);
    }

    [Fact]
    public void Known_Upgrade_Row_Is_Present()
    {
        var repo = new CyberdeckAdditionRepository(_fixture.OptionsSnapshot);

        // "Active Memory 100 Mp" lives under the Cyberterminal Upgrade Components > Active Memory branch.
        Assert.Contains(repo.All, a =>
            a.Name.Contains("Active Memory", StringComparison.OrdinalIgnoreCase)
            && a.Cost > 0);
    }

    [Fact]
    public void Category_Lookup_Returns_Only_Matching_Rows()
    {
        var repo = new CyberdeckAdditionRepository(_fixture.OptionsSnapshot);
        var storage = repo.ByCategory("Off-line Storage").ToList();

        Assert.NotEmpty(storage);
        Assert.All(storage, a => Assert.Equal("Off-line Storage", a.Category));
    }
}
