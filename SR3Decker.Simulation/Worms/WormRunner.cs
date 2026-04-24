using SR3Decker.Simulation.Dice;

namespace SR3Decker.Simulation.Worms;

/// <summary>
/// Matrix supp. p.92–94 — advances a worm infection one "day". Each tick rolls the worm's
/// rating vs the host's security rating; successes apply the worm's <see cref="WormEffect"/>.
/// </summary>
public sealed class WormRunner
{
    private readonly DiceRoller _dice;

    public WormRunner(DiceRoller dice) => _dice = dice;

    public WormTickResult Tick(WormInfection worm, int hostSecurityRating)
    {
        if (worm.Eradicated)
        {
            return new WormTickResult
            {
                Worm = worm,
                Effect = WormEffect.None,
                Successes = 0,
                Summary = $"{worm.Definition.DisplayName} has been eradicated.",
            };
        }

        var roll = _dice.Roll(
            totalDiceCount: worm.Definition.Rating,
            targetNumber: Math.Max(4, hostSecurityRating),
            baseDice: worm.Definition.Rating,
            poolDice: 0,
            label: $"Worm tick ({worm.Definition.Type}, r{worm.Definition.Rating})");

        worm.DaysSinceDeployment++;
        var effect = roll.Successes > 0 ? worm.CurrentEffect() : WormEffect.None;

        return new WormTickResult
        {
            Worm = worm,
            Effect = effect,
            Successes = roll.Successes,
            Roll = roll,
            Summary = effect == WormEffect.None
                ? $"{worm.Definition.DisplayName} dormant this cycle."
                : $"{worm.Definition.DisplayName} applies {effect} ({roll.Successes} successes).",
        };
    }
}

public sealed record WormTickResult
{
    public required WormInfection Worm { get; init; }
    public required WormEffect Effect { get; init; }
    public required int Successes { get; init; }
    public required string Summary { get; init; }
    public RollResult? Roll { get; init; }
}
