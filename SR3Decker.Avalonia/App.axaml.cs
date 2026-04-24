using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SR3Decker.Avalonia.Services.Dialogs;
using SR3Decker.Avalonia.Services.Rulebook;
using SR3Decker.Data.Scenarios;
using SR3Decker.Avalonia.Services.Scenarios;
using SR3Decker.Avalonia.Services.SessionPersistence;
using SR3Decker.Avalonia.Services.Sr3GenImport;
using SR3Decker.Avalonia.Services.UserSettings;
using SR3Decker.Avalonia.ViewModels;
using SR3Decker.Avalonia.ViewModels.Tabs;
using SR3Decker.Avalonia.Views;
using SR3Decker.Database;
using SR3Decker.Database.Connection;
using SR3Decker.Simulation;
using System;
using System.IO;

namespace SR3Decker.Avalonia;

public partial class App : Application
{
    public static IServiceProvider Services { get; private set; } = null!;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        var services = new ServiceCollection();
        ConfigureServices(services);
        Services = services.BuildServiceProvider();

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var mainWindow = new MainWindow
            {
                DataContext = Services.GetRequiredService<MainWindowViewModel>(),
            };
            desktop.MainWindow = mainWindow;

            // Give the dialog service an owner so StorageProvider + modal dialogs resolve.
            Services.GetRequiredService<DialogService>().SetOwner(mainWindow);

            // Kick off an async settings load; fine to not await.
            _ = Services.GetRequiredService<IUserSettingsService>().LoadAsync();
        }

        base.OnFrameworkInitializationCompleted();
    }

    private static void ConfigureServices(IServiceCollection services)
    {
        services.AddLogging(builder =>
        {
            builder.AddDebug();
            builder.SetMinimumLevel(LogLevel.Debug);
        });

        services.Configure<DatabaseOptions>(options =>
        {
            var baseDir = AppDomain.CurrentDomain.BaseDirectory;
            options.Sr3GenDatabasePath = Path.Combine(baseDir, "data", "data_6d7b26801.db");
            options.Sr3DeckerDatabasePath = Path.Combine(baseDir, "data", "sr3decker.db");
        });

        services.AddSr3DeckerDatabase();
        services.AddSr3DeckerSimulation();

        services.AddSingleton<IUserSettingsService, UserSettingsService>();
        services.AddSingleton<DialogService>();
        services.AddSingleton<IDialogService>(sp => sp.GetRequiredService<DialogService>());
        services.AddSingleton<ISr3GenImportService, Sr3GenImportService>();
        services.AddSingleton<IMatrixFileService, MatrixFileService>();
        services.AddSingleton<ScenarioCatalog>();
        services.AddSingleton<IRulebookLinkService, RulebookLinkService>();

        services.AddTransient<DeckerTabViewModel>();
        services.AddTransient<ConnectTabViewModel>();
        services.AddTransient<HostTabViewModel>();
        services.AddTransient<CybercombatTabViewModel>();
        services.AddTransient<LogTabViewModel>();
        services.AddTransient<SecuritySheafTabViewModel>();
        services.AddTransient<MatrixShellViewModel>();
        services.AddTransient<MainWindowViewModel>();
    }
}
