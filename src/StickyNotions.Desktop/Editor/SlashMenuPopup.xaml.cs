using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using StickyNotions.Domain.Editing;

namespace StickyNotions.Desktop.Editor;

/// <summary>Lista de blocos aberta por "/". O foco permanece no editor (F06-30 a F06-34).</summary>
internal sealed partial class SlashMenuPopup : Popup
{
    private readonly BlockEditor _editor;

    /// <summary>O usuário fechou com Esc; só volta a abrir em outro comando.</summary>
    private bool _isDismissed;

    public SlashMenuPopup(BlockEditor editor)
    {
        InitializeComponent();
        _editor = editor;
        PlacementTarget = editor;
        editor.StateUpdated += (_, _) => Refresh();
        editor.KeyIntercepting += OnEditorKey;
        editor.LostKeyboardFocus += (_, _) => IsOpen = false;
    }

    internal IEnumerable<SlashMenuItem> VisibleItems => List.Items.Cast<SlashMenuItem>();

    private void Refresh()
    {
        if (SlashMenu.GetQuery(_editor.State) is not { } query)
        {
            _isDismissed = false;
            IsOpen = false;
            return;
        }

        var items = SlashMenu.Search(query);
        if (_isDismissed || items.Count == 0)
        {
            IsOpen = false;
            return;
        }

        if (!VisibleItems.SequenceEqual(items))
        {
            List.ItemsSource = items;
            List.SelectedIndex = 0;
        }

        if (!IsOpen && _editor.CaretRect is { IsEmpty: false } caret)
        {
            PlacementRectangle = new Rect(caret.X, caret.Y, 1, caret.Height);
            List.SelectedIndex = 0;
            IsOpen = true;
        }
    }

    private void OnEditorKey(object sender, KeyEventArgs e)
    {
        if (!IsOpen)
        {
            return;
        }

        switch (e.Key)
        {
            case Key.Down:
                Select(List.SelectedIndex + 1);
                break;
            case Key.Up:
                Select(List.SelectedIndex - 1);
                break;
            case Key.Enter or Key.Tab:
                Apply((SlashMenuItem)List.SelectedItem);
                break;
            case Key.Escape:
                _isDismissed = true;
                IsOpen = false;
                break;
            default:
                return;
        }

        e.Handled = true;
    }

    private void Select(int index)
    {
        List.SelectedIndex = (index + List.Items.Count) % List.Items.Count;
        List.ScrollIntoView(List.SelectedItem);
    }

    private void OnItemClick(object sender, MouseButtonEventArgs e)
    {
        Apply((SlashMenuItem)((FrameworkElement)sender).DataContext);
        e.Handled = true;
    }

    private void Apply(SlashMenuItem item)
    {
        IsOpen = false;
        _editor.Execute(state => SlashMenu.Apply(state, item));
    }
}
