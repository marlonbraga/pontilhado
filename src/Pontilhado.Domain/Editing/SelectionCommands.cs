using Pontilhado.Domain.Documents;

namespace Pontilhado.Domain.Editing;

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

    /// <summary>Conteúdo selecionado, como blocos independentes.</summary>
    public static NoteDocument Extract(EditorState state) => NoteDocument.Create(state.SelectedRanges().Select(range =>
    {
        var block = state.Document.Blocks[range.Index];
        return block with { Text = block.Text.Slice(range.Start, range.End) };
    }));

    private static TextSelection WholeDocument(NoteDocument document) =>
        new(new TextPosition(0, 0), new TextPosition(document.Blocks.Count - 1, document.Blocks[^1].Text.Length));
}
