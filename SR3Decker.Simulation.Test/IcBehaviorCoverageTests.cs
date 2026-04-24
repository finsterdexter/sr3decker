using SR3Decker.Data.Ic;
using SR3Decker.Simulation.Dice;
using SR3Decker.Simulation.Ic;

namespace SR3Decker.Simulation.Test;

/// <summary>Sweeps every IcType and asserts a behavior exists + runs without exception.</summary>
public sealed class IcBehaviorCoverageTests
{
    private static readonly DiceRoller Roller = new(new SeededRandomProvider(99));

    [Fact]
    public void Every_IcType_Has_A_Registered_Behavior()
    {
        var behaviorTypes = typeof(IcBehaviorBase).Assembly.GetTypes()
            .Where(t => !t.IsAbstract && typeof(IcBehaviorBase).IsAssignableFrom(t))
            .ToList();

        var behaviors = behaviorTypes.Select(BuildBehavior).ToList();
        _ = new IcRuntime(behaviors);
    }

    public static IEnumerable<object[]> AllTypes() =>
        Enum.GetValues<IcType>().Select(t => new object[] { t });

    [Theory]
    [MemberData(nameof(AllTypes))]
    public void Every_Behavior_Executes_Without_Exception(IcType type)
    {
        var behaviorTypes = typeof(IcBehaviorBase).Assembly.GetTypes()
            .Where(t => !t.IsAbstract && typeof(IcBehaviorBase).IsAssignableFrom(t));
        var behaviors = behaviorTypes.Select(BuildBehavior).ToList();
        var runtime = new IcRuntime(behaviors);

        var session = TestFixtures.BuildSession(TestFixtures.BuildHost());
        var ic = TestFixtures.BuildIc(type, rating: 5);

        var result = runtime.ExecuteTurn(ic, session);

        Assert.NotNull(result);
        Assert.NotNull(result.Summary);
    }

    private static IIcBehavior BuildBehavior(Type type)
    {
        var ctor = type.GetConstructors().First();
        return (IIcBehavior)ctor.Invoke(new object?[] { Roller });
    }
}
