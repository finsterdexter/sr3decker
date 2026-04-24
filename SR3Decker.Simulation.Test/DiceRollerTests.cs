using SR3Decker.Simulation.Dice;

namespace SR3Decker.Simulation.Test;

public sealed class DiceRollerTests
{
    [Fact]
    public void Rule_Of_Sixes_Explodes_And_Sums_The_Chain()
    {
        // First die: 6 → 6 → 3 (chain sums to 15). Second die: 4.
        var scripted = new ScriptedRandomProvider(6, 6, 3, 4);
        var roller = new DiceRoller(scripted);

        var result = roller.Roll(totalDiceCount: 2, targetNumber: 4);

        Assert.Equal(2, result.Dice.Count);
        Assert.Equal(15, result.Dice[0].FinalValue);
        Assert.Equal(4, result.Dice[1].FinalValue);
        Assert.True(result.Dice[0].Exploded);
        Assert.False(result.Dice[1].Exploded);
    }

    [Fact]
    public void Successes_Count_Dice_At_Or_Above_Target_Number()
    {
        // 4 dice: 3, 5, 6→1 (=7), 2. TN 5 → successes = 2 (the 5 and the 7).
        var scripted = new ScriptedRandomProvider(3, 5, 6, 1, 2);
        var roller = new DiceRoller(scripted);

        var result = roller.Roll(totalDiceCount: 4, targetNumber: 5);

        Assert.Equal(2, result.Successes);
    }

    [Fact]
    public void Critical_Failure_Triggers_When_Every_Die_Shows_One_Initially()
    {
        var scripted = new ScriptedRandomProvider(1, 1, 1);
        var roller = new DiceRoller(scripted);

        var result = roller.Roll(totalDiceCount: 3, targetNumber: 4);

        Assert.True(result.IsCriticalFailure);
        Assert.Equal(3, result.OnesOnInitialRoll);
        Assert.Equal(0, result.Successes);
    }

    [Fact]
    public void Rejects_Target_Numbers_Below_Two()
    {
        var roller = new DiceRoller(new SeededRandomProvider(1));
        Assert.Throws<ArgumentOutOfRangeException>(() => roller.Roll(1, 1));
    }

    // Property test: across 10 000 rolls, the success rate should land within ±3% of the
    // exploding-d6 expected value for each canonical TN. Theoretical probabilities:
    //   TN 4: p = 3/6           = 0.5      (roll 4, 5, or 6 — 6 always succeeds after explosion)
    //   TN 5: p = 2/6           ≈ 0.3333   (roll 5 or 6)
    //   TN 6: p = 1/6           ≈ 0.1667   (roll 6 — total ≥ 7 after explosion)
    [Theory]
    [InlineData(4, 0.5000, 300)]
    [InlineData(5, 0.3333, 300)]
    [InlineData(6, 0.1667, 250)]
    public void Success_Rate_Property_Test_Over_10k_Rolls(int tn, double expected, int tolerance)
    {
        const int total = 10_000;
        var roller = new DiceRoller(new SeededRandomProvider(seed: 42 + tn));
        var result = roller.Roll(totalDiceCount: total, targetNumber: tn);

        var expectedSuccesses = (int)(expected * total);
        var min = expectedSuccesses - tolerance;
        var max = expectedSuccesses + tolerance;
        Assert.True(
            result.Successes >= min && result.Successes <= max,
            $"TN {tn}: expected {expectedSuccesses} ± {tolerance} successes over {total} rolls, got {result.Successes}.");
    }
}
