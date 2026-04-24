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
}
