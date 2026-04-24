using SR3Decker.Data.Frames;
using SR3Decker.Data.Worms;
using SR3Decker.Database.Frames;
using SR3Decker.Database.Worms;

namespace SR3Decker.Database.Test;

/// <summary>
/// Plan P2.7 / P2.8 — Frames and Worms queries. Verifies all three frame kinds and all six worm
/// kinds round-trip through the DB with positive ratings and non-zero sizes.
/// </summary>
public sealed class FramesAndWormsTests : IClassFixture<DatabaseFixture>
{
    private readonly DatabaseFixture _fixture;

    public FramesAndWormsTests(DatabaseFixture fixture) => _fixture = fixture;

    [Fact]
    public void Frames_Load_All_Three_Kinds()
    {
        var repo = new FrameRepository(_fixture.OptionsSnapshot);

        Assert.NotEmpty(repo.All);
        Assert.NotEmpty(repo.ByType(FrameType.DumbFrame));
        Assert.NotEmpty(repo.ByType(FrameType.SmartFrame));
        Assert.NotEmpty(repo.ByType(FrameType.Agent));
        Assert.All(repo.All, f =>
        {
            Assert.InRange(f.Rating, 1, 20);
            Assert.True(f.SizeMp > 0);
            Assert.False(string.IsNullOrWhiteSpace(f.DisplayName));
        });
    }

    [Theory]
    [InlineData(FrameType.DumbFrame, 4)]
    [InlineData(FrameType.SmartFrame, 5)]
    [InlineData(FrameType.Agent, 6)]
    public void Frames_Resolve_By_Type_And_Rating(FrameType type, int rating)
    {
        var repo = new FrameRepository(_fixture.OptionsSnapshot);

        var frame = repo.GetByTypeAndRating(type, rating);

        Assert.NotNull(frame);
        Assert.Equal(type, frame!.Type);
        Assert.Equal(rating, frame.Rating);
    }

    [Fact]
    public void Worms_Load_All_Six_Kinds()
    {
        var repo = new WormRepository(_fixture.OptionsSnapshot);

        Assert.NotEmpty(repo.All);
        foreach (var type in Enum.GetValues<WormType>())
        {
            Assert.NotEmpty(repo.ByType(type));
        }
        Assert.All(repo.All, w =>
        {
            Assert.InRange(w.Rating, 1, 20);
            Assert.True(w.SizeMp > 0);
            Assert.False(string.IsNullOrWhiteSpace(w.DisplayName));
        });
    }

    [Theory]
    [InlineData(WormType.Crashworm, 3)]
    [InlineData(WormType.Tapeworm, 4)]
    [InlineData(WormType.Deathworm, 6)]
    public void Worms_Resolve_By_Type_And_Rating(WormType type, int rating)
    {
        var repo = new WormRepository(_fixture.OptionsSnapshot);

        var worm = repo.GetByTypeAndRating(type, rating);

        Assert.NotNull(worm);
        Assert.Equal(type, worm!.Type);
        Assert.Equal(rating, worm.Rating);
    }
}
