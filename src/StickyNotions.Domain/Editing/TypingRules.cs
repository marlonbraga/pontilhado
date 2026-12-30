using System.Text.RegularExpressions;
using StickyNotions.Domain.Documents;

namespace StickyNotions.Domain.Editing;

/// <summary>
/// Conversões automáticas do Notion (F05). Avaliadas depois de cada caractere digitado,
/// sobre o texto entre o início do bloco e o cursor.
/// </summary>
public static partial class TypingRules
{
    /// <summary>Símbolos trocados ao digitar espaço. Os mais longos vêm antes para não serem engolidos pelos curtos.</summary>
    private static readonly (string Typed, string Symbol)[] Symbols =
    [
        ("<->", "↔"),
        ("->", "→"),
        ("<-", "←"),
        ("=>", "⇒"),
        (">=", "≥"),
        ("<=", "≤"),
        ("!=", "≠"),
        ("--", "—"),
    ];

    private static readonly (string Marker, InlineStyle Style)[] InlineMarkers =
    [
        ("**", InlineStyle.Bold),
        ("*", InlineStyle.Italic),
        ("_", InlineStyle.Italic),
        ("`", InlineStyle.Code),
        ("~~", InlineStyle.Strikethrough),
        ("~", InlineStyle.Strikethrough),
    ];

    /// <summary>Devolve o estado convertido ou nulo se o texto digitado não completa nenhum atalho.</summary>
    public static EditorState? TryApply(EditorState state)
    {
        var offset = state.Selection.Focus.Offset;
        var block = state.CurrentBlock;
        if (!state.Selection.IsEmpty || offset == 0 || block.Type is BlockType.Code or BlockType.Divider)
        {
            return null;
        }

        if (block.Text.Any(offset - 1, offset, format => format.Has(InlineStyle.Code)))
        {
            return null;
        }

        var typed = block.Text.PlainText[..offset];
        return typed[^1] == ' '
            ? TryConvertBlock(state, typed[..^1]) ?? TryInsertSymbol(state, typed[..^1])
            : TryInsertSpecialBlock(state, typed) ?? TryFormat(state, typed);
    }

    private static EditorState? TryConvertBlock(EditorState state, string prefix)
    {
        var current = state.CurrentBlock;
        if (current.Type is BlockType.Heading1 or BlockType.Heading2 or BlockType.Heading3)
        {
            return null;
        }

        if (MatchBlockPrefix(prefix) is not { } type || type == current.Type)
        {
            return null;
        }

        var (index, offset) = state.Selection.Focus;
        var block = (current with { Text = current.Text.Slice(offset, current.Text.Length) }).ConvertTo(type) with
        {
            IsChecked = type == BlockType.ToDo && prefix is "[x]" or "[X]",
        };
        return EditorState.At(state.Document.Replace(index, block), index, 0);
    }

    private static BlockType? MatchBlockPrefix(string prefix) => prefix switch
    {
        "-" or "*" or "+" => BlockType.BulletedList,
        "[]" or "[ ]" or "[x]" or "[X]" => BlockType.ToDo,
        "#" => BlockType.Heading1,
        "##" => BlockType.Heading2,
        "###" => BlockType.Heading3,
        ">" => BlockType.Toggle,
        "\"" or "“" => BlockType.Quote,
        _ when NumberedPrefix().IsMatch(prefix) => BlockType.NumberedList,
        _ => null,
    };

    private static EditorState? TryInsertSymbol(EditorState state, string text)
    {
        foreach (var (typed, symbol) in Symbols)
        {
            if (!text.EndsWith(typed, StringComparison.Ordinal))
            {
                continue;
            }

            var start = text.Length - typed.Length;
            if (start > 0 && "-=<>!".Contains(text[start - 1], StringComparison.Ordinal))
            {
                return null;
            }

            var (index, offset) = state.Selection.Focus;
            var block = state.CurrentBlock;
            if (block.Text.Any(start, text.Length, format => format.Has(InlineStyle.Code)))
            {
                return null;
            }

            var format = block.Text.FormatAt(text.Length);
            var converted = block.Text.Remove(start, text.Length).Insert(start, RichText.From(symbol, format));
            return EditorState.At(
                state.Document.Replace(index, block with { Text = converted }),
                index,
                offset - typed.Length + symbol.Length) with
            { TypingFormat = state.TypingFormat };
        }

        return null;
    }

    private static EditorState? TryInsertSpecialBlock(EditorState state, string typed)
    {
        if (state.CurrentBlock.Type != BlockType.Text || typed is not ("---" or "```"))
        {
            return null;
        }

        var index = state.Selection.Focus.Block;
        var cleared = TextCommands.RemoveRange(state, index, 0, typed.Length);
        return BlockCommands.SetType(cleared, typed == "---" ? BlockType.Divider : BlockType.Code);
    }

    private static EditorState? TryFormat(EditorState state, string typed)
    {
        foreach (var (marker, style) in InlineMarkers)
        {
            if (typed.EndsWith(marker, StringComparison.Ordinal))
            {
                return FindOpening(typed, marker) is { } opening ? Format(state, opening, typed.Length, marker.Length, style) : null;
            }
        }

        return null;
    }

    /// <summary>Procura o marcador de abertura mais próximo que forme um par válido (F05-25).</summary>
    private static int? FindOpening(string typed, string marker)
    {
        var mark = marker[0];
        var contentEnd = typed.Length - marker.Length;
        if (contentEnd == 0 || typed[contentEnd - 1] == mark || (mark != '`' && char.IsWhiteSpace(typed[contentEnd - 1])))
        {
            return null;
        }

        for (var opening = typed.LastIndexOf(marker, contentEnd - 1, StringComparison.Ordinal);
             opening >= 0;
             opening = opening == 0 ? -1 : typed.LastIndexOf(marker, opening - 1, StringComparison.Ordinal))
        {
            var contentStart = opening + marker.Length;
            if (contentStart >= contentEnd)
            {
                continue;
            }

            var isRepeated = (opening > 0 && typed[opening - 1] == mark) || typed[contentStart] == mark;
            var opensContent = mark == '`' || !char.IsWhiteSpace(typed[contentStart]);
            var isInsideWord = mark == '_' && opening > 0 && char.IsLetterOrDigit(typed[opening - 1]);
            return !isRepeated && opensContent && !isInsideWord ? opening : null;
        }

        return null;
    }

    private static EditorState? Format(EditorState state, int opening, int closing, int markerLength, InlineStyle style)
    {
        var (index, _) = state.Selection.Focus;
        var block = state.CurrentBlock;
        if (block.Text.Any(opening, closing, format => format.Has(InlineStyle.Code)))
        {
            return null;
        }

        var contentEnd = closing - markerLength;
        var text = block.Text
            .Reformat(opening, contentEnd, format => format.With(style))
            .Remove(contentEnd, closing)
            .Remove(opening, opening + markerLength);
        return EditorState.At(state.Document.Replace(index, block with { Text = text }), index, contentEnd - markerLength) with
        {
            TypingFormat = TextFormat.Plain,
        };
    }

    [GeneratedRegex(@"^(\d{1,3}|a|i)\.$", RegexOptions.CultureInvariant)]
    private static partial Regex NumberedPrefix();
}
