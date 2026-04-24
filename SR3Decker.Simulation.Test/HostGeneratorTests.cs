using SR3Decker.Data.Hosts;
using SR3Decker.Simulation.Dice;
using SR3Decker.Simulation.Hosts;

namespace SR3Decker.Simulation.Test;

public sealed class HostGeneratorTests
{
    [Fact]
    public void Generate_Blue_Host_Has_Rating_In_1_To_3()
    {
        var random = new SeededRandomProvider(1);
        var host = HostGenerator.Generate(SystemColor.Blue, random);

        Assert.InRange(host.SecurityRating, 1, 3);
        Assert.Equal(SystemColor.Blue, host.Color);
    }

    [Fact]
    public void Generate_Green_Host_Has_Rating_In_4_To_6()
    {
        var random = new SeededRandomProvider(2);
        var host = HostGenerator.Generate(SystemColor.Green, random);

        Assert.InRange(host.SecurityRating, 4, 6);
        Assert.Equal(SystemColor.Green, host.Color);
    }

    [Fact]
    public void Generate_Orange_Host_Has_Rating_In_7_To_9()
    {
        var random = new SeededRandomProvider(3);
        var host = HostGenerator.Generate(SystemColor.Orange, random);

        Assert.InRange(host.SecurityRating, 7, 9);
        Assert.Equal(SystemColor.Orange, host.Color);
    }

    [Fact]
    public void Generate_Red_Host_Has_Rating_In_10_To_12()
    {
        var random = new SeededRandomProvider(4);
        var host = HostGenerator.Generate(SystemColor.Red, random);

        Assert.InRange(host.SecurityRating, 10, 12);
        Assert.Equal(SystemColor.Red, host.Color);
    }

    [Fact]
    public void Generate_Has_All_Five_Subsystems()
    {
        var random = new SeededRandomProvider(5);
        var host = HostGenerator.Generate(SystemColor.Green, random);

        Assert.Equal(5, host.Subsystems.Count);
        Assert.Contains(host.Subsystems, s => s.Subsystem == Subsystem.Access);
        Assert.Contains(host.Subsystems, s => s.Subsystem == Subsystem.Control);
        Assert.Contains(host.Subsystems, s => s.Subsystem == Subsystem.Index);
        Assert.Contains(host.Subsystems, s => s.Subsystem == Subsystem.Files);
        Assert.Contains(host.Subsystems, s => s.Subsystem == Subsystem.Slave);
    }

    [Fact]
    public void Generate_Subsystems_Are_Close_To_Security_Rating()
    {
        var random = new SeededRandomProvider(6);
        var host = HostGenerator.Generate(SystemColor.Orange, random);

        foreach (var sub in host.Subsystems)
        {
            Assert.InRange(sub.Rating, Math.Max(1, host.SecurityRating - 2), host.SecurityRating + 2);
        }
    }

    [Fact]
    public void Generate_Includes_Sheaf_With_Steps()
    {
        var random = new SeededRandomProvider(7);
        var host = HostGenerator.Generate(SystemColor.Green, random);

        Assert.NotEmpty(host.Sheaf.Steps);
        Assert.Contains(host.Sheaf.Steps, s => s.Action == SheafAction.ShutdownHost);
    }

    [Theory]
    [InlineData(HostGenerator.Archetype.DataFortress, Subsystem.Files, 2)]
    [InlineData(HostGenerator.Archetype.SecurityHub, Subsystem.Control, 2)]
    [InlineData(HostGenerator.Archetype.ResearchNode, Subsystem.Index, 2)]
    public void Generate_Archetype_Biases_Subsystem(HostGenerator.Archetype archetype, Subsystem biasedSub, int expectedMinDelta)
    {
        var random = new SeededRandomProvider(8);
        var host = HostGenerator.Generate(SystemColor.Green, random, archetype);

        var sub = host.Subsystems.First(s => s.Subsystem == biasedSub);
        Assert.True(sub.Rating >= host.SecurityRating + expectedMinDelta - 2,
            $"{archetype} should bias {biasedSub} upward. Expected >= {host.SecurityRating + expectedMinDelta - 2}, got {sub.Rating}");
    }

    [Fact]
    public void Generate_Deterministic_With_Same_Seed()
    {
        var r1 = new SeededRandomProvider(99);
        var h1 = HostGenerator.Generate(SystemColor.Red, r1);

        var r2 = new SeededRandomProvider(99);
        var h2 = HostGenerator.Generate(SystemColor.Red, r2);

        Assert.Equal(h1.SecurityRating, h2.SecurityRating);
        Assert.Equal(h1.Name, h2.Name);
    }
}
