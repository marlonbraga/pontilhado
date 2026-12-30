using StickyNotions.Domain.Documents;

namespace StickyNotions.Domain.Editing;

/// <summary>Estado completo e imutável do editor. Todo comando recebe um estado e devolve outro.</summary>
/// <param name="Document">Conteúdo.</param>
/// <param name="Selection">Cursor ou seleção.</param>
/// <param name="TypingFormat">Formato do próximo texto digitado; nulo para herdar do caractere anterior.</param>
public sealed record EditorState(NoteDocument Document, TextSelection Selection, TextFormat? TypingFormat = null)
{
    public static readonly EditorState Empty = new(NoteDocument.Empty, TextSelection.At(0, 0));

    /// <summary>Bloco onde está o cursor.</summary>
    public Block CurrentBlock => Document.Blocks[Selection.Focus.Block];

    public TextFormat EffectiveTypingFormat =>
        TypingFormat ?? Document.Blocks[Selection.Start.Block].Text.FormatAt(Selection.Start.Offset);

    /// <summary>Blocos tocados pela seleção, com o intervalo de caracteres selecionado em cada um.</summary>
    public IEnumerable<(int Index, int Start, int End)> SelectedRanges()
    {
        var (start, end) = (Selection.Start, Selection.End);
        for (var index = start.Block; index <= end.Block; index++)
        {
            yield return (
                index,
                index == start.Block ? start.Offset : 0,
                index == end.Block ? end.Offset : Document.Blocks[index].Text.Length);
        }
    }

    internal static EditorState At(NoteDocument document, int block, int offset) =>
        new(document, TextSelection.At(block, offset));

    /// <summary>Expande toggles recolhidos que esconderiam o cursor.</summary>
    internal EditorState RevealCaret()
    {
        var document = Document;
        foreach (var ancestor in Document.Ancestors(Selection.Focus.Block))
        {
            if (document.Blocks[ancestor].IsCollapsed)
            {
                document = document.Replace(ancestor, document.Blocks[ancestor] with { IsCollapsed = false });
            }
        }

        return ReferenceEquals(document, Document) ? this : this with { Document = document };
    }
}
