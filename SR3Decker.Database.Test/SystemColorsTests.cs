using SR3Decker.Data.Hosts;
using SR3Decker.Database.Connection;
using SR3Decker.Database.Hosts;

namespace SR3Decker.Database.Test;

public sealed class SystemColorsTests : IClassFixture<DatabaseFixture>
{
    private readonly DatabaseFixture _fixture;

    public SystemColorsTests(DatabaseFixture fixture) => _fixture = fixture;

    [Fact]
    public void SystemColors_Cover_All_Canonical_Bands()
    {
        var initializer = new SidecarDatabaseInitializer(_fixture.OptionsSnapshot);
        var repo = new SystemColorRepository(_fixture.OptionsSnapshot, initializer);

        Assert.Contains(repo.All, b => b.Color == SystemColor.Blue);
        Assert.Contains(repo.All, b => b.Color == SystemColor.Green);
        Assert.Contains(repo.All, b => b.Color == SystemColor.Orange);
        Assert.Contains(repo.All, b => b.Color == SystemColor.Red);
    }

    [Theory]
    [InlineData(1, SystemColor.Blue)]
    [InlineData(3, SystemColor.Blue)]
    [InlineData(4, SystemColor.Green)]
    [InlineData(6, SystemColor.Green)]
    [InlineData(7, SystemColor.Orange)]
    [InlineData(9, SystemColor.Orange)]
    [InlineData(10, SystemColor.Red)]
    [InlineData(12, SystemColor.Red)]
    public void ClassifyRating_Returns_Expected_Color(int rating, SystemColor expected)
    {
        var initializer = new SidecarDatabaseInitializer(_fixture.OptionsSnapshot);
        var repo = new SystemColorRepository(_fixture.OptionsSnapshot, initializer);

        Assert.Equal(expected, repo.ClassifyRating(rating));
    }
}
