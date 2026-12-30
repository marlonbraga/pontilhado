using StickyNotions.Domain.Documents;

namespace StickyNotions.Domain.Editing;

public static class SelectionCommands
{
    /// <summary>Ctrl+A: primeiro o bloco, depois tudo (F06-24).</summary>
    public static EditorState SelectAll(EditorState state)
    {
        var index = state.Selection.Focus.Block;
        var wholeBlock = new TextSelection(new TextPosition(index, 0), new TextPosition(index, state.CurrentBlock.Text.Length));
        var alreadySelected = state.Selection.Start <= wholeBlock.Start && state.Selection.End >= wholeBlock.End;
        return state with { Selection = alreadySelected ? WholeDocument(state.Document) : wholeBlock, TypingFormat = null };
    }

    private static TextSelection WholeDocument(NoteDocument document) =>
        new(new TextPosition(0, 0), new TextPosition(document.Blocks.Count - 1, document.Blocks[^1].Text.Length));
}
