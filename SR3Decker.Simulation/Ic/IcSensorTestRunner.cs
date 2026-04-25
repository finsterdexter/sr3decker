using SR3Decker.Data.Ic;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Dice;

namespace SR3Decker.Simulation.Ic;

/// <summary>
/// Runs SR3 p.209 Sensor Tests for IC — rolls IC Rating vs decker's Detection Factor.
/// On success the IC spots the decker and may act or engage depending on its type.
/// </summary>
public sealed class IcSensorTestRunner
{
    private readonly DiceRoller _dice;

    public IcSensorTestRunner(DiceRoller dice)
    {
        _dice = dice;
    }

    /// <summary>Rolls the IC's sensor test against the decker's detection factor.</summary>
    public IcSensorTestResult Test(IcInstance ic, MatrixSession session)
    {
        var roll = _dice.Roll(
            totalDiceCount: ic.Rating,
            targetNumber: Math.Max(2, session.DetectionFactor),
            baseDice: ic.Rating,
            label: $"{ic.Definition.DisplayName} sensor test vs DF {session.DetectionFactor}");

        var spotted = roll.Successes > 0;
        var summary = spotted
            ? $"{ic.Definition.DisplayName} r{ic.Rating} spots the decker ({roll.Successes} successes)."
            : $"{ic.Definition.DisplayName} r{ic.Rating} searches but does not spot the decker.";

        return new IcSensorTestResult(ic, roll, spotted, summary);
    }
}

/// <summary>Result of an IC sensor test.</summary>
public sealed record IcSensorTestResult(
    IcInstance Ic,
    RollResult Roll,
    bool SpottedDecker,
    string Summary);
