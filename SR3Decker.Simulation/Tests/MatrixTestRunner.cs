using SR3Decker.Simulation.Dice;

namespace SR3Decker.Simulation.Tests;

/// <summary>Resolves paired Matrix Test + opposing System Test and reports tally delta.</summary>
public sealed class MatrixTestRunner
{
    private readonly DiceRoller _dice;

    public MatrixTestRunner(DiceRoller dice) => _dice = dice;

    public RollResult RollMatrixTest(MatrixTestRequest request) => _dice.Roll(
        totalDiceCount: request.TotalDice,
        targetNumber: request.TargetNumber,
        baseDice: request.ProgramRating + request.ModifierDice,
        poolDice: request.HackingPoolSpend,
        label: request.Label ?? "Matrix Test");

    public RollResult RollSystemTest(SystemTestRequest request) => _dice.Roll(
        totalDiceCount: request.HostSecurityRating + request.ModifierDice,
        targetNumber: request.DeckerDetectionFactor,
        baseDice: request.HostSecurityRating,
        poolDice: 0,
        label: request.Label ?? "System Test");
}
