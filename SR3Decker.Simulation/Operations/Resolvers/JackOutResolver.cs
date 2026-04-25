using SR3Decker.Data.Combat;
using SR3Decker.Data.Ic;
using SR3Decker.Data.Operations;
using SR3Decker.Data.Session;
using SR3Decker.Simulation.Combat;
using SR3Decker.Simulation.Dice;
using SR3Decker.Simulation.Tests;

namespace SR3Decker.Simulation.Operations.Resolvers;

/// <summary>
/// Jack Out (SR3 core p.217). Emergency disconnect — risks dump shock if black IC is active.
/// Dump shock: decker rolls Willpower vs TN = IC's Damage Code. Successes stage damage down.
/// </summary>
public sealed class JackOutResolver : OperationResolverBase
{
    private readonly DiceRoller _dice;

    public JackOutResolver(MatrixTestRunner tests, DiceRoller dice) : base(tests)
    {
        _dice = dice;
    }

    public override SystemOperationKind Kind => SystemOperationKind.JackOut;

    public override OperationResult Resolve(OperationContext context)
    {
        var hostileBlack = context.Session.ActiveIc
            .Where(ic => !ic.Crashed && ic.Definition.Class == IcClass.Black)
            .ToList();

        var totalDumpShock = 0;
        var resistanceLog = new List<string>();

        foreach (var ic in hostileBlack)
        {
            var damageCode = ic.Definition.DamageCode ?? DamageCode.Medium;
            var tn = DamageResolver.BaseBoxes(damageCode); // Light=1, Medium=3, Serious=6, Deadly=10
            // Clamp TN to reasonable range for the test (SR3 uses damage level as TN conceptually)
            // Actually per SR3 p.217, the TN is the power of the attack which maps to the IC rating
            // But the damage code determines the base boxes. Let's use the staged approach:
            // Roll Willpower vs TN 4 (Medium) / 5 (Serious) / 6 (Deadly) / 2 (Light)
            var testTn = damageCode switch
            {
                DamageCode.Light => 2,
                DamageCode.Medium => 4,
                DamageCode.Serious => 5,
                DamageCode.Deadly => 6,
                _ => 4,
            };

            var resistRoll = _dice.Roll(
                totalDiceCount: context.Session.Decker.Willpower,
                targetNumber: testTn,
                baseDice: context.Session.Decker.Willpower,
                label: $"Resist dumpshock from {ic.Definition.DisplayName}");

            var boxes = DamageResolver.ResolveBoxes(damageCode, -resistRoll.Successes);
            totalDumpShock += boxes;

            if (boxes > 0)
            {
                resistanceLog.Add($"{ic.Definition.DisplayName} r{ic.Rating}: {boxes} stun ({resistRoll.Successes} successes resisted)");
            }
            else
            {
                resistanceLog.Add($"{ic.Definition.DisplayName} r{ic.Rating}: resisted completely ({resistRoll.Successes} successes)");
            }
        }

        if (totalDumpShock > 0)
        {
            context.Session.PersonaStun.BoxesFilled += totalDumpShock;
        }

        return new OperationResult
        {
            Succeeded = true,
            Summary = hostileBlack.Count > 0
                ? $"Jacked out under fire — dump shock: {totalDumpShock} stun boxes. {string.Join("; ", resistanceLog)}"
                : "Jacked out cleanly.",
            TallyDelta = 0,
            LogLevel = totalDumpShock > 0 ? LogLevel.Warning : LogLevel.Success,
        };
    }
}
