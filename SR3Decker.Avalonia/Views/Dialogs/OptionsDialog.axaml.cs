using Avalonia.Controls;
using SR3Decker.Avalonia.ViewModels.Dialogs;

namespace SR3Decker.Avalonia.Views.Dialogs;

public partial class OptionsDialog : Window
{
    public OptionsDialog()
    {
        InitializeComponent();
    }

    public OptionsDialog(OptionsDialogViewModel vm) : this()
    {
        DataContext = vm;
        vm.Closed += (_, _) => Close();
    }
}
