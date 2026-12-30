using StickyNotions.Domain.Documents;

namespace StickyNotions.Domain.Editing;

/// <summary>Comandos que agem sobre blocos inteiros.</summary>
public static class BlockCommands
{
    /// <summary>Muda o tipo dos blocos selecionados. Repetir o tipo atual volta para texto.</summary>
    public static EditorState SetType(EditorState state, BlockType type)
    {
        if (type == BlockType.Divider)
        {
            return InsertDivider(state);
        }

        var selected = SelectedIndices(state);
        var target = selected.All(index => state.Document.Blocks[index].Type == type) ? BlockType.Text : type;
        return state with
        {
            Document = Update(state.Document, selected, block => block.ConvertTo(target)),
            TypingFormat = null,
        };
    }

    /// <summary>Transforma o bloco atual em divisor; o texto depois do cursor segue em um novo bloco.</summary>
    public static EditorState InsertDivider(EditorState state)
    {
        var (index, offset) = state.Selection.Focus;
        var block = state.CurrentBlock;
        var before = block.Text.Slice(0, offset);
        var after = new Block(BlockType.Text, block.Text.Slice(offset, block.Text.Length), block.Indent);
        var divider = new Block(BlockType.Divider, RichText.Empty, block.Indent);
        Block[] replacement = before.Length == 0 ? [divider, after] : [block with { Text = before }, divider, after];
        return EditorState.At(state.Document.Splice(index, 1, replacement), index + replacement.Length - 1, 0);
    }

    /// <summary>Tab (F05-34).</summary>
    public static EditorState Indent(EditorState state)
    {
        if (state is { Selection.IsEmpty: true, CurrentBlock.Type: BlockType.Code })
        {
            return TextCommands.InsertCodeIndentation(state);
        }

        var first = state.Selection.Start.Block;
        if (first == 0 || state.Document.Blocks[first].Indent > state.Document.Blocks[first - 1].Indent)
        {
            return state;
        }

        return ShiftIndent(state, +1).RevealCaret();
    }

    /// <summary>Shift+Tab (F05-34).</summary>
    public static EditorState Outdent(EditorState state) => ShiftIndent(state, -1);

    public static EditorState ToggleChecked(EditorState state, int index)
    {
        var block = state.Document.Blocks[index];
        return block.Type != BlockType.ToDo
            ? state
            : state with { Document = state.Document.Replace(index, block with { IsChecked = !block.IsChecked }) };
    }

    public static EditorState ToggleCollapsed(EditorState state, int index)
    {
        var block = state.Document.Blocks[index];
        if (block.Type != BlockType.Toggle)
        {
            return state;
        }

        var toggled = state with { Document = state.Document.Replace(index, block with { IsCollapsed = !block.IsCollapsed }) };
        var end = state.Document.SubtreeEnd(index);
        var touchesHidden = !block.IsCollapsed
            && (IsInside(state.Selection.Anchor.Block) || IsInside(state.Selection.Focus.Block));
        return touchesHidden ? toggled with { Selection = TextSelection.At(index, block.Text.Length) } : toggled;

        bool IsInside(int candidate) => candidate > index && candidate < end;
    }

    /// <summary>Ctrl+Enter (F06-20).</summary>
    public static EditorState Activate(EditorState state)
    {
        var index = state.Selection.Focus.Block;
        return state.CurrentBlock.Type == BlockType.Toggle ? ToggleCollapsed(state, index) : ToggleChecked(state, index);
    }

    public static EditorState Duplicate(EditorState state)
    {
        var (start, end) = SelectedSubtrees(state);
        var copy = state.Document.Blocks.Skip(start).Take(end - start).ToArray();
        return state with
        {
            Document = state.Document.Splice(end, 0, copy),
            Selection = Shift(state.Selection, end - start),
        };
    }

    public static EditorState MoveUp(EditorState state)
    {
        var (start, end) = SelectedSubtrees(state);
        if (start == 0)
        {
            return state;
        }

        // Troca de lugar com o irmão anterior inteiro; sem irmão, sobe um bloco e sai do pai.
        var indent = state.Document.Blocks[start].Indent;
        var target = start - 1;
        while (target > 0 && state.Document.Blocks[target].Indent > indent)
        {
            target--;
        }

        return Move(state, start, end, target);
    }

    public static EditorState MoveDown(EditorState state)
    {
        var (start, end) = SelectedSubtrees(state);
        return end == state.Document.Blocks.Count
            ? state
            : Move(state, start, end, state.Document.SubtreeEnd(end) - (end - start));
    }

    private static EditorState Move(EditorState state, int start, int end, int target)
    {
        var moved = state.Document.Blocks.Skip(start).Take(end - start).ToArray();
        var blocks = state.Document.Blocks.Take(start).Concat(state.Document.Blocks.Skip(end)).ToList();
        blocks.InsertRange(target, moved);
        return (state with
        {
            Document = NoteDocument.Create(blocks),
            Selection = Shift(state.Selection, target - start),
        }).RevealCaret();
    }

    private static EditorState ShiftIndent(EditorState state, int delta)
    {
        var (start, end) = SelectedSubtrees(state);
        var indices = Enumerable.Range(start, end - start).ToList();
        return state with
        {
            Document = Update(state.Document, indices, block => block with { Indent = Math.Max(0, block.Indent + delta) }),
        };
    }

    private static NoteDocument Update(NoteDocument document, IReadOnlyCollection<int> indices, Func<Block, Block> change)
    {
        var selected = indices.ToHashSet();
        return NoteDocument.Create(document.Blocks.Select((block, index) => selected.Contains(index) ? change(block) : block));
    }

    private static List<int> SelectedIndices(EditorState state) =>
        [.. Enumerable.Range(state.Selection.Start.Block, state.Selection.End.Block - state.Selection.Start.Block + 1)];

    private static (int Start, int End) SelectedSubtrees(EditorState state)
    {
        var start = state.Selection.Start.Block;
        var end = SelectedIndices(state).Max(state.Document.SubtreeEnd);
        return (start, end);
    }

    private static TextSelection Shift(TextSelection selection, int blocks) => new(
        selection.Anchor with { Block = selection.Anchor.Block + blocks },
        selection.Focus with { Block = selection.Focus.Block + blocks });
}
