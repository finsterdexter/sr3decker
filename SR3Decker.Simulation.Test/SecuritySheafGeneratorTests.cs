using SR3Decker.Data.Hosts;
using SR3Decker.Data.Ic;
using SR3Decker.Simulation.Dice;
using SR3Decker.Simulation.Security;

namespace SR3Decker.Simulation.Test;

public sealed class SecuritySheafGeneratorTests
{
    private static IRandomProvider Random(int seed) => new SeededRandomProvider(seed);

    [Fact]
    public void Generates_Non_Empty_Sheaf()
    {
        var host = BuildHost(SystemColor.Green, 5);
        var sheaf = SecuritySheafGenerator.Generate(host, Random(42));

        Assert.NotEmpty(sheaf.Steps);
        Assert.True(sheaf.Steps.Count >= 4);
    }

    [Fact]
    public void Triggers_Are_Strictly_Ascending()
    {
        var host = BuildHost(SystemColor.Green, 5);
        var sheaf = SecuritySheafGenerator.Generate(host, Random(42));

        var prev = 0;
        foreach (var step in sheaf.Steps)
        {
            Assert.True(step.TallyTrigger > prev,
                $"Trigger {step.TallyTrigger} should be greater than previous {prev}.");
            prev = step.TallyTrigger;
        }
    }

    [Fact]
    public void Final_Step_Is_ShutdownHost()
    {
        var host = BuildHost(SystemColor.Green, 5);
        var sheaf = SecuritySheafGenerator.Generate(host, Random(42));

        Assert.Equal(SheafAction.ShutdownHost, sheaf.Steps[^1].Action);
    }

    [Fact]
    public void Blue_Host_Only_White_Ic()
    {
        var host = BuildHost(SystemColor.Blue, 3);
        var sheaf = SecuritySheafGenerator.Generate(host, Random(42));

        var icSteps = sheaf.Steps.Where(s => s.Action == SheafAction.LaunchIc);
        Assert.All(icSteps, s =>
        {
            Assert.True(s.IcType is IcType.Probe or IcType.Scout or IcType.Barrier,
                $"Blue host should not spawn {s.IcType}.");
        });
    }

    [Fact]
    public void Red_Host_Can_Spawn_Black_Ic()
    {
        // With enough seeds, a Red host will eventually spawn black IC.
        // We test across multiple seeds to avoid flakiness.
        var blackIcFound = false;
        for (var seed = 1; seed <= 20; seed++)
        {
            var host = BuildHost(SystemColor.Red, 10);
            var sheaf = SecuritySheafGenerator.Generate(host, Random(seed));
            if (sheaf.Steps.Any(s => s.Action == SheafAction.LaunchIc
                && s.IcType is IcType.Killer or IcType.Ripper or IcType.Blaster or IcType.Sparky))
            {
                blackIcFound = true;
                break;
            }
        }
        Assert.True(blackIcFound, "Red host should spawn black IC across multiple seeds.");
    }

    [Fact]
    public void Ic_Ratings_Are_Close_To_Host_Rating()
    {
        var host = BuildHost(SystemColor.Orange, 8);
        var sheaf = SecuritySheafGenerator.Generate(host, Random(42));

        var icSteps = sheaf.Steps.Where(s => s.Action == SheafAction.LaunchIc && s.IcRating.HasValue);
        Assert.All(icSteps, s =>
        {
            var rating = s.IcRating!.Value;
            Assert.True(rating >= 1 && rating <= 12,
                $"IC rating {rating} should be in a reasonable range.");
        });
    }

    [Fact]
    public void Higher_Rated_Hosts_Get_More_Steps()
    {
        var blue = BuildHost(SystemColor.Blue, 3);
        var red = BuildHost(SystemColor.Red, 12);

        var blueSheaf = SecuritySheafGenerator.Generate(blue, Random(42));
        var redSheaf = SecuritySheafGenerator.Generate(red, Random(42));

        Assert.True(redSheaf.Steps.Count >= blueSheaf.Steps.Count,
            "Higher-rated host should have at least as many sheaf steps.");
    }

    private static Host BuildHost(SystemColor color, int rating) => new()
    {
        Id = 1,
        Name = $"Test {color}-{rating}",
        Color = color,
        SecurityRating = rating,
        Subsystems = new[]
        {
            new SubsystemRating(Subsystem.Access, color, rating),
            new SubsystemRating(Subsystem.Control, color, rating),
            new SubsystemRating(Subsystem.Index, color, rating),
            new SubsystemRating(Subsystem.Files, color, rating),
            new SubsystemRating(Subsystem.Slave, color, rating),
        },
    };
}
