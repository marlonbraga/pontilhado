namespace StickyNotions.Domain.Documents;

/// <summary>Unidade de conteúdo, equivalente a um bloco do Notion.</summary>
/// <param name="Type">Tipo do bloco.</param>
/// <param name="Text">Conteúdo; pode conter <c>\n</c> para quebras dentro do mesmo bloco.</param>
/// <param name="Indent">Nível de recuo. Um bloco é filho do bloco anterior mais próximo com recuo menor.</param>
/// <param name="IsChecked">Só tem significado em <see cref="BlockType.ToDo"/>.</param>
/// <param name="IsCollapsed">Só tem significado em <see cref="BlockType.Toggle"/>.</param>
public sealed record Block(
    BlockType Type,
    RichText Text,
    int Indent = 0,
    bool IsChecked = false,
    bool IsCollapsed = false)
{
    public static readonly Block Empty = new(BlockType.Text, RichText.Empty);

    public static Block Of(BlockType type, string text, int indent = 0) => new(type, RichText.From(text), indent);

    /// <summary>Tipos que se repetem ao teclar Enter.</summary>
    public bool IsListItem =>
        Type is BlockType.BulletedList or BlockType.NumberedList or BlockType.ToDo or BlockType.Toggle;

    /// <summary>Troca o tipo e descarta o que não faz sentido no novo tipo.</summary>
    public Block ConvertTo(BlockType type) => this with
    {
        Type = type,
        IsChecked = type == BlockType.ToDo && IsChecked,
        IsCollapsed = type == BlockType.Toggle && IsCollapsed,
        Text = type switch
        {
            BlockType.Code => RichText.From(Text.PlainText),
            BlockType.Divider => RichText.Empty,
            _ => Text,
        },
    };
}
