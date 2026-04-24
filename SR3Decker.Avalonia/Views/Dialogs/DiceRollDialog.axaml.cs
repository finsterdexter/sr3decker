using Avalonia.Controls;
using SR3Decker.Avalonia.ViewModels.Dialogs;

namespace SR3Decker.Avalonia.Views.Dialogs;

public partial class DiceRollDialog : Window
{
    public DiceRollDialog()
    {
        InitializeComponent();
    }

    public DiceRollDialog(DiceRollDialogViewModel vm) : this()
    {
        DataContext = vm;
        vm.Closed += (_, _) => Close(vm.Outcome);
    }
}
