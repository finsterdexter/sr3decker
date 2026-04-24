using SR3Decker.Data.Deck;
using SR3Decker.Simulation.Construction;

namespace SR3Decker.Simulation.Test;

/// <summary>Plan P7.3 — cyberterminal construction: cost + legality validation.</summary>
public sealed class CyberterminalBuilderTests
{
    [Fact]
    public void Legal_Blueprint_Produces_Positive_Cost_And_Availability()
    {
        var bp = BuildLegal();

        var estimate = CyberterminalBuilder.Estimate(bp);

        Assert.True(estimate.Validation.IsLegal, string.Join("; ", estimate.Validation.Errors));
        Assert.True(estimate.NuyenCost > 0);
        Assert.True(estimate.Availability >= 4);
        Assert.True(estimate.ConstructionTn >= 4);
    }

    [Fact]
    public void PersonaSum_Exceeding_MpcpTimes3_Is_Illegal()
    {
        var bp = BuildLegal() with { Mpcp = 4, PersonaBod = 8, PersonaEvasion = 8, PersonaMasking = 8, PersonaSensor = 8 };

        var estimate = CyberterminalBuilder.Estimate(bp);

        Assert.False(estimate.Validation.IsLegal);
        Assert.Contains(estimate.Validation.Errors, e => e.Contains("Persona sum"));
    }

    [Fact]
    public void Hardening_Above_Mpcp_Is_Illegal()
    {
        var bp = BuildLegal() with { Hardening = 99 };

        var estimate = CyberterminalBuilder.Estimate(bp);

        Assert.False(estimate.Validation.IsLegal);
        Assert.Contains(estimate.Validation.Errors, e => e.Contains("Hardening"));
    }

    [Fact]
    public void Active_Memory_Below_Mpcp_Times_50_Is_Illegal()
    {
        var bp = BuildLegal() with { Mpcp = 8, ActiveMemory = 100 };

        var estimate = CyberterminalBuilder.Estimate(bp);

        Assert.False(estimate.Validation.IsLegal);
        Assert.Contains(estimate.Validation.Errors, e => e.Contains("Active Memory"));
    }

    [Fact]
    public void Legal_Blueprint_Assembles_Into_A_Runnable_Cyberdeck()
    {
        var estimate = CyberterminalBuilder.Estimate(BuildLegal());

        var deck = estimate.AsCyberdeck();

        Assert.Equal(estimate.Blueprint.Name, deck.Name);
        Assert.Equal(estimate.Blueprint.Mpcp, deck.Mpcp);
        Assert.Equal(estimate.Blueprint.PersonaBod, deck.PersonaBod);
    }

    [Fact]
    public void Illegal_Blueprint_Cannot_Be_Assembled()
    {
        var estimate = CyberterminalBuilder.Estimate(BuildLegal() with { Hardening = 99 });

        Assert.Throws<InvalidOperationException>(() => estimate.AsCyberdeck());
    }

    [Fact]
    public void Higher_Mpcp_Produces_Higher_Cost()
    {
        var lo = CyberterminalBuilder.Estimate(BuildLegal() with { Mpcp = 6 });
        var hi = CyberterminalBuilder.Estimate(BuildLegal() with { Mpcp = 10, ActiveMemory = 600 });

        Assert.True(hi.NuyenCost > lo.NuyenCost);
    }

    private static CyberterminalBlueprint BuildLegal() => new()
    {
        Name = "Test Build",
        Mpcp = 8,
        PersonaBod = 6, PersonaEvasion = 6, PersonaMasking = 6, PersonaSensor = 6,
        Hardening = 4,
        ActiveMemory = 500, StorageMemory = 1000, IoSpeed = 240,
        ResponseIncrease = 1,
        IccmBiofeedbackFilter = false,
        RealityFilter = false,
    };
}
