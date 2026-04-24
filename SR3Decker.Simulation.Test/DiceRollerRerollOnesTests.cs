using SR3Decker.Simulation.Dice;

namespace SR3Decker.Simulation.Test;

public sealed class DiceRollerRerollOnesTests
{
    [Fact]
    public void RerollOnes_Replaces_Only_Dice_That_Initially_Rolled_One()
    {
        // Initial 4 dice: [1, 3, 1, 5]. Reroll source cycles [6, 2, 4, 2]:
        //   dice[0] was 1 → re-rolled to 6 (explodes) → 2 → chain [6, 2], total 8
        //   dice[1] stays 3
        //   dice[2] was 1 → re-rolled to 4 → chain [4], total 4
        //   dice[3] stays 5
        var scripted = new ScriptedRandomProvider(
            1, 3, 1, 5,   // initial roll: four dice
            6, 2,         // re-roll of dice[0]: 6 explodes then 2
            4);           // re-roll of dice[2]
        var roller = new DiceRoller(scripted);

        var initial = roller.Roll(totalDiceCount: 4, targetNumber: 3);
        Assert.Equal(2, initial.OnesOnInitialRoll);

        var rerolled = roller.RerollOnes(initial);

        Assert.Equal(8, rerolled.Dice[0].FinalValue);
        Assert.Equal(3, rerolled.Dice[1].FinalValue);
        Assert.Equal(4, rerolled.Dice[2].FinalValue);
        Assert.Equal(5, rerolled.Dice[3].FinalValue);
        Assert.Equal(0, rerolled.OnesOnInitialRoll);
    }

    [Fact]
    public void RerollOnes_Returns_Input_When_No_Ones_Present()
    {
        var scripted = new ScriptedRandomProvider(3, 4, 5, 2);
        var roller = new DiceRoller(scripted);
        var initial = roller.Roll(totalDiceCount: 4, targetNumber: 3);

        var rerolled = roller.RerollOnes(initial);

        Assert.Equal(initial.Dice.Select(d => d.FinalValue),
                     rerolled.Dice.Select(d => d.FinalValue));
    }

    [Fact]
    public void RerollOnes_Preserves_TargetNumber_And_Pool_Split()
    {
        var scripted = new ScriptedRandomProvider(1, 1, 1, 5, 5, 5);
        var roller = new DiceRoller(scripted);
        var initial = roller.Roll(totalDiceCount: 3, targetNumber: 4,
            baseDice: 2, poolDice: 1, label: "test");

        var rerolled = roller.RerollOnes(initial);

        Assert.Equal(initial.TargetNumber, rerolled.TargetNumber);
        Assert.Equal(initial.BaseDice, rerolled.BaseDice);
        Assert.Equal(initial.PoolDice, rerolled.PoolDice);
        Assert.Equal(initial.Label, rerolled.Label);
    }
}
