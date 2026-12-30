using System.Globalization;
using StickyNotions.Domain.Documents;

namespace StickyNotions.Domain.Editing;

/// <summary>Comandos que inserem e removem texto.</summary>
public static class TextCommands
{
    private const string CodeIndentation = "  ";

    public static EditorState InsertText(EditorState state, string text)
    {
        var format = state.EffectiveTypingFormat;
        state = DeleteSelection(state);
        var (index, offset) = state.Selection.Focus;
        var block = state.CurrentBlock;

        if (block.Type == BlockType.Divider)
        {
            // Divisor não tem texto: o que for digitado nele vai para um novo bloco abaixo.
            var below = new Block(BlockType.Text, RichText.From(text), block.Indent);
            return EditorState.At(state.Document.Splice(index + 1, 0, below), index + 1, text.Length);
        }

        if (block.Type == BlockType.Code)
        {
            format = TextFormat.Plain;
        }

        var updated = block with { Text = block.Text.Insert(offset, RichText.From(text, format)) };
        return EditorState.At(state.Document.Replace(index, updated), index, offset + text.Length) with
        {
            TypingFormat = state.TypingFormat is null ? null : format,
        };
    }

    public static EditorState InsertLineBreak(EditorState state) => InsertText(state, "\n");

    public static EditorState DeleteSelection(EditorState state)
    {
        if (state.Selection.IsEmpty)
        {
            return state;
        }

        var (start, end) = (state.Selection.Start, state.Selection.End);
        var first = state.Document.Blocks[start.Block];
        var last = state.Document.Blocks[end.Block];
        var text = first.Text.Slice(0, start.Offset).Append(last.Text.Slice(end.Offset, last.Text.Length));
        var document = state.Document.Splice(start.Block, end.Block - start.Block + 1, WithText(first, text));
        return EditorState.At(document, start.Block, start.Offset) with { TypingFormat = state.TypingFormat };
    }

    /// <summary>Backspace (F05-33).</summary>
    public static EditorState DeleteBackward(EditorState state)
    {
        if (!state.Selection.IsEmpty)
        {
            return DeleteSelection(state);
        }

        var (index, offset) = state.Selection.Focus;
        if (offset > 0)
        {
            var start = offset - LengthOfElementBefore(state.CurrentBlock.Text.PlainText, offset);
            return RemoveRange(state, index, start, offset);
        }

        if (state.CurrentBlock.Type != BlockType.Text)
        {
            return EditorState.At(state.Document.Replace(index, state.CurrentBlock.ConvertTo(BlockType.Text)), index, 0);
        }

        if (state.CurrentBlock.Indent > 0)
        {
            return BlockCommands.Outdent(state);
        }

        return index == 0 ? state : JoinWithPrevious(state, index);
    }

    public static EditorState DeleteForward(EditorState state)
    {
        if (!state.Selection.IsEmpty)
        {
            return DeleteSelection(state);
        }

        var (index, offset) = state.Selection.Focus;
        var text = state.CurrentBlock.Text;
        if (offset < text.Length)
        {
            var length = StringInfo.GetNextTextElementLength(text.PlainText, offset);
            return RemoveRange(state, index, offset, offset + length);
        }

        if (index == state.Document.Blocks.Count - 1)
        {
            return state;
        }

        // O próximo bloco está escondido: revela antes de permitir juntar, para não alterar algo invisível.
        return state.CurrentBlock.IsCollapsed && state.Document.SubtreeEnd(index) > index + 1
            ? BlockCommands.ToggleCollapsed(state, index)
            : JoinWithPrevious(state, index + 1);
    }

    /// <summary>Apaga do cursor até o limite de palavra anterior (Ctrl+Backspace).</summary>
    public static EditorState DeleteWordBackward(EditorState state)
    {
        var (index, offset) = state.Selection.Focus;
        if (!state.Selection.IsEmpty || offset == 0)
        {
            return DeleteBackward(state);
        }

        var text = state.CurrentBlock.Text.PlainText;
        var start = offset;
        while (start > 0 && char.IsWhiteSpace(text[start - 1]))
        {
            start--;
        }

        if (start > 0)
        {
            var isWord = char.IsLetterOrDigit(text[start - 1]);
            while (start > 0 && !char.IsWhiteSpace(text[start - 1]) && char.IsLetterOrDigit(text[start - 1]) == isWord)
            {
                start--;
            }
        }

        return RemoveRange(state, index, start, offset);
    }

    /// <summary>Apaga do cursor até o começo da próxima palavra (Ctrl+Delete).</summary>
    public static EditorState DeleteWordForward(EditorState state)
    {
        var (index, offset) = state.Selection.Focus;
        var text = state.CurrentBlock.Text.PlainText;
        if (!state.Selection.IsEmpty || offset == text.Length)
        {
            return DeleteForward(state);
        }

        var end = offset;
        while (end < text.Length && !char.IsWhiteSpace(text[end]))
        {
            end++;
        }

        while (end < text.Length && char.IsWhiteSpace(text[end]))
        {
            end++;
        }

        return RemoveRange(state, index, offset, end);
    }

    /// <summary>Enter (F05-30, F05-31 e F05-38).</summary>
    public static EditorState SplitBlock(EditorState state)
    {
        state = DeleteSelection(state);
        var (index, offset) = state.Selection.Focus;
        var block = state.CurrentBlock;

        if (block.Type == BlockType.Code)
        {
            return SplitCode(state, index, offset);
        }

        if (block.Text.Length == 0 && (block.IsListItem || block.Indent > 0))
        {
            return block.Indent > 0
                ? BlockCommands.Outdent(state)
                : EditorState.At(state.Document.Replace(index, block.ConvertTo(BlockType.Text)), index, 0);
        }

        if (block.Type == BlockType.Divider)
        {
            return EditorState.At(state.Document.Splice(index + 1, 0, Block.Empty with { Indent = block.Indent }), index + 1, 0);
        }

        if (offset == 0 && block.Text.Length > 0)
        {
            // Enter no início empurra o bloco inteiro para baixo, sem mudar o tipo dele.
            var above = block with { Text = RichText.Empty, IsChecked = false, IsCollapsed = false };
            above = block.IsListItem ? above : above.ConvertTo(BlockType.Text);
            return EditorState.At(state.Document.Splice(index, 0, above), index + 1, 0);
        }

        var head = block with { Text = block.Text.Slice(0, offset) };
        var tail = block.Text.Slice(offset, block.Text.Length);
        var opensChild = block is { Type: BlockType.Toggle, IsCollapsed: false };
        var next = new Block(
            block.IsListItem && !opensChild ? block.Type : BlockType.Text,
            tail,
            opensChild ? block.Indent + 1 : block.Indent);

        // Um toggle recolhido ganha um irmão depois dos itens que esconde.
        var insertAt = block.IsCollapsed ? state.Document.SubtreeEnd(index) : index + 1;
        var document = state.Document.Splice(insertAt, 0, next).Replace(index, head);
        return EditorState.At(document, insertAt, 0);
    }

    /// <summary>Insere blocos na posição do cursor, juntando as pontas com o texto existente (colar).</summary>
    public static EditorState InsertBlocks(EditorState state, IReadOnlyList<Block> blocks)
    {
        if (blocks.Count == 0)
        {
            return state;
        }

        state = DeleteSelection(state);
        if (state.CurrentBlock.Type == BlockType.Code)
        {
            return InsertText(state, string.Join('\n', blocks.Select(block => block.Text.PlainText)));
        }

        var (index, offset) = state.Selection.Focus;
        var current = state.CurrentBlock;
        var pasted = blocks.Select(block => block with { Indent = block.Indent + current.Indent }).ToList();
        var tail = current.Text.Slice(offset, current.Text.Length);

        // O primeiro bloco colado se funde ao atual, a menos que o atual esteja vazio e possa assumir o tipo colado.
        var isBlankText = current is { Type: BlockType.Text, Text.Length: 0 };
        var mergesHead = !isBlankText && current.Type != BlockType.Divider && pasted[0].Type is not (BlockType.Divider or BlockType.Code);
        if (mergesHead)
        {
            pasted[0] = current with { Text = current.Text.Slice(0, offset).Append(pasted[0].Text) };
        }
        else if (!isBlankText)
        {
            pasted.Insert(0, current with { Text = current.Text.Slice(0, offset) });
        }

        var caret = pasted[^1].Text.Length;
        if (pasted[^1].Type == BlockType.Divider)
        {
            pasted.Add(new Block(BlockType.Text, tail, current.Indent));
        }
        else
        {
            pasted[^1] = WithText(pasted[^1], pasted[^1].Text.Append(tail));
        }

        return EditorState.At(state.Document.Splice(index, 1, pasted), index + pasted.Count - 1, caret).RevealCaret();
    }

    internal static EditorState InsertCodeIndentation(EditorState state) => InsertText(state, CodeIndentation);

    internal static EditorState RemoveRange(EditorState state, int index, int start, int end)
    {
        var block = state.Document.Blocks[index];
        return EditorState.At(state.Document.Replace(index, block with { Text = block.Text.Remove(start, end) }), index, start);
    }

    private static EditorState SplitCode(EditorState state, int index, int offset)
    {
        var text = state.CurrentBlock.Text;
        var isOnEmptyLastLine = offset == text.Length && text.PlainText.EndsWith('\n');
        if (!isOnEmptyLastLine)
        {
            return InsertText(state, "\n");
        }

        var trimmed = state.CurrentBlock with { Text = text.Slice(0, text.Length - 1) };
        var next = Block.Empty with { Indent = trimmed.Indent };
        return EditorState.At(state.Document.Splice(index, 1, trimmed, next), index + 1, 0);
    }

    private static EditorState JoinWithPrevious(EditorState state, int index)
    {
        var previous = state.Document.Blocks[index - 1];
        var current = state.Document.Blocks[index];
        if (previous.Type == BlockType.Divider)
        {
            return EditorState.At(state.Document.Splice(index - 1, 1), index - 1, 0);
        }

        var joined = WithText(previous, previous.Text.Append(current.Text));
        return EditorState.At(state.Document.Splice(index - 1, 2, joined), index - 1, previous.Text.Length).RevealCaret();
    }

    private static Block WithText(Block block, RichText text) => block.Type switch
    {
        BlockType.Code => block with { Text = RichText.From(text.PlainText) },
        BlockType.Divider when text.Length > 0 => block with { Type = BlockType.Text, Text = text },
        _ => block with { Text = text },
    };

    /// <summary>Tamanho do caractere visível antes do cursor, para não partir emojis e acentos combinados.</summary>
    private static int LengthOfElementBefore(string text, int offset)
    {
        var length = 1;
        for (var position = 0; position < offset; position += length)
        {
            length = StringInfo.GetNextTextElementLength(text, position);
        }

        return Math.Min(length, offset);
    }
}
