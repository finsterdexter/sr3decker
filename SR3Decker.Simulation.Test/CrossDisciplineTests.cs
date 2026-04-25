using SR3Decker.Data.Decker;
using SR3Decker.Data.Deck;
using SR3Decker.Data.Hosts;
using SR3Decker.Simulation.Archaic;
using SR3Decker.Simulation.CrossDiscipline;

namespace SR3Decker.Simulation.Test;

/// <summary>Plan P7.6 / P7.7 — archaic systems + rigger/awakened Matrix interfaces.</summary>
public sealed class CrossDisciplineTests
{
    [Fact]
    public void ArchaicSystem_Is_Detected_Via_Description_Tag()
    {
        var archaic = new Host
        {
            Id = 1, Name = "Archaic Mainframe", Color = SystemColor.Green,
            SecurityRating = 5, Description = "An archaic 2040s system",
        };
        var modern = new Host
        {
            Id = 2, Name = "Modern Corp", Color = SystemColor.Orange,
            SecurityRating = 8, Description = "Modern corporate host",
        };

        Assert.True(ArchaicSystemEffects.IsArchaic(archaic));
        Assert.False(ArchaicSystemEffects.IsArchaic(modern));
    }

    [Fact]
    public void ArchaicSystem_Bonuses_And_Penalties_Apply_Only_To_Flagged_Hosts()
    {
        var archaic = new Host
        {
            Id = 1, Name = "Old", Color = SystemColor.Blue,
            SecurityRating = 3, Description = "archaic legacy host",
        };
        var modern = new Host { Id = 2, Name = "Red", Color = SystemColor.Red, SecurityRating = 10 };

        Assert.Equal(2, ArchaicSystemEffects.ControlTestBonusDice(archaic));
        Assert.Equal(0, ArchaicSystemEffects.ControlTestBonusDice(modern));
        Assert.Equal(2, ArchaicSystemEffects.DetectionFactorPenalty(archaic));
        Assert.True(ArchaicSystemEffects.DisallowsBlackIc(archaic));
        Assert.False(ArchaicSystemEffects.DisallowsBlackIc(modern));
    }

    [Fact]
    public void Rigger_Matrix_Interface_Caps_Effective_Reaction_At_IoSpeed_Bucket()
    {
        var decker = BuildDecker(reaction: 5, ioSpeed: 240);

        // Deck caps at reaction 5 + (240/100 = 2) = 7; VCR boost 4+3 = 7. Lower wins.
        var effective = RiggerMatrixInterface.EffectiveReaction(decker, vcrReaction: 4, vcrRating: 3);
        Assert.Equal(7, effective);

        // Slow deck: cap at 5 + 1 = 6 even though VCR would give 9.
        var slowDecker = BuildDecker(reaction: 5, ioSpeed: 100);
        var capped = RiggerMatrixInterface.EffectiveReaction(slowDecker, vcrReaction: 6, vcrRating: 3);
        Assert.Equal(6, capped);
    }

    [Theory]
    [InlineData(1, 2)]
    [InlineData(2, 3)]
    [InlineData(5, 4)]   // Capped at 4 per the supp.
    public void Rigger_Matrix_Initiative_Dice_Scales_With_VcrRating(int vcrRating, int expected)
    {
        Assert.Equal(expected, RiggerMatrixInterface.MatrixInitiativeDice(BuildDecker(), vcrRating));
    }

    [Fact]
    public void Awakened_Matrix_Interface_Blocks_Astral_And_Spellcasting()
    {
        var decker = BuildDecker();

        Assert.False(AwakenedMatrixInterface.CanAstrallyPerceive(decker));
        Assert.False(AwakenedMatrixInterface.CanCastSpellOnMatrixIcon(decker));
    }

    [Theory]
    [InlineData(false, 0)]
    [InlineData(true, 1)]
    public void Awakened_Concentration_Bonus(bool hasConcentration, int expected)
    {
        Assert.Equal(expected, AwakenedMatrixInterface.ConcentrationDiceBonus(hasConcentration));
    }

    private static Decker BuildDecker(int reaction = 5, int ioSpeed = 240) => new()
    {
        Name = "CrossDiscipline",
        ComputerSkill = 5, Intelligence = 5, Reaction = reaction, Willpower = 5,
        KarmaPoolMax = 1, CombatPoolMax = 5,
        Cyberdeck = new Cyberdeck
        {
            Name = "Deck", Mpcp = 7, Hardening = 3,
            ActiveMemory = 400, StorageMemory = 800, IoSpeed = ioSpeed,
            PersonaBod = 5, PersonaEvasion = 5, PersonaMasking = 5, PersonaSensor = 5,
        },
    };
}
