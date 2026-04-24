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
        Assert.Equal(session.Decker.ComputerSkill, reloaded.Decker.ComputerSkill);
        Assert.Equal(session.Decker.Intelligence, reloaded.Decker.Intelligence);
        Assert.Equal(session.Decker.Reaction, reloaded.Decker.Reaction);
        Assert.Equal(session.Decker.HackingPoolMax, reloaded.Decker.HackingPoolMax);
        Assert.Equal(session.Decker.KarmaPoolMax, reloaded.Decker.KarmaPoolMax);
        Assert.Equal(session.Decker.CombatPoolMax, reloaded.Decker.CombatPoolMax);

        // Cyberdeck stats
        Assert.Equal(session.Decker.Cyberdeck.Name, reloaded.Decker.Cyberdeck.Name);
        Assert.Equal(session.Decker.Cyberdeck.Mpcp, reloaded.Decker.Cyberdeck.Mpcp);
        Assert.Equal(session.Decker.Cyberdeck.Hardening, reloaded.Decker.Cyberdeck.Hardening);
        Assert.Equal(session.Decker.Cyberdeck.ActiveMemory, reloaded.Decker.Cyberdeck.ActiveMemory);
        Assert.Equal(session.Decker.Cyberdeck.StorageMemory, reloaded.Decker.Cyberdeck.StorageMemory);
        Assert.Equal(session.Decker.Cyberdeck.IoSpeed, reloaded.Decker.Cyberdeck.IoSpeed);
        Assert.Equal(session.Decker.Cyberdeck.ResponseIncrease, reloaded.Decker.Cyberdeck.ResponseIncrease);
        Assert.Equal(session.Decker.Cyberdeck.IccmBiofeedbackFilter, reloaded.Decker.Cyberdeck.IccmBiofeedbackFilter);
        Assert.Equal(session.Decker.Cyberdeck.PersonaBod, reloaded.Decker.Cyberdeck.PersonaBod);
        Assert.Equal(session.Decker.Cyberdeck.PersonaEvasion, reloaded.Decker.Cyberdeck.PersonaEvasion);
        Assert.Equal(session.Decker.Cyberdeck.PersonaMasking, reloaded.Decker.Cyberdeck.PersonaMasking);
        Assert.Equal(session.Decker.Cyberdeck.PersonaSensor, reloaded.Decker.Cyberdeck.PersonaSensor);

        // Loaded programs
        Assert.Equal(session.Decker.LoadedPrograms.Count, reloaded.Decker.LoadedPrograms.Count);
        for (var i = 0; i < session.Decker.LoadedPrograms.Count; i++)
        {
            var original = session.Decker.LoadedPrograms[i];
            var restored = reloaded.Decker.LoadedPrograms[i];
            Assert.Equal(original.Name, restored.Name);
            Assert.Equal(original.Rating, restored.Rating);
            Assert.Equal(original.Type, restored.Type);
            Assert.Equal(original.SizeMp, restored.SizeMp);
        }

        Assert.Equal(session.DetectionFactor, reloaded.DetectionFactor);
        Assert.Equal(session.RealWorldTraceProgress, reloaded.RealWorldTraceProgress);
        Assert.Equal(session.CurrentHost?.Id, reloaded.CurrentHost?.Id);
        Assert.Equal(4, reloaded.HostTallies[session.CurrentHost!.Id]);
        Assert.Single(reloaded.ActiveIc);
        Assert.Equal(IcType.Probe, reloaded.ActiveIc[0].Definition.Type);
    }
}
