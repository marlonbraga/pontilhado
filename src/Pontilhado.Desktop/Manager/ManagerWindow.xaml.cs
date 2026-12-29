using System.Windows;

namespace Pontilhado.Desktop.Manager;

/// <summary>Tela que reúne todos os post-its (F08).</summary>
internal sealed partial class ManagerWindow : Window
{
    public ManagerWindow(ManagerViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        Loaded += (_, _) => SearchBox.Focus();
        Closed += (_, _) => viewModel.Dispose();
    }

    private void OnCardMenuClick(object sender, RoutedEventArgs e)
    {
        var button = (FrameworkElement)sender;
        CardMenu.DataContext = ((NoteCardViewModel)button.DataContext).Menu;
        CardMenu.OpenAt(button);
    }
}
