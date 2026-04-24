using SR3Decker.Data.Ic;
using SR3Decker.Data.Programs;
using SR3Decker.Database.Decks;
using SR3Decker.Database.Ic;
using SR3Decker.Database.Programs;

namespace SR3Decker.Database.Test;

/// <summary>Verifies queries against the sr3gen shared DB return plausible canonical data.</summary>
public sealed class Sr3GenQueriesTests : IClassFixture<DatabaseFixture>
{
    private readonly DatabaseFixture _fixture;

    public Sr3GenQueriesTests(DatabaseFixture fixture) => _fixture = fixture;

    [Fact]
    public void Cyberdecks_Load_And_Include_FairlightExcalibur()
    {
        var repo = new CyberdeckRepository(_fixture.OptionsSnapshot);
        Assert.NotEmpty(repo.All);

        var fairlight = repo.GetByName("Fairlight Excalibur");
        Assert.NotNull(fairlight);
        Assert.Equal(12, fairlight!.Mpcp);
        Assert.True(fairlight.ActiveMemory >= 3000);
    }

    [Fact]
    public void Programs_Include_Analyze_AtMultipleRatings()
    {
        var repo = new ProgramRepository(_fixture.OptionsSnapshot);
        var analyze = repo.ByName("Analyze").ToList();

        Assert.NotEmpty(analyze);
        Assert.Contains(analyze, p => p.Rating == 1);
        Assert.Contains(analyze, p => p.Rating == 6);
        Assert.All(analyze, p => Assert.Equal(ProgramType.Operational, p.Type));
    }

    [Fact]
    public void Programs_Include_AtLeastOneOfEachType()
    {
        var repo = new ProgramRepository(_fixture.OptionsSnapshot);
        Assert.Contains(repo.All, p => p.Type == ProgramType.Operational);
        Assert.Contains(repo.All, p => p.Type == ProgramType.Special);
        Assert.Contains(repo.All, p => p.Type == ProgramType.Offensive);
        Assert.Contains(repo.All, p => p.Type == ProgramType.Defensive);
    }

    [Fact]
    public void Ic_Catalog_Includes_Killer_And_Probe()
    {
        var repo = new IcRepository(_fixture.OptionsSnapshot);
        Assert.NotEmpty(repo.All);

        Assert.Contains(repo.All, ic => ic.Type == IcType.Probe);
        Assert.Contains(repo.All, ic => ic.Type == IcType.Killer);
        Assert.Contains(repo.All, ic => ic.Class == IcClass.Black);
        Assert.Contains(repo.All, ic => ic.Class == IcClass.White);
    }
}
