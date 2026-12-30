using StickyNotions.Domain.Documents;

namespace StickyNotions.Domain.Editing;

/// <param name="Type">Tipo de bloco aplicado.</param>
/// <param name="Name">Nome exibido.</param>
/// <param name="Hint">Atalho Markdown equivalente.</param>
/// <param name="Keywords">Outras palavras que encontram o item.</param>
public sealed record SlashMenuItem(BlockType Type, string Name, string Hint, params string[] Keywords);

/// <summary>Menu aberto ao digitar "/" (F06-30 a F06-34).</summary>
public static class SlashMenu
{
    public static IReadOnlyList<SlashMenuItem> Items { get; } =
    [
        new(BlockType.Text, "Texto", "", "text", "paragrafo", "plain"),
        new(BlockType.Heading1, "Título 1", "#", "h1", "heading 1", "titulo1"),
        new(BlockType.Heading2, "Título 2", "##", "h2", "heading 2", "titulo2"),
        new(BlockType.Heading3, "Título 3", "###", "h3", "heading 3", "titulo3"),
        new(BlockType.ToDo, "Tarefa", "[]", "todo", "to-do", "checkbox", "checklist"),
        new(BlockType.BulletedList, "Lista com marcador", "-", "bullet", "bulleted list", "marcador"),
        new(BlockType.NumberedList, "Lista numerada", "1.", "numbered list", "num", "numerada"),
        new(BlockType.Toggle, "Lista recolhível", ">", "toggle", "recolhivel"),
        new(BlockType.Quote, "Citação", "\"", "quote"),
        new(BlockType.Code, "Código", "```", "code"),
        new(BlockType.Divider, "Divisor", "---", "divider", "linha"),
    ];

    /// <summary>Texto digitado depois da barra, ou nulo se o cursor não está em um comando.</summary>
    public static string? GetQuery(EditorState state)
    {
        if (!state.Selection.IsEmpty || state.CurrentBlock.Type is BlockType.Code or BlockType.Divider)
        {
            return null;
        }

        var before = state.CurrentBlock.Text.PlainText[..state.Selection.Focus.Offset];
        var slash = before.LastIndexOf('/');
        var isCommand = slash >= 0
            && (slash == 0 || char.IsWhiteSpace(before[slash - 1]))
            && !state.CurrentBlock.Text.Any(slash, slash + 1, format => format.Has(InlineStyle.Code));
        return isCommand ? before[(slash + 1)..] : null;
    }

    public static IReadOnlyList<SlashMenuItem> Search(string query)
    {
        if (query.StartsWith(' '))
        {
            return [];
        }

        var normalized = TextNormalizer.Fold(query);
        return [.. Items.Where(item => item.Keywords.Append(item.Name)
            .Any(term => TextNormalizer.Fold(term).StartsWith(normalized, StringComparison.Ordinal)))];
    }

    public static EditorState Apply(EditorState state, SlashMenuItem item)
    {
        if (GetQuery(state) is { } query)
        {
            var (index, offset) = state.Selection.Focus;
            state = TextCommands.RemoveRange(state, index, offset - query.Length - 1, offset);
        }

        // Escolher no menu o tipo que o bloco já tem não deve desfazê-lo.
        return state.CurrentBlock.Type == item.Type ? state : BlockCommands.SetType(state, item.Type);
    }
}
