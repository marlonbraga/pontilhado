using StickyNotions.Domain.Documents;
using StickyNotions.Domain.Markdown;

namespace StickyNotions.Domain.Editing;

/// <summary>Copiar e colar (F06-25 e F06-26).</summary>
public static class ClipboardCommands
{
    /// <summary>Conteúdo selecionado. Um pedaço de um único bloco é copiado como texto, sem o tipo do bloco.</summary>
    public static NoteDocument Extract(EditorState state)
    {
        var isSingleBlock = state.Selection.Start.Block == state.Selection.End.Block;
        return NoteDocument.Create(state.SelectedRanges().Select(range =>
        {
            var block = state.Document.Blocks[range.Index];
            var text = block.Text.Slice(range.Start, range.End);
            return isSingleBlock ? new Block(BlockType.Text, text) : block with { Text = text };
        }));
    }

    /// <summary>Cola texto externo, interpretando Markdown.</summary>
    public static EditorState Paste(EditorState state, string text)
    {
        if (state.CurrentBlock.Type == BlockType.Code)
        {
            return PastePlain(state, text);
        }

        var address = text.Trim();
        if (!StyleCommands.IsWebAddress(address))
        {
            return TextCommands.InsertBlocks(state, MarkdownReader.Read(text).Blocks);
        }

        return state.Selection.IsEmpty
            ? TextCommands.InsertBlocks(state, [new Block(BlockType.Text, RichText.From(address, new TextFormat(InlineStyle.None, address)))])
            : StyleCommands.SetLink(state, address);
    }

    public static EditorState PastePlain(EditorState state, string text) =>
        TextCommands.InsertBlocks(state, MarkdownReader.ReadPlain(text).Blocks);
}
