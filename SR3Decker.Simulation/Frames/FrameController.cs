using SR3Decker.Data.Frames;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Dice;

namespace SR3Decker.Simulation.Frames;

/// <summary>
/// Matrix supp. p.88–91 — drives frames per round. Each frame rolls its Rating + TaskingPool
/// vs a TN derived from its objective; successes accrue tally on the host it's running in.
/// </summary>
public sealed class FrameController
{
    private readonly DiceRoller _dice;

    public FrameController(DiceRoller dice) => _dice = dice;

    public FrameTurnResult RunTurn(FrameInstance frame, MatrixSession session, int objectiveTn)
    {
        if (frame.Crashed)
        {
            return new FrameTurnResult
            {
                Frame = frame,
                Succeeded = false,
                Summary = $"{frame.Definition.Type} {frame.Definition.DisplayName} is crashed — no action.",
            };
        }

        var totalDice = frame.Definition.Rating + frame.TaskingPool;
        var roll = _dice.Roll(
            totalDiceCount: totalDice,
            targetNumber: objectiveTn,
            baseDice: frame.Definition.Rating,
            poolDice: frame.TaskingPool,
            label: $"Frame action ({frame.Definition.Type}, r{frame.Definition.Rating})");

        // Dumb frames can't adapt — they keep executing even if the TN spikes.
        // Smart frames and Agents can abort the pilot and retreat on bad rolls (supp. p.90).
        var aborted = frame.Definition.Type != FrameType.DumbFrame
            && roll.Successes == 0
            && roll.OnesOnInitialRoll >= totalDice / 2;

        return new FrameTurnResult
        {
            Frame = frame,
            Roll = roll,
            Succeeded = roll.Successes > 0 && !aborted,
            Summary = aborted
                ? $"{frame.Definition.DisplayName} aborts its pilot and retreats."
                : roll.Successes > 0
                    ? $"{frame.Definition.DisplayName} advances {frame.PilotObjective} ({roll.Successes} successes)."
                    : $"{frame.Definition.DisplayName} fails to make progress this pass.",
        };
    }

    /// <summary>Deal crash damage to a frame; returns true when the frame crashes this hit.</summary>
    public bool TakeDamage(FrameInstance frame, int damage)
    {
        frame.CascadeDamage += damage;
        if (frame.CascadeDamage >= frame.Definition.Rating)
        {
            frame.Crashed = true;
            return true;
        }
        return false;
    }
}

public sealed record FrameTurnResult
{
    public required FrameInstance Frame { get; init; }
    public required bool Succeeded { get; init; }
    public required string Summary { get; init; }
    public RollResult? Roll { get; init; }
}
