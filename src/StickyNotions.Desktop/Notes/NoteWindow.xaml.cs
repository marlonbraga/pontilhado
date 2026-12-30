using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using StickyNotions.Desktop.Shell;
using StickyNotions.Domain.Notes;

namespace StickyNotions.Desktop.Notes;

/// <summary>Janela de um post-it (F02).</summary>
internal sealed partial class NoteWindow : Window
{
    private readonly NoteViewModel _viewModel;
    private bool _canClose;

    public NoteWindow(NoteViewModel viewModel, NoteBounds bounds)
    {
        InitializeComponent();
        _viewModel = viewModel;
        DataContext = viewModel;
        (Left, Top, Width, Height) = (bounds.Left, bounds.Top, bounds.Width, bounds.Height);

        Editor.TextArea.Theme = viewModel.Theme;
        Editor.TextArea.Load(viewModel.Note.Document);
        Editor.TextArea.ContentEdited += (_, _) => viewModel.SetDocument(Editor.TextArea.State.Document);
        viewModel.PropertyChanged += OnViewModelChanged;

        SourceInitialized += (_, _) => ApplyWindowStyle();
        LocationChanged += (_, _) => SaveBounds();
        SizeChanged += (_, _) => SaveBounds();
        StateChanged += (_, _) => WindowState = WindowState.Normal;
    }

    /// <summary>Traz para a frente com o cursor pronto para digitar (F01-01).</summary>
    public void FocusEditor()
    {
        Activate();
        Editor.TextArea.Focus();
        Editor.TextArea.MoveCaretToEnd();
    }

    /// <summary>Fecha de verdade. Fechar por Alt+F4 apenas esconde (F01-09).</summary>
    public void CloseForReal()
    {
        _canClose = true;
        Close();
    }

    protected override void OnClosing(CancelEventArgs e)
    {
        base.OnClosing(e);
        if (!_canClose)
        {
            e.Cancel = true;
            Dispatcher.BeginInvoke(_viewModel.Hide);
        }
    }

    private void OnViewModelChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(NoteViewModel.Theme) && Editor.TextArea.Theme != _viewModel.Theme)
        {
            Editor.TextArea.Theme = _viewModel.Theme;
            ApplyWindowStyle();
        }
    }

    private void ApplyWindowStyle() => WindowStyling.ApplyNoteStyle(this, _viewModel.Theme.DotColor);

    private void SaveBounds()
    {
        if (IsLoaded && WindowState == WindowState.Normal)
        {
            _viewModel.SetBounds(new NoteBounds(Left, Top, ActualWidth, ActualHeight));
        }
    }

    private void OnHeaderMouseDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ButtonState == MouseButtonState.Pressed)
        {
            DragMove();
        }
    }

    private void OnMenuClick(object sender, RoutedEventArgs e) => Menu.OpenAt(MenuButton);
}
