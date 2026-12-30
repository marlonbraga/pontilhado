using System.Windows;

namespace StickyNotions.Desktop.Manager;

/// <summary>Tela que reúne todos os post-its (F08).</summary>
internal sealed partial class ManagerWindow : Window
{
    public ManagerWindow(ManagerViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        Loaded += (_, _) => SearchBox.Focus();

        // Post-its ficam acima das janelas comuns; sem isto cobririam o gerenciador (F08-11).
        Activated += (_, _) => Topmost = true;
        Deactivated += (_, _) => Topmost = false;
        Closed += (_, _) => viewModel.Dispose();
    }

    private void OnCardMenuClick(object sender, RoutedEventArgs e)
    {
        var button = (FrameworkElement)sender;
        CardMenu.DataContext = ((NoteCardViewModel)button.DataContext).Menu;
        CardMenu.OpenAt(button);
    }
}
