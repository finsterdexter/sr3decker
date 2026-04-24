using SR3Decker.Data.Deck;
using SR3Decker.Data.Programs;
using SR3Decker.Simulation.Sota;

namespace SR3Decker.Simulation.Test;

/// <summary>Plan P7.4 — SOTA decay per tick + upkeep nuyen computation.</summary>
public sealed class SotaDecayTests
{
    [Fact]
    public void DecayDeck_Drops_Every_Rating_By_One()
    {
        var deck = BuildDeck();

        var decayed = SotaDecay.DecayDeck(deck);

        Assert.Equal(deck.PersonaBod - 1, decayed.PersonaBod);
        Assert.Equal(deck.PersonaEvasion - 1, decayed.PersonaEvasion);
        Assert.Equal(deck.PersonaMasking - 1, decayed.PersonaMasking);
        Assert.Equal(deck.PersonaSensor - 1, decayed.PersonaSensor);
        Assert.Equal(deck.Hardening - 1, decayed.Hardening);
        Assert.Equal(deck.ResponseIncrease - 1, decayed.ResponseIncrease);
    }

    [Fact]
    public void DecayDeck_Floors_Persona_At_One()
    {
        var deck = BuildDeck() with
        {
            PersonaBod = 1, PersonaEvasion = 1, PersonaMasking = 1, PersonaSensor = 1,
            Hardening = 0, ResponseIncrease = 0,
        };

        var decayed = SotaDecay.DecayDeck(deck);

        Assert.Equal(1, decayed.PersonaBod);
        Assert.Equal(1, decayed.PersonaMasking);
        Assert.Equal(0, decayed.Hardening);
        Assert.Equal(0, decayed.ResponseIncrease);
    }

    [Fact]
    public void DecayProgram_Drops_Rating_By_One_But_Never_Below_One()
    {
        var p = new Program { Id = 0, Name = "Attack", Type = ProgramType.Offensive, Rating = 5, SizeMp = 50 };

        var decayed = SotaDecay.DecayProgram(p);
        Assert.Equal(4, decayed.Rating);

        for (var i = 0; i < 10; i++) decayed = SotaDecay.DecayProgram(decayed);
        Assert.Equal(1, decayed.Rating);
    }

    [Theory]
    [InlineData(4, 8_000)]
    [InlineData(6, 18_000)]
    [InlineData(8, 32_000)]
    public void DeckUpkeep_Scales_With_Mpcp_Squared(int mpcp, int expected)
    {
        var deck = BuildDeck() with { Mpcp = mpcp };

        Assert.Equal(expected, SotaDecay.DeckUpkeepNuyen(deck));
    }

    [Theory]
    [InlineData(3, 900)]
    [InlineData(5, 2_500)]
    [InlineData(7, 4_900)]
    public void ProgramUpkeep_Scales_With_Rating_Squared(int rating, int expected)
    {
        var p = new Program { Id = 0, Name = "Browse", Type = ProgramType.Operational, Rating = rating, SizeMp = rating * rating };

        Assert.Equal(expected, SotaDecay.ProgramUpkeepNuyen(p));
    }

    private static Cyberdeck BuildDeck() => new()
    {
        Name = "Test", Mpcp = 8, Hardening = 4,
        ActiveMemory = 500, StorageMemory = 1000, IoSpeed = 240, ResponseIncrease = 2,
        PersonaBod = 6, PersonaEvasion = 6, PersonaMasking = 6, PersonaSensor = 6,
    };
}
