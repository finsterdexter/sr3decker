using Avalonia.Controls;
using Avalonia.Interactivity;
using SR3Decker.Avalonia.ViewModels.Tabs;

namespace SR3Decker.Avalonia.Views.Tabs;

public partial class DeckerTabView : UserControl
{
    public DeckerTabView()
    {
        InitializeComponent();
    }

    private void OnAddProgramClicked(object? sender, RoutedEventArgs e)
    {
        if (DataContext is DeckerTabViewModel vm)
        {
            vm.AddProgram();
        }
    }

    private void OnRemoveProgramClicked(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: SR3Decker.Data.Programs.Program program } && DataContext is DeckerTabViewModel vm)
        {
            vm.RemoveProgram(program);
        }
    }
}
