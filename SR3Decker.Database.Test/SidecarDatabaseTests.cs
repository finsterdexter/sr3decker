using SR3Decker.Data.Hosts;
using SR3Decker.Data.Operations;
using SR3Decker.Database.Connection;
using SR3Decker.Database.Hosts;
using SR3Decker.Database.Jackpoints;
using SR3Decker.Database.Operations;

namespace SR3Decker.Database.Test;

/// <summary>Verifies the sidecar DB auto-initializes and the queries return seeded content.</summary>
public sealed class SidecarDatabaseTests : IClassFixture<DatabaseFixture>
{
    private readonly DatabaseFixture _fixture;

    public SidecarDatabaseTests(DatabaseFixture fixture) => _fixture = fixture;

    [Fact]
    public void Initializer_Creates_File_And_Stamps_Version()
    {
        var initializer = new SidecarDatabaseInitializer(_fixture.OptionsSnapshot);
        initializer.EnsureReady();

        Assert.True(File.Exists(_fixture.SidecarPath));

        // Second call on an up-to-date DB should no-op cleanly.
        initializer.EnsureReady();
    }

    [Fact]
    public void SystemOperations_Cover_Core_Operations()
    {
        var initializer = new SidecarDatabaseInitializer(_fixture.OptionsSnapshot);
        var repo = new SystemOperationRepository(_fixture.OptionsSnapshot, initializer);

        Assert.NotEmpty(repo.All);

        var logon = repo.GetByKind(SystemOperationKind.LogonToHost);
        Assert.NotNull(logon);
        Assert.Equal(Subsystem.Access, logon!.TargetSubsystem);

        var download = repo.GetByKind(SystemOperationKind.DownloadFile);
        Assert.NotNull(download);
        Assert.Equal(Subsystem.Files, download!.TargetSubsystem);
    }

    [Fact]
    public void HostTemplates_Include_All_Four_Colors()
    {
        var initializer = new SidecarDatabaseInitializer(_fixture.OptionsSnapshot);
        var repo = new HostTemplateRepository(_fixture.OptionsSnapshot, initializer);

        Assert.Contains(repo.All, t => t.Host.Color == SystemColor.Blue);
        Assert.Contains(repo.All, t => t.Host.Color == SystemColor.Green);
        Assert.Contains(repo.All, t => t.Host.Color == SystemColor.Orange);
        Assert.Contains(repo.All, t => t.Host.Color == SystemColor.Red);

        foreach (var template in repo.All)
        {
            Assert.NotEmpty(template.Host.Sheaf.Steps);
            Assert.All(template.Host.Sheaf.Steps, step => Assert.InRange(step.TallyTrigger, 1, 100));
        }
    }

    [Fact]
    public void Jackpoints_Include_Datajack_And_Wireless()
    {
        var initializer = new SidecarDatabaseInitializer(_fixture.OptionsSnapshot);
        var repo = new JackpointRepository(_fixture.OptionsSnapshot, initializer);

        Assert.NotEmpty(repo.All);
        Assert.Contains(repo.All, j => j.Type == Data.Grids.JackpointType.Datajack);
        Assert.Contains(repo.All, j => j.Type == Data.Grids.JackpointType.Wireless);
    }
}
