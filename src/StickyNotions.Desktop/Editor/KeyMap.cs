using System.Windows.Input;
using StickyNotions.Domain.Documents;
using StickyNotions.Domain.Editing;

namespace StickyNotions.Desktop.Editor;

/// <summary>Atalhos de teclado que executam comandos do domínio (F06).</summary>
internal static class KeyMap
{
    private const ModifierKeys Ctrl = ModifierKeys.Control;
    private const ModifierKeys CtrlShift = ModifierKeys.Control | ModifierKeys.Shift;
    private const ModifierKeys CtrlAlt = ModifierKeys.Control | ModifierKeys.Alt;

    private static readonly Dictionary<(ModifierKeys, Key), Func<EditorState, EditorState>> Commands = new()
    {
        [(ModifierKeys.None, Key.Enter)] = TextCommands.SplitBlock,
        [(ModifierKeys.Shift, Key.Enter)] = TextCommands.InsertLineBreak,
        [(ModifierKeys.None, Key.Back)] = TextCommands.DeleteBackward,
        [(ModifierKeys.Shift, Key.Back)] = TextCommands.DeleteBackward,
        [(Ctrl, Key.Back)] = TextCommands.DeleteWordBackward,
        [(ModifierKeys.None, Key.Delete)] = TextCommands.DeleteForward,
        [(Ctrl, Key.Delete)] = TextCommands.DeleteWordForward,
        [(ModifierKeys.None, Key.Tab)] = BlockCommands.Indent,
        [(ModifierKeys.Shift, Key.Tab)] = BlockCommands.Outdent,
        [(Ctrl, Key.A)] = SelectionCommands.SelectAll,
        [(Ctrl, Key.B)] = Style(InlineStyle.Bold),
        [(Ctrl, Key.I)] = Style(InlineStyle.Italic),
        [(Ctrl, Key.U)] = Style(InlineStyle.Underline),
        [(Ctrl, Key.E)] = Style(InlineStyle.Code),
        [(CtrlShift, Key.S)] = Style(InlineStyle.Strikethrough),
        [(CtrlShift, Key.H)] = Style(InlineStyle.Highlight),
        [(Ctrl, Key.Enter)] = BlockCommands.Activate,
        [(Ctrl, Key.D)] = BlockCommands.Duplicate,
        [(CtrlShift, Key.Up)] = BlockCommands.MoveUp,
        [(CtrlShift, Key.Down)] = BlockCommands.MoveDown,
    };

    private static readonly BlockType[] TypesByNumber =
    [
        BlockType.Text, BlockType.Heading1, BlockType.Heading2, BlockType.Heading3, BlockType.ToDo,
        BlockType.BulletedList, BlockType.NumberedList, BlockType.Toggle, BlockType.Code,
    ];

    static KeyMap()
    {
        for (var number = 0; number < TypesByNumber.Length; number++)
        {
            var type = TypesByNumber[number];
            EditorState SetType(EditorState state) => BlockCommands.SetType(state, type);
            Commands[(CtrlShift, Key.D0 + number)] = SetType;
            Commands[(CtrlAlt, Key.D0 + number)] = SetType;
        }
    }

    public static Func<EditorState, EditorState>? Find(ModifierKeys modifiers, Key key) => Commands.GetValueOrDefault((modifiers, key));

    /// <summary>
    /// Teclas com Ctrl que o controle pode tratar sozinho: navegação e comandos com implementação própria no editor.
    /// As demais são bloqueadas, porque o RichTextBox tem atalhos de formatação que o modelo não conhece.
    /// </summary>
    public static bool IsNative(Key key) => key is
        Key.Left or Key.Right or Key.Up or Key.Down or Key.Home or Key.End or Key.PageUp or Key.PageDown or Key.Insert
        or Key.C or Key.X or Key.V
        or Key.LeftCtrl or Key.RightCtrl or Key.LeftShift or Key.RightShift;

    private static Func<EditorState, EditorState> Style(InlineStyle style) => state => StyleCommands.Toggle(state, style);
}
