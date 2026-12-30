using StickyNotions.Domain.Documents;
using StickyNotions.Domain.Editing;

namespace StickyNotions.Domain.Tests;

/// <summary>Atalhos para montar e inspecionar editores nos testes.</summary>
internal static class Editor
{
    public static EditorSession Blank() => new(NoteDocument.Empty);

    public static EditorSession With(params Block[] blocks) => new(NoteDocument.Create(blocks));

    public static EditorSession Typing(string text)
    {
        var session = Blank();
        session.Type(text);
        return session;
    }

    public static EditorSession CaretAt(this EditorSession session, int block, int offset)
    {
        session.Select(TextSelection.At(block, offset));
        return session;
    }

    public static EditorSession Selecting(this EditorSession session, int startBlock, int start, int endBlock, int end)
    {
        session.Select(new TextSelection(new TextPosition(startBlock, start), new TextPosition(endBlock, end)));
        return session;
    }

    /// <summary>Representação compacta: recuo com pontos, tipo e texto.</summary>
    public static string[] Dump(this EditorSession session) =>
        [.. session.State.Document.Blocks.Select(block => $"{new string('.', block.Indent)}{block.Type}:{block.Text.PlainText}")];

    public static Block Block(this EditorSession session, int index = 0) => session.State.Document.Blocks[index];

    public static InlineStyle StyleOf(this EditorSession session, string fragment, int block = 0) =>
        session.Block(block).Text.Spans.Single(span => span.Text == fragment).Format.Style;
}
