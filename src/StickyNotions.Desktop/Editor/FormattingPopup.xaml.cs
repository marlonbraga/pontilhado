using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Threading;
using StickyNotions.Domain.Documents;
using StickyNotions.Domain.Editing;

namespace StickyNotions.Desktop.Editor;

/// <summary>Menu do botão direito: formatação e área de transferência (F07) e edição de link (F06-05).</summary>
internal sealed partial class FormattingPopup : Popup
{
    private readonly BlockEditor _editor;

    public FormattingPopup(BlockEditor editor)
    {
        InitializeComponent();
        _editor = editor;
        PlacementTarget = editor;
        editor.KeyIntercepting += OnEditorKey;

        // O clique direito nunca chega ao RichTextBox, que desfaria a seleção (F07-01).
        editor.PreviewMouseRightButtonDown += (_, e) =>
        {
            editor.Focus();
            if (editor.State.Selection.IsEmpty && editor.GetPositionFromPoint(e.GetPosition(editor), snapToText: true) is { } pointer)
            {
                editor.CaretPosition = pointer;
            }

            e.Handled = true;
        };
        editor.PreviewMouseRightButtonUp += (_, e) =>
        {
            ShowActions(new Rect(e.GetPosition(editor), new Size(1, 1)));
            e.Handled = true;
        };
        editor.ContextMenuOpening += (_, e) =>
        {
            // Tecla de menu do teclado: abre junto ao cursor de texto.
            ShowActions(editor.CaretRect);
            e.Handled = true;
        };
    }

    internal void ShowActions(Rect target)
    {
        var hasSelection = !_editor.State.Selection.IsEmpty;
        foreach (var button in Styles.Children.OfType<ToggleButton>())
        {
            button.IsChecked = StyleCommands.IsActive(_editor.State, (InlineStyle)button.Tag);
        }

        Styles.Visibility = Separator.Visibility = CutButton.Visibility = CopyButton.Visibility = VisibleWhen(hasSelection);
        SelectAllButton.Visibility = VisibleWhen(!hasSelection);
        Show(target, isLink: false);
    }

    internal void ShowLink()
    {
        if (_editor.State.Selection.IsEmpty)
        {
            return;
        }

        LinkBox.Text = StyleCommands.CurrentLink(_editor.State) ?? string.Empty;
        Show(_editor.CaretRect, isLink: true);
        Dispatcher.BeginInvoke(
            () =>
            {
                Keyboard.Focus(LinkBox);
                LinkBox.SelectAll();
            },
            DispatcherPriority.Input);
    }

    private static Visibility VisibleWhen(bool condition) => condition ? Visibility.Visible : Visibility.Collapsed;

    private void Show(Rect target, bool isLink)
    {
        Actions.Visibility = VisibleWhen(!isLink);
        LinkPanel.Visibility = VisibleWhen(isLink);
        IsOpen = false;
        PlacementRectangle = target;
        IsOpen = true;
    }

    private void OnEditorKey(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.K && e.KeyboardDevice.Modifiers == ModifierKeys.Control)
        {
            ShowLink();
            e.Handled = true;
        }
        else if (IsOpen && e.Key == Key.Escape)
        {
            IsOpen = false;
            e.Handled = true;
        }
    }

    private void OnStyleClick(object sender, RoutedEventArgs e) =>
        Run(() => _editor.Execute(state => StyleCommands.Toggle(state, (InlineStyle)((FrameworkElement)sender).Tag)));

    private void OnLinkClick(object sender, RoutedEventArgs e) => ShowLink();

    private void OnCutClick(object sender, RoutedEventArgs e) => Run(_editor.Cut);

    private void OnCopyClick(object sender, RoutedEventArgs e) => Run(_editor.Copy);

    private void OnPasteClick(object sender, RoutedEventArgs e) => Run(_editor.Paste);

    private void OnSelectAllClick(object sender, RoutedEventArgs e) =>
        Run(() => _editor.Execute(state => SelectionCommands.SelectAll(SelectionCommands.SelectAll(state))));

    private void OnLinkConfirm(object sender, RoutedEventArgs e) => ConfirmLink();

    private void OnLinkKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            ConfirmLink();
            e.Handled = true;
        }
        else if (e.Key == Key.Escape)
        {
            Run(() => { });
            e.Handled = true;
        }
    }

    private void ConfirmLink()
    {
        var address = LinkBox.Text.Trim();
        if (address.Length > 0 && !StyleCommands.TryNormalizeLink(address, out _))
        {
            LinkBox.SelectAll();
            return;
        }

        Run(() => _editor.Execute(state => StyleCommands.SetLink(state, address)));
    }

    private void Run(Action action)
    {
        IsOpen = false;
        action();
        _editor.Focus();
    }
}
