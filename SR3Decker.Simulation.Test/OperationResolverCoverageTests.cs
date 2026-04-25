using SR3Decker.Data.Operations;
using SR3Decker.Data.Programs;
using SR3Decker.Simulation.Dice;
using SR3Decker.Simulation.Operations;
using SR3Decker.Simulation.Tests;

namespace SR3Decker.Simulation.Test;

/// <summary>Sweeps every SystemOperationKind and asserts each has a resolver that produces a valid result.</summary>
public sealed class OperationResolverCoverageTests
{
    private static readonly DiceRoller Roller = new(new SeededRandomProvider(123));
    private static readonly MatrixTestRunner Runner = new(Roller);

    [Fact]
    public void Every_SystemOperationKind_Has_A_Registered_Resolver()
    {
        var resolverTypes = typeof(OperationResolverBase).Assembly.GetTypes()
            .Where(t => !t.IsAbstract && typeof(OperationResolverBase).IsAssignableFrom(t))
            .ToList();

        var resolvers = resolverTypes.Select(BuildResolver).ToList();
        var registry = new OperationRegistry(resolvers);

        foreach (var kind in Enum.GetValues<SystemOperationKind>())
        {
            Assert.NotNull(registry.Resolve(kind));
        }
    }

    public static IEnumerable<object[]> AllKinds() =>
        Enum.GetValues<SystemOperationKind>().Select(k => new object[] { k });

    [Theory]
    [MemberData(nameof(AllKinds))]
    public void Every_Resolver_Returns_A_Non_Null_Result(SystemOperationKind kind)
    {
        var registry = BuildRegistry();
        var resolver = registry.Resolve(kind);

        var host = TestFixtures.BuildHost();
        var session = TestFixtures.BuildSession(host);
        var spec = BuildSpec(kind);
        var context = new OperationContext
        {
            Session = session,
            Spec = spec,
            Host = host,
            ActiveUtilities = session.Decker.LoadedPrograms,
            ChosenUtility = new Program { Name = "Attack", Type = ProgramType.Offensive, Rating = 5, SizeMp = 50 },
            HackingPoolSpend = 0,
        };

        var result = resolver.Resolve(context);
        Assert.NotNull(result);
        Assert.NotNull(result.Summary);
        Assert.True(result.TallyDelta >= 0 || IsTallyReducer(kind),
            $"{kind} produced a negative tally delta outside allowed ops.");
    }

    private static bool IsTallyReducer(SystemOperationKind kind) =>
        kind is SystemOperationKind.DumpLog or SystemOperationKind.RelocateTrace;

    private static OperationRegistry BuildRegistry()
    {
        var resolverTypes = typeof(OperationResolverBase).Assembly.GetTypes()
            .Where(t => !t.IsAbstract && typeof(OperationResolverBase).IsAssignableFrom(t));
        var resolvers = resolverTypes.Select(BuildResolver).ToList();
        return new OperationRegistry(resolvers);
    }

    private static IOperationResolver BuildResolver(Type type)
    {
        var ctor = type.GetConstructors().First();
        var args = ctor.GetParameters().Select<System.Reflection.ParameterInfo, object>(p =>
            p.ParameterType == typeof(MatrixTestRunner) ? Runner :
            p.ParameterType == typeof(IRandomProvider) ? new SeededRandomProvider(42) :
            p.ParameterType == typeof(DiceRoller) ? new DiceRoller(new SeededRandomProvider(42)) :
            throw new InvalidOperationException($"Unexpected ctor param {p.ParameterType} on {type.Name}")
        ).ToArray();
        return (IOperationResolver)ctor.Invoke(args);
    }

    private static SystemOperationSpec BuildSpec(SystemOperationKind kind) => new()
    {
        Kind = kind,
        DisplayName = kind.ToString(),
        TargetSubsystem = Data.Hosts.Subsystem.Index,
        Category = TestCategory.Interrogation,
        TallyModifier = 0,
        TargetNumberFormula = "test",
    };
}
