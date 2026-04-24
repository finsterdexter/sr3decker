using System.Text.Json;
using SR3Decker.Data.Grids;
using SR3Decker.Data.Hosts;
using SR3Decker.Data.Ic;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Session;

namespace SR3Decker.Simulation.Test;

public sealed class MatrixSessionJsonRoundTripTests
{
    [Fact]
    public void MatrixSession_RoundTrips_Through_SourceGen_Context()
    {
        var session = TestFixtures.BuildSession(TestFixtures.BuildHost(SystemColor.Orange, 8));
        Security.SecurityTally.Increase(session, session.CurrentHost!.Id, 4);
        session.ActiveIc.Add(TestFixtures.BuildIc(IcType.Probe, 4));
        session.Log.Add(new LogEntry
        {
            Timestamp = DateTimeOffset.UtcNow,
            Level = LogLevel.Info,
            Message = "Round-trip seed",
        });
        session.DetectionFactor = 6;
        session.RealWorldTraceProgress = 2;

        var json = JsonSerializer.Serialize(session, typeof(MatrixSession),
            MatrixSessionJsonContext.Default);
        Assert.False(string.IsNullOrWhiteSpace(json));

        var reloaded = (MatrixSession?)JsonSerializer.Deserialize(json, typeof(MatrixSession),
            MatrixSessionJsonContext.Default);

        Assert.NotNull(reloaded);

        var originalPathKinds = session.Path.Select(p => p.GetType().Name).ToList();
        var reloadedPathKinds = reloaded!.Path.Select(p => p?.GetType()?.Name ?? "NULL").ToList();
        Assert.Equal(originalPathKinds, reloadedPathKinds);

        Assert.Equal(session.Decker.Name, reloaded.Decker.Name);
        Assert.Equal(session.DetectionFactor, reloaded.DetectionFactor);
        Assert.Equal(session.RealWorldTraceProgress, reloaded.RealWorldTraceProgress);
        Assert.Equal(session.CurrentHost?.Id, reloaded.CurrentHost?.Id);
        Assert.Equal(4, reloaded.HostTallies[session.CurrentHost!.Id]);
        Assert.Single(reloaded.ActiveIc);
        Assert.Equal(IcType.Probe, reloaded.ActiveIc[0].Definition.Type);
    }
}
