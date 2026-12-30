using System.Text;
using StickyNotions.Domain.Documents;

namespace StickyNotions.Domain.Markdown;

/// <summary>Exporta para Markdown, para colar em outros programas (F06-25).</summary>
public static class MarkdownWriter
{
    private const int IndentWidth = 4;

    public static string Write(NoteDocument document)
    {
        var lines = document.Blocks.Select((block, index) => WriteBlock(document, block, index));
        return string.Join('\n', lines);
    }

    private static string WriteBlock(NoteDocument document, Block block, int index)
    {
        var padding = new string(' ', block.Indent * IndentWidth);
        if (block.Type == BlockType.Code)
        {
            var code = block.Text.PlainText.Replace("\n", "\n" + padding, StringComparison.Ordinal);
            return $"{padding}```\n{padding}{code}\n{padding}```";
        }

        var prefix = block.Type switch
        {
            BlockType.Heading1 => "# ",
            BlockType.Heading2 => "## ",
            BlockType.Heading3 => "### ",
            BlockType.BulletedList or BlockType.Toggle => "- ",
            BlockType.NumberedList => WriteNumber(document, index),
            BlockType.ToDo => block.IsChecked ? "- [x] " : "- [ ] ",
            BlockType.Quote => "> ",
            BlockType.Divider => "---",
            _ => string.Empty,
        };
        var continuation = "\n" + padding + (block.Type == BlockType.Quote ? "> " : new string(' ', block.IsListItem ? prefix.Length : 0));
        return padding + prefix + WriteInline(block.Text).Replace("\n", continuation, StringComparison.Ordinal);
    }

    /// <summary>Markdown só entende números, então letras e romanos são exportados como números.</summary>
    private static string WriteNumber(NoteDocument document, int index)
    {
        var flattened = NoteDocument.Create(document.Blocks
            .Take(index + 1)
            .Reverse()
            .TakeWhile(block => block.Indent >= document.Blocks[index].Indent)
            .Reverse()
            .Where(block => block.Indent == document.Blocks[index].Indent));
        return ListNumbering.GetMarker(flattened, flattened.Blocks.Count - 1) + " ";
    }

    private static string WriteInline(RichText text)
    {
        var result = new StringBuilder();
        foreach (var (content, format) in text.Spans)
        {
            result.Append(WriteSpan(content, format));
        }

        return result.ToString();
    }

    private static string WriteSpan(string content, TextFormat format)
    {
        if (format == TextFormat.Plain || string.IsNullOrWhiteSpace(content))
        {
            return content;
        }

        // Marcadores com espaço colado por dentro não são válidos, então os espaços ficam do lado de fora.
        var core = content.Trim();
        var start = content.IndexOf(core, StringComparison.Ordinal);
        var wrapped = core;
        wrapped = Wrap(wrapped, format.Has(InlineStyle.Code), "`", "`");
        wrapped = Wrap(wrapped, format.Has(InlineStyle.Italic), "*", "*");
        wrapped = Wrap(wrapped, format.Has(InlineStyle.Bold), "**", "**");
        wrapped = Wrap(wrapped, format.Has(InlineStyle.Strikethrough), "~~", "~~");
        wrapped = Wrap(wrapped, format.Has(InlineStyle.Highlight), "==", "==");
        wrapped = Wrap(wrapped, format.Has(InlineStyle.Underline), "<u>", "</u>");
        wrapped = Wrap(wrapped, format.Link is not null, "[", $"]({format.Link})");
        return content[..start] + wrapped + content[(start + core.Length)..];
    }

    private static string Wrap(string text, bool condition, string before, string after) =>
        condition ? before + text + after : text;
}
