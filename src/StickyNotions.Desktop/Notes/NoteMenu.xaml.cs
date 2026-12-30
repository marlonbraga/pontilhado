using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace StickyNotions.Desktop.Notes;

/// <summary>Menu "⋯". O contexto de dados é um <see cref="NoteMenuViewModel"/>.</summary>
internal sealed partial class NoteMenu : Popup
{
    public NoteMenu()
    {
        InitializeComponent();
        DataContextChanged += (_, e) =>
        {
            if (e.OldValue is NoteMenuViewModel previous)
            {
                previous.CloseRequested -= OnCloseRequested;
            }

            if (e.NewValue is NoteMenuViewModel current)
            {
                current.CloseRequested += OnCloseRequested;
            }
        };
    }

    public void OpenAt(UIElement target)
    {
        (DataContext as NoteMenuViewModel)?.Reset();
        PlacementTarget = target;
        IsOpen = true;
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.Key == Key.Escape)
        {
            IsOpen = false;
            e.Handled = true;
        }
    }

    private void OnCloseRequested(object? sender, EventArgs e) => IsOpen = false;
}
