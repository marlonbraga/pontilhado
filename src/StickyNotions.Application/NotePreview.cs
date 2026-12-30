using StickyNotions.Domain.Documents;

namespace StickyNotions.Application;

/// <summary>Resumo em texto simples para os cartões do gerenciador (F08-01).</summary>
public static class NotePreview
{
    private const int MaxLines = 7;

    public static string Create(NoteDocument document)
    {
        var lines = document.VisibleIndices()
            .Where(index => document.Blocks[index].Text.Length > 0)
            .Take(MaxLines)
            .Select(index => new string(' ', document.Blocks[index].Indent * 3) + Prefix(document, index) + document.Blocks[index].Text.PlainText);
        return string.Join('\n', lines);
    }

    private static string Prefix(NoteDocument document, int index)
    {
        var block = document.Blocks[index];
        return block.Type switch
        {
            BlockType.BulletedList => "• ",
            BlockType.NumberedList => ListNumbering.GetMarker(document, index) + " ",
            BlockType.ToDo => block.IsChecked ? "☑ " : "☐ ",
            BlockType.Toggle => block.IsCollapsed ? "▸ " : "▾ ",
            _ => string.Empty,
        };
    }
}
