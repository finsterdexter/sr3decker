using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using SR3Decker.Avalonia;
using SR3Decker.Avalonia.ViewModels;
using SR3Decker.Avalonia.Views;

[assembly: AvaloniaTestApplication(typeof(SR3Decker.Database.Test.HeadlessAppFixture))]

namespace SR3Decker.Database.Test;

/// <summary>
/// Plan P0.11 — window-opens smoke test, run headless so it works in CI / without a display.
/// Verifies the real App initializes, MainWindow constructs at the plan-spec 1400×900 dimensions,
/// and the shell DataContext binds to a populated MatrixShellViewModel.
/// </summary>
public sealed class HeadlessAppFixture
{
    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<App>()
            .UseHeadless(new AvaloniaHeadlessPlatformOptions());
}

public sealed class HeadlessAppSmokeTests
{
    [AvaloniaFact]
    public void MainWindow_Opens_At_PlanSpec_Dimensions_With_Shell_Bound()
    {
        var vm = App.Services!.GetService(typeof(MainWindowViewModel)) as MainWindowViewModel;
        Assert.NotNull(vm);

        var window = new MainWindow { DataContext = vm };
        window.Show();

        try
        {
            Assert.Equal(1400, window.Width);
            Assert.Equal(900, window.Height);
            Assert.Equal(1200, window.MinWidth);
            Assert.Equal(700, window.MinHeight);
            Assert.NotNull(vm!.Shell);
            Assert.NotNull(vm.Shell.DeckerVm);
            Assert.NotNull(vm.Shell.ConnectVm);
            Assert.NotNull(vm.Shell.HostVm);
            Assert.NotNull(vm.Shell.CombatVm);
            Assert.NotNull(vm.Shell.SheafVm);
            Assert.NotNull(vm.Shell.LogVm);
        }
        finally
        {
            window.Close();
        }
    }
}
