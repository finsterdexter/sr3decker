using SR3Decker.Data.Decker;
using SR3Decker.Data.Deck;
using SR3Decker.Data.Hosts;
using SR3Decker.Data.Ic;
using SR3Decker.Simulation.UvHosts;

namespace SR3Decker.Simulation.Test;

/// <summary>
/// Plan P7.1 — UV hosts. Matrix supp. p.48 mechanics:
/// +2 TN penalty on every decker test unless Reality Filter is loaded,
/// +2 bonus dice on host System Tests (systems run hot in UV),
/// all IC inside the host is proactive regardless of its normal class,
/// ×2 dumpshock multiplier on forced disconnect.
/// </summary>
public sealed class UvHostEffectsTests
{
    [Theory]
    [InlineData(SystemColor.Blue, false, 0)]
    [InlineData(SystemColor.Green, false, 0)]
    [InlineData(SystemColor.Red, false, 0)]
    [InlineData(SystemColor.Ultraviolet, false, 2)]
    [InlineData(SystemColor.Ultraviolet, true, 0)]   // Reality Filter negates the penalty.
    public void MatrixTestPenalty_Is_Plus2_On_Uv_Without_Reality_Filter(SystemColor color, bool realityFilter, int expected)
    {
        var host = BuildHost(color);
        var decker = BuildDecker(realityFilter);

        Assert.Equal(expected, UvHostEffects.MatrixTestPenalty(host, decker));
    }

    [Fact]
    public void SystemTestBonusDice_Is_Two_Only_For_Uv()
    {
        Assert.Equal(0, UvHostEffects.SystemTestBonusDice(BuildHost(SystemColor.Red)));
        Assert.Equal(2, UvHostEffects.SystemTestBonusDice(BuildHost(SystemColor.Ultraviolet)));
    }

    [Fact]
    public void ForceProactiveIfUv_Upgrades_Passive_Ic_When_Host_Is_Uv()
    {
        var host = BuildHost(SystemColor.Ultraviolet);
        var passive = new IcDefinition
        {
            Type = IcType.Probe,
            Class = IcClass.White,
            DisplayName = "Probe",
            IsProactive = false,
        };

        var result = UvHostEffects.ForceProactiveIfUv(passive, host);

        Assert.True(result.IsProactive);
    }

    [Fact]
    public void ForceProactiveIfUv_Is_A_Noop_For_Non_Uv_Hosts()
    {
        var host = BuildHost(SystemColor.Red);
        var passive = new IcDefinition
        {
            Type = IcType.Probe,
            Class = IcClass.White,
            DisplayName = "Probe",
            IsProactive = false,
        };

        var result = UvHostEffects.ForceProactiveIfUv(passive, host);

        Assert.Same(passive, result);
        Assert.False(result.IsProactive);
    }

    [Fact]
    public void DumpshockMultiplier_Is_Two_On_Uv()
    {
        Assert.Equal(1, UvHostEffects.DumpshockMultiplier(BuildHost(SystemColor.Red)));
        Assert.Equal(2, UvHostEffects.DumpshockMultiplier(BuildHost(SystemColor.Ultraviolet)));
    }

    private static Host BuildHost(SystemColor color) => new()
    {
        Id = 1, Name = $"{color} Host", Color = color, SecurityRating = 8,
    };

    private static Decker BuildDecker(bool realityFilter) => new()
    {
        Name = "Test",
        ComputerSkill = 6, Intelligence = 6, Reaction = 4, Willpower = 6,
        KarmaPoolMax = 1, CombatPoolMax = 5,
        Cyberdeck = new Cyberdeck
        {
            Name = "Deck", Mpcp = 8, Hardening = 4,
            ActiveMemory = 500, StorageMemory = 1000, IoSpeed = 240,
            RealityFilter = realityFilter,
            PersonaBod = 6, PersonaEvasion = 6, PersonaMasking = 6, PersonaSensor = 6,
        },
    };
}
