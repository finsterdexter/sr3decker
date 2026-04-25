using SR3Decker.Data.Decker;
using SR3Decker.Data.Deck;
using SR3Decker.Data.Programs;
using SR3Decker.Simulation.Tests;

namespace SR3Decker.Simulation.Test;

public sealed class DetectionFactorTests
{
    private static Decker BuildDecker(int masking = 6) => new()
    {
        Name = "Test",
        ComputerSkill = 5,
        Intelligence = 5,
        Reaction = 5,
        Willpower = 5,
        Cyberdeck = new Cyberdeck
        {
            Name = "Test Deck",
            Mpcp = 6,
            PersonaMasking = masking,
            PersonaBod = 5, PersonaEvasion = 5, PersonaSensor = 5,
        },
    };

    private static Program Utility(string name, int rating) => new()
    {
        Name = name, Type = ProgramType.Special, Rating = rating, SizeMp = 10,
    };

    [Fact]
    public void Base_Df_Is_Masking_Divided_By_Two()
    {
        var decker = BuildDecker(masking: 6);
        var df = DetectionFactor.Compute(decker, Array.Empty<Program>());
        Assert.Equal(3, df); // 6 / 2
    }

    [Fact]
    public void Sleaze_Adds_To_Base()
    {
        var decker = BuildDecker(masking: 6);
        var df = DetectionFactor.Compute(decker, new[] { Utility("Sleaze", 4) });
        Assert.Equal(5, df); // (6 + 4) / 2
    }

    [Fact]
    public void Cloak_Adds_Half_Rating()
    {
        var decker = BuildDecker(masking: 6);
        var df = DetectionFactor.Compute(decker, new[] { Utility("Sleaze", 4), Utility("Cloak", 4) });
        Assert.Equal(7, df); // (6+4)/2 + 4/2 = 5 + 2
    }

    [Fact]
    public void Camo_Adds_Half_Rating()
    {
        var decker = BuildDecker(masking: 6);
        var df = DetectionFactor.Compute(decker, new[] { Utility("Sleaze", 4), Utility("Camo", 4) });
        Assert.Equal(7, df); // (6+4)/2 + 4/2 = 5 + 2
    }

    [Fact]
    public void Decoy_Adds_Half_Rating()
    {
        var decker = BuildDecker(masking: 6);
        var df = DetectionFactor.Compute(decker, new[] { Utility("Sleaze", 4), Utility("Decoy", 4) });
        Assert.Equal(7, df); // (6+4)/2 + 4/2 = 5 + 2
    }

    [Fact]
    public void All_Masking_Utilities_Stack()
    {
        var decker = BuildDecker(masking: 6);
        var df = DetectionFactor.Compute(decker, new[]
        {
            Utility("Sleaze", 4),
            Utility("Cloak", 4),
            Utility("Camo", 4),
            Utility("Decoy", 4),
        });
        Assert.Equal(11, df); // (6+4)/2 + 2+2+2 = 5 + 6
    }

    [Fact]
    public void Floors_At_Two()
    {
        var decker = BuildDecker(masking: 1);
        var df = DetectionFactor.Compute(decker, Array.Empty<Program>());
        Assert.Equal(2, df); // 1/2 = 0, floored to 2
    }
}
