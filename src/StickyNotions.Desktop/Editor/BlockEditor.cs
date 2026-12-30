using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Threading;
using StickyNotions.Desktop.Themes;
using StickyNotions.Domain.Documents;
using StickyNotions.Domain.Editing;
using TextSelection = StickyNotions.Domain.Editing.TextSelection;

namespace StickyNotions.Desktop.Editor;

/// <summary>
/// Área de escrita. Traduz teclado e mouse em comandos do domínio e desenha o estado resultante:
/// quem decide o que acontece é o <see cref="EditorSession"/>, não o <see cref="RichTextBox"/>.
/// </summary>
internal sealed class BlockEditor : RichTextBox
{
    private readonly DocumentView _view;
    private EditorSession _session;
    private EditorState _lastRendered = EditorState.Empty;

    /// <summary>Verdadeiro enquanto o controle é atualizado a partir do modelo, para ignorar os eventos que isso causa.</summary>
    private bool _isRendering;

    public BlockEditor()
    {
        IsUndoEnabled = false;
        AcceptsTab = true;
        AllowDrop = false;
        IsInactiveSelectionHighlightEnabled = true;
        ContextMenu = null;
        BorderThickness = new Thickness(0);
        Background = null;
        FocusVisualStyle = null;
        VerticalScrollBarVisibility = ScrollBarVisibility.Auto;
        Document = new FlowDocument { PagePadding = new Thickness(0) };
        Document.Blocks.Clear();
        _view = new DocumentView(Document, NoteTheme.Of(default));
        _session = new EditorSession(NoteDocument.Empty);
        _session.StateChanged += OnStateChanged;
        Render();

        CommandBindings.Add(new CommandBinding(ApplicationCommands.Copy, (_, _) => Copy()));
        CommandBindings.Add(new CommandBinding(ApplicationCommands.Cut, (_, _) => Cut()));
        CommandBindings.Add(new CommandBinding(ApplicationCommands.Paste, (_, _) => Paste()));
        CommandBindings.Add(new CommandBinding(ApplicationCommands.Undo, (_, _) => _session.Undo()));
        CommandBindings.Add(new CommandBinding(ApplicationCommands.Redo, (_, _) => _session.Redo()));
    }

    /// <summary>O conteúdo mudou por ação do usuário.</summary>
    public event EventHandler? ContentEdited;

    /// <summary>O conteúdo ou a seleção mudou.</summary>
    public event EventHandler? StateUpdated;

    /// <summary>Dá a quem hospeda o editor a chance de tratar uma tecla antes (menu "/").</summary>
    public event KeyEventHandler? KeyIntercepting;

    public EditorState State => _session.State;

    public IReadOnlyList<RenderedBlock> RenderedBlocks => _view.Items;

    public NoteTheme Theme
    {
        get => _view.Theme;
        set
        {
            Foreground = value.Foreground;
            CaretBrush = value.Foreground;
            RenderWith(() => _view.SetTheme(value, State.Document));
        }
    }

    public void Load(NoteDocument document)
    {
        _session.StateChanged -= OnStateChanged;
        _session = new EditorSession(document);
        _session.StateChanged += OnStateChanged;
        Render();
        StateUpdated?.Invoke(this, EventArgs.Empty);
    }

    public void Execute(Func<EditorState, EditorState> command) => _session.Execute(command);

    public void MoveCaretToEnd()
    {
        var last = _view.Items[^1];
        Execute(state => state with { Selection = TextSelection.At(last.Index, last.Block.Text.Length) });
    }

    public new void Copy()
    {
        if (!State.Selection.IsEmpty)
        {
            RichClipboard.TryCopy(ClipboardCommands.Extract(State));
        }
    }

    public new void Cut()
    {
        if (!State.Selection.IsEmpty && RichClipboard.TryCopy(ClipboardCommands.Extract(State)))
        {
            Execute(TextCommands.DeleteSelection);
        }
    }

    public new void Paste()
    {
        if (RichClipboard.Read() is not { } content)
        {
            return;
        }

        Execute(state => content.Document is { } document && state.CurrentBlock.Type != BlockType.Code
            ? TextCommands.InsertBlocks(state, document.Blocks)
            : ClipboardCommands.Paste(state, content.Text));
    }

    /// <summary>Retângulo do cursor em relação ao editor.</summary>
    public Rect CaretRect => CaretPosition.GetCharacterRect(LogicalDirection.Backward);

    protected override void OnPreviewTextInput(TextCompositionEventArgs e)
    {
        base.OnPreviewTextInput(e);

        // Composições de IME escrevem direto no controle; o resultado é lido em OnTextChanged.
        if (e.Handled || e.TextComposition is FrameworkTextComposition || e.Text.Length == 0 || char.IsControl(e.Text[0]))
        {
            return;
        }

        _session.Type(e.Text);
        e.Handled = true;
    }

    protected override void OnPreviewKeyDown(KeyEventArgs e)
    {
        KeyIntercepting?.Invoke(this, e);
        if (!e.Handled)
        {
            e.Handled = HandleKey(e.Key == Key.System ? e.SystemKey : e.Key, e.KeyboardDevice.Modifiers);
        }

        base.OnPreviewKeyDown(e);
    }

    protected override void OnPreviewMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        if (Keyboard.Modifiers == ModifierKeys.Control && LinkAt(e.GetPosition(this)) is { } link)
        {
            OpenLink(link);
            e.Handled = true;
        }

        base.OnPreviewMouseLeftButtonDown(e);
    }

    protected override void OnTextChanged(TextChangedEventArgs e)
    {
        base.OnTextChanged(e);
        if (_isRendering || _view is null)
        {
            return;
        }

        if (_view.ReadBack(State.Document) is { } document)
        {
            _session.AcceptExternalChange(new EditorState(document, ReadSelection()));
        }
        else
        {
            // Mudança de estrutura fora do modelo: o modelo prevalece.
            RenderWith(() => _view.SetTheme(Theme, State.Document));
        }

        ContentEdited?.Invoke(this, EventArgs.Empty);
        StateUpdated?.Invoke(this, EventArgs.Empty);
    }

    protected override void OnSelectionChanged(RoutedEventArgs e)
    {
        base.OnSelectionChanged(e);
        if (!_isRendering && _view is not null)
        {
            _session.Select(ReadSelection());
            StateUpdated?.Invoke(this, EventArgs.Empty);
        }
    }

    internal bool HandleKey(Key key, ModifierKeys modifiers)
    {
        // AltGr chega como Ctrl+Alt. No teclado brasileiro ele digita ¹, ² e ³, que não podem virar atalho.
        if (modifiers.HasFlag(ModifierKeys.Alt) && Keyboard.IsKeyDown(Key.RightAlt))
        {
            return false;
        }

        // O RichTextBox trata espaço como comando, sem passar por OnPreviewTextInput.
        if (key == Key.Space && modifiers is ModifierKeys.None or ModifierKeys.Shift)
        {
            _session.Type(" ");
            return true;
        }

        switch (modifiers, key)
        {
            case (ModifierKeys.Control, Key.Z):
                _session.Undo();
                return true;
            case (ModifierKeys.Control, Key.Y):
            case (ModifierKeys.Control | ModifierKeys.Shift, Key.Z):
                _session.Redo();
                return true;
            case (ModifierKeys.Control | ModifierKeys.Shift, Key.V):
                PastePlain();
                return true;
        }

        if (KeyMap.Find(modifiers, key) is { } command)
        {
            Execute(command);
            return true;
        }

        return modifiers.HasFlag(ModifierKeys.Control) && !modifiers.HasFlag(ModifierKeys.Alt) && !KeyMap.IsNative(key);
    }

    private void PastePlain()
    {
        if (RichClipboard.Read() is { } content)
        {
            Execute(state => ClipboardCommands.PastePlain(state, content.Text));
        }
    }

    private void OnStateChanged(object? sender, EventArgs e)
    {
        var before = _lastRendered;
        Render();
        if (!State.Document.Equals(before.Document))
        {
            ContentEdited?.Invoke(this, EventArgs.Empty);
        }

        StateUpdated?.Invoke(this, EventArgs.Empty);

        // Marcar uma tarefa com o mouse não move o cursor e, portanto, não deve rolar o texto até ele.
        if (State.Selection != before.Selection)
        {
            Dispatcher.BeginInvoke(ScrollCaretIntoView, DispatcherPriority.Loaded);
        }
    }

    private void Render() => RenderWith(() => _view.Render(State.Document));

    private void RenderWith(Action draw)
    {
        _isRendering = true;
        BeginChange();
        try
        {
            draw();
            Selection.Select(_view.ToPointer(State.Selection.Anchor), _view.ToPointer(State.Selection.Focus));
        }
        finally
        {
            EndChange();
            _isRendering = false;
        }

        _lastRendered = State;
    }

    private TextSelection ReadSelection()
    {
        var focus = _view.ToPosition(CaretPosition);
        var (start, end) = (_view.ToPosition(Selection.Start), _view.ToPosition(Selection.End));
        return new TextSelection(focus == start ? end : start, focus);
    }

    private void ScrollCaretIntoView()
    {
        var caret = CaretRect;
        if (caret.IsEmpty)
        {
            return;
        }

        if (caret.Top < 0)
        {
            ScrollToVerticalOffset(VerticalOffset + caret.Top);
        }
        else if (caret.Bottom > ViewportHeight)
        {
            ScrollToVerticalOffset(VerticalOffset + caret.Bottom - ViewportHeight);
        }
    }

    private string? LinkAt(Point point)
    {
        if (GetPositionFromPoint(point, snapToText: false) is not { } pointer)
        {
            return null;
        }

        var position = _view.ToPosition(pointer);
        return State.Document.Blocks[position.Block].Text.FormatAt(position.Offset).Link;
    }

    private static void OpenLink(string link)
    {
        // Verificado de novo porque o arquivo do post-it pode ter sido editado fora do aplicativo.
        if (StyleCommands.TryNormalizeLink(link, out var safe))
        {
            using var process = Process.Start(new ProcessStartInfo(safe) { UseShellExecute = true });
        }
    }
}
