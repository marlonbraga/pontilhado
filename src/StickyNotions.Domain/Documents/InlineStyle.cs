namespace StickyNotions.Domain.Documents;

/// <summary>Estilos que podem ser combinados em um trecho de texto.</summary>
[Flags]
public enum InlineStyle
{
    None = 0,
    Bold = 1,
    Italic = 2,
    Underline = 4,
    Strikethrough = 8,
    Code = 16,
    Highlight = 32,
}
