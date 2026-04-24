namespace SR3Decker.Simulation.Dice;

/// <summary>
/// Rolls SR3 dice. Every die follows the Rule of Sixes: if the initial face shows a 6,
/// roll another d6 and add it; continue until a die comes up non-6. The final die value
/// is the sum of its raw rolls.
/// </summary>
public sealed class DiceRoller
{
    private readonly IRandomProvider _random;

    public DiceRoller(IRandomProvider random) => _random = random;

    public RollResult Roll(
        int totalDiceCount,
        int targetNumber,
        int baseDice = 0,
        int poolDice = 0,
        string? label = null)
    {
        if (totalDiceCount < 0) throw new ArgumentOutOfRangeException(nameof(totalDiceCount));
        if (targetNumber < 2) throw new ArgumentOutOfRangeException(nameof(targetNumber),
            "SR3 target numbers are always at least 2.");

        var dice = new List<RolledDie>(totalDiceCount);
        for (var i = 0; i < totalDiceCount; i++)
        {
            dice.Add(RollOne());
        }

        return new RollResult
        {
            Dice = dice,
            TargetNumber = targetNumber,
            BaseDice = baseDice,
            PoolDice = poolDice,
            Label = label,
        };
    }

    /// <summary>
    /// Spend a karma pool point to reroll every die that came up 1 on its initial face
    /// (SR3 core p.246 — the "Karma Pool: reroll failed dice" option, narrowed to ones here
    /// to match the dialog's labeled checkbox).
    /// Returns a new <see cref="RollResult"/> with the 1-dice replaced by fresh rolls;
    /// all other dice are untouched. The returned result keeps the original TN + pool split
    /// for display continuity.
    /// </summary>
    public RollResult RerollOnes(RollResult original)
    {
        if (original is null) throw new ArgumentNullException(nameof(original));
        var rerolled = new List<RolledDie>(original.Dice.Count);
        foreach (var die in original.Dice)
        {
            rerolled.Add(die.ShowsOneOnInitialRoll ? RollOne() : die);
        }
        return original with { Dice = rerolled };
    }

    // Safety cap — a runaway explosion chain is a statistical impossibility on a real RNG
    // (p ≈ 6^-50), but scripted test RNGs can loop forever. Beyond this we stop adding to the chain.
    private const int MaxExplosions = 50;

    private RolledDie RollOne()
    {
        var rolls = new List<int>(1);
        for (var i = 0; i < MaxExplosions; i++)
        {
            var face = _random.Next(1, 7);
            rolls.Add(face);
            if (face != 6) break;
        }
        return new RolledDie(rolls);
    }
}
