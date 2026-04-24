using Microsoft.Extensions.DependencyInjection;
using SR3Decker.Database.Books;
using SR3Decker.Database.Connection;
using SR3Decker.Database.Decks;
using SR3Decker.Database.Frames;
using SR3Decker.Database.Gear;
using SR3Decker.Database.Grids;
using SR3Decker.Database.Glossary;
using SR3Decker.Database.Hosts;
using SR3Decker.Database.Ic;
using SR3Decker.Database.Jackpoints;
using SR3Decker.Database.Operations;
using SR3Decker.Database.Programs;
using SR3Decker.Database.Scenarios;
using SR3Decker.Database.Worms;

namespace SR3Decker.Database;

/// <summary>Single-line DI wiring for the database layer.</summary>
public static class DatabaseServiceCollectionExtensions
{
    public static IServiceCollection AddSr3DeckerDatabase(this IServiceCollection services)
    {
        services.AddSingleton<IDbConnectionFactory, DbConnectionFactory>();
        services.AddSingleton<SidecarDatabaseInitializer>();

        services.AddSingleton<CyberdeckRepository>();
        services.AddSingleton<CyberdeckAdditionRepository>();
        services.AddSingleton<RatedGearRepository>();
        services.AddSingleton<ElectronicsGearRepository>();
        services.AddSingleton<ProgramRepository>();
        services.AddSingleton<IcRepository>();
        services.AddSingleton<SystemOperationRepository>();
        services.AddSingleton<GridRepository>();
        services.AddSingleton<HostTemplateRepository>();
        services.AddSingleton<JackpointRepository>();
        services.AddSingleton<RulesGlossaryRepository>();
        services.AddSingleton<SystemColorRepository>();
        services.AddSingleton<BookRepository>();
        services.AddSingleton<FrameRepository>();
        services.AddSingleton<WormRepository>();
        services.AddSingleton<ScenarioRepository>();

        return services;
    }
}
