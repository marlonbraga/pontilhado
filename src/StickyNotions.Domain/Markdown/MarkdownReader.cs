using System.Text.RegularExpressions;
using StickyNotions.Domain.Documents;
using StickyNotions.Domain.Editing;

namespace StickyNotions.Domain.Markdown;

/// <summary>Interpreta o subconjunto de Markdown que os blocos representam (F06-25).</summary>
public static partial class MarkdownReader
{
    private const int TabWidth = 4;

    public static NoteDocument Read(string markdown)
    {
        var lines = SplitLines(markdown);
        var blocks = new List<Block>();
        for (var index = 0; index < lines.Length; index++)
        {
            if (lines[index].TrimStart().StartsWith("```", StringComparison.Ordinal))
            {
                blocks.Add(ReadCode(lines, ref index));
            }
            else
            {
                blocks.Add(ReadLine(lines[index]));
            }
        }

        return NoteDocument.Create(blocks);
    }

    /// <summary>Cada linha vira um bloco de texto, sem interpretar nada (F06-26).</summary>
    public static NoteDocument ReadPlain(string text) =>
        NoteDocument.Create(SplitLines(text).Select(line => Block.Of(BlockType.Text, line)));

    private static string[] SplitLines(string text) =>
        text.ReplaceLineEndings("\n").TrimEnd('\n').Split('\n');

    private static Block ReadCode(string[] lines, ref int index)
    {
        var opening = lines[index];
        var padding = opening.Length - opening.TrimStart().Length;
        var code = new List<string>();
        for (index++; index < lines.Length && lines[index].Trim() != "```"; index++)
        {
            var line = lines[index];
            var removable = Math.Min(padding, line.Length - line.TrimStart().Length);
            code.Add(line[removable..]);
        }

        return new Block(BlockType.Code, RichText.From(string.Join('\n', code)), MeasureIndent(opening[..padding]));
    }

    private static Block ReadLine(string line)
    {
        var match = BlockLine().Match(line);
        if (!match.Success)
        {
            return DividerLine().IsMatch(line)
                ? new Block(BlockType.Divider, RichText.Empty)
                : new Block(BlockType.Text, ReadInline(line, TextFormat.Plain));
        }

        var marker = match.Groups["marker"].Value;
        var type = marker switch
        {
            "#" => BlockType.Heading1,
            "##" => BlockType.Heading2,
            "###" => BlockType.Heading3,
            ">" => BlockType.Quote,
            _ when marker.EndsWith(']') => BlockType.ToDo,
            "-" or "*" or "+" => BlockType.BulletedList,
            _ => BlockType.NumberedList,
        };
        return new Block(
            type,
            ReadInline(match.Groups["text"].Value, TextFormat.Plain),
            MeasureIndent(match.Groups["indent"].Value),
            IsChecked: type == BlockType.ToDo && marker.Contains('x', StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>O documento normaliza os recuos, então basta que colunas maiores deem números maiores.</summary>
    private static int MeasureIndent(string whitespace) => whitespace.Sum(character => character == '\t' ? TabWidth : 1);

    private static RichText ReadInline(string text, TextFormat format)
    {
        var spans = new List<TextSpan>();
        var position = 0;
        foreach (Match match in InlineMarkup().Matches(text))
        {
            spans.Add(new TextSpan(text[position..match.Index], format));
            spans.AddRange(ReadMatch(match, format));
            position = match.Index + match.Length;
        }

        spans.Add(new TextSpan(text[position..], format));
        return RichText.From(spans);
    }

    private static IEnumerable<TextSpan> ReadMatch(Match match, TextFormat format)
    {
        if (match.Groups["code"] is { Success: true } code)
        {
            return [new TextSpan(code.Value, format.With(InlineStyle.Code))];
        }

        if (match.Groups["address"] is { Success: true } address)
        {
            var label = match.Groups["label"].Value;
            return StyleCommands.TryNormalizeLink(address.Value, out var link)
                ? ReadInline(label, format with { Link = link }).Spans
                : [new TextSpan(match.Value, format)];
        }

        var (group, style) =
            match.Groups["bold"].Success ? ("bold", InlineStyle.Bold) :
            match.Groups["strike"].Success ? ("strike", InlineStyle.Strikethrough) :
            match.Groups["underline"].Success ? ("underline", InlineStyle.Underline) :
            match.Groups["highlight"].Success ? ("highlight", InlineStyle.Highlight) :
            ("italic", InlineStyle.Italic);
        return ReadInline(match.Groups[group].Value, format.With(style)).Spans;
    }

    [GeneratedRegex(@"^(?<indent>[ \t]*)(?<marker>\#{1,3}|>|[-*+][ ]\[[ xX]\]|[-*+]|\d{1,3}[.)])[ ](?<text>.*)$")]
    private static partial Regex BlockLine();

    [GeneratedRegex(@"^\s*(-{3,}|\*{3,}|_{3,})\s*$")]
    private static partial Regex DividerLine();

    [GeneratedRegex(
        """
        `(?<code>[^`]+)`
        |\*\*(?=\S)(?<bold>.+?)(?<=\S)\*\*(?!\*)
        |~~(?=\S)(?<strike>.+?)(?<=\S)~~
        |==(?=\S)(?<highlight>.+?)(?<=\S)==
        |<u>(?<underline>.+?)</u>
        |\[(?<label>[^\]]+)\]\((?<address>[^)\s]+)\)
        |\*(?=[^\s*])(?<italic>.+?)(?<=\S)\*
        |(?<!\w)_(?=[^\s_])(?<italic>.+?)(?<=\S)_(?!\w)
        """,
        RegexOptions.IgnorePatternWhitespace)]
    private static partial Regex InlineMarkup();
}
