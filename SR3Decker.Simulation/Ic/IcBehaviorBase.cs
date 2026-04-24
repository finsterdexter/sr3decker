using SR3Decker.Data.Combat;
using SR3Decker.Data.Ic;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Combat;
using SR3Decker.Simulation.Dice;

namespace SR3Decker.Simulation.Ic;

/// <summary>
/// Shared base for every IC behavior. Pins the strategy to exactly one <see cref="IcType"/>
/// and provides convenience helpers for common rolls.
/// </summary>
public abstract class IcBehaviorBase : IIcBehavior
{
    protected readonly DiceRoller Dice;

    protected IcBehaviorBase(DiceRoller dice)
    {
        Dice = dice;
    }

    public abstract IcType Type { get; }

    public IReadOnlyCollection<IcType> Handles => new[] { Type };

    public abstract IcActionResult ExecuteTurn(IcInstance ic, MatrixSession session);

    /// <summary>Rolls ic.Rating dice vs the decker's detection factor.</summary>
    protected RollResult RollAgainstDetectionFactor(IcInstance ic, MatrixSession session, string label)
        => Dice.Roll(
            totalDiceCount: ic.Rating,
            targetNumber: Math.Max(2, session.DetectionFactor),
            baseDice: ic.Rating,
            label: label);

    /// <summary>Rolls ic.Rating dice vs the decker's persona Bod (used by attack IC).</summary>
    protected RollResult RollAgainstPersonaBod(IcInstance ic, MatrixSession session, string label)
        => Dice.Roll(
            totalDiceCount: ic.Rating,
            targetNumber: Math.Max(2, session.Decker.Cyberdeck.PersonaBod),
            baseDice: ic.Rating,
            label: label);

    /// <summary>Resolves damage from a damage code and net successes, applying SR3 staging.</summary>
    protected static int ResolveDamage(IcInstance ic, int netSuccesses)
    {
        var baseCode = ic.Definition.DamageCode ?? DamageCode.Medium;
        return DamageResolver.ResolveBoxes(baseCode, netSuccesses);
    }
}
