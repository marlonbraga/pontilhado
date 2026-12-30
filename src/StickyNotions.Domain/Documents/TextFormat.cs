namespace StickyNotions.Domain.Documents;

/// <summary>Formatação completa de um trecho: estilos e, opcionalmente, um link.</summary>
public readonly record struct TextFormat(InlineStyle Style, string? Link = null)
{
    public static readonly TextFormat Plain;

    public bool Has(InlineStyle style) => (Style & style) == style;

    public TextFormat With(InlineStyle style) => this with { Style = Style | style };

    public TextFormat Without(InlineStyle style) => this with { Style = Style & ~style };
}
