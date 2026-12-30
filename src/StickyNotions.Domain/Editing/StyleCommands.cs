using StickyNotions.Domain.Documents;

namespace StickyNotions.Domain.Editing;

/// <summary>Comandos de formatação de texto.</summary>
public static class StyleCommands
{
    private static readonly string[] AllowedSchemes = ["http", "https", "mailto"];

    /// <summary>Indica se o estilo vale para toda a seleção ou, sem seleção, para o próximo texto.</summary>
    public static bool IsActive(EditorState state, InlineStyle style) => state.Selection.IsEmpty
        ? state.EffectiveTypingFormat.Has(style)
        : FormattableRanges(state).Any()
            && FormattableRanges(state).All(range => !state.Document.Blocks[range.Index].Text.Any(range.Start, range.End, format => !format.Has(style)));

    public static EditorState Toggle(EditorState state, InlineStyle style)
    {
        var isActive = IsActive(state, style);
        TextFormat Change(TextFormat format) => isActive ? format.Without(style) : format.With(style);

        if (!state.Selection.IsEmpty)
        {
            return Reformat(state, Change);
        }

        return state.CurrentBlock.Type == BlockType.Code
            ? state
            : state with { TypingFormat = Change(state.EffectiveTypingFormat) };
    }

    /// <summary>Define o link da seleção; nulo ou vazio remove.</summary>
    public static EditorState SetLink(EditorState state, string? address)
    {
        if (string.IsNullOrWhiteSpace(address))
        {
            return Reformat(state, format => format with { Link = null });
        }

        return TryNormalizeLink(address, out var link) ? Reformat(state, format => format with { Link = link }) : state;
    }

    /// <summary>Aceita apenas endereços seguros de abrir; completa com <c>https://</c> quando falta o esquema.</summary>
    public static bool TryNormalizeLink(string address, out string link)
    {
        link = address.Trim();
        if (link.Length == 0 || link.Any(char.IsWhiteSpace))
        {
            return false;
        }

        if (!link.Contains(':', StringComparison.Ordinal))
        {
            link = "https://" + link;
        }

        return Uri.TryCreate(link, UriKind.Absolute, out var uri) && AllowedSchemes.Contains(uri.Scheme);
    }

    /// <summary>Endereço web completo, como o que se copia da barra do navegador.</summary>
    public static bool IsWebAddress(string text) =>
        (text.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || text.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
        && TryNormalizeLink(text, out _);

    /// <summary>Link comum a toda a seleção, se houver.</summary>
    public static string? CurrentLink(EditorState state)
    {
        var links = FormattableRanges(state)
            .SelectMany(range => state.Document.Blocks[range.Index].Text.Slice(range.Start, range.End).Spans)
            .Select(span => span.Format.Link)
            .Distinct()
            .ToList();
        return links.Count == 1 ? links[0] : null;
    }

    private static EditorState Reformat(EditorState state, Func<TextFormat, TextFormat> change)
    {
        var document = state.Document;
        foreach (var (index, start, end) in FormattableRanges(state))
        {
            var block = document.Blocks[index];
            document = document.Replace(index, block with { Text = block.Text.Reformat(start, end, change) });
        }

        return state with { Document = document, TypingFormat = null };
    }

    private static IEnumerable<(int Index, int Start, int End)> FormattableRanges(EditorState state) =>
        state.SelectedRanges().Where(range => range.Start < range.End && state.Document.Blocks[range.Index].Type != BlockType.Code);
}
