using Microsoft.Extensions.DependencyInjection;
using SR3Decker.Simulation.Dice;
using SR3Decker.Simulation.Ic;
using SR3Decker.Simulation.Operations;
using SR3Decker.Simulation.Security;
using SR3Decker.Simulation.Session;
using SR3Decker.Simulation.Tests;

namespace SR3Decker.Simulation;

/// <summary>Single-line DI wiring for the simulation layer.</summary>
public static class SimulationServiceCollectionExtensions
{
    public static IServiceCollection AddSr3DeckerSimulation(this IServiceCollection services)
    {
        services.AddSingleton<IRandomProvider, DefaultRandomProvider>();
        services.AddSingleton<DiceRoller>();
        services.AddSingleton<MatrixTestRunner>();
        services.AddSingleton<IcSensorTestRunner>();
        services.AddSingleton<SecuritySheafRunner>();

        RegisterAllOperationResolvers(services);
        services.AddSingleton<OperationRegistry>();

        RegisterAllIcBehaviors(services);
        services.AddSingleton<IcRuntime>();

        services.AddSingleton<Combat.CybercombatController>();
        services.AddSingleton<Frames.FrameController>();
        services.AddSingleton<Worms.WormRunner>();
        services.AddSingleton<IMatrixSessionService, MatrixSessionService>();

        return services;
    }

    /// <summary>
    /// Scan this assembly for every concrete <see cref="OperationResolverBase"/> subclass and
    /// register each as <see cref="IOperationResolver"/>. Keeps registration in sync with the
    /// file-per-op layout — no one can add a resolver file and forget to wire it.
    /// </summary>
    private static void RegisterAllOperationResolvers(IServiceCollection services)
    {
        var resolverTypes = typeof(OperationResolverBase).Assembly
            .GetTypes()
            .Where(t => !t.IsAbstract
                     && typeof(OperationResolverBase).IsAssignableFrom(t));

        foreach (var type in resolverTypes)
        {
            services.AddSingleton(typeof(IOperationResolver), type);
        }
    }

    private static void RegisterAllIcBehaviors(IServiceCollection services)
    {
        var behaviorTypes = typeof(IIcBehavior).Assembly
            .GetTypes()
            .Where(t => !t.IsAbstract
                     && typeof(IIcBehavior).IsAssignableFrom(t));

        foreach (var type in behaviorTypes)
        {
            services.AddSingleton(typeof(IIcBehavior), type);
        }
    }
}
