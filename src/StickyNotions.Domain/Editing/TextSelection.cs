namespace StickyNotions.Domain.Editing;

/// <summary>Seleção entre o ponto em que começou (âncora) e o cursor (foco).</summary>
public readonly record struct TextSelection(TextPosition Anchor, TextPosition Focus)
{
    public TextPosition Start => Anchor <= Focus ? Anchor : Focus;

    public TextPosition End => Anchor <= Focus ? Focus : Anchor;

    public bool IsEmpty => Anchor == Focus;

    public static TextSelection At(int block, int offset) => At(new TextPosition(block, offset));

    public static TextSelection At(TextPosition position) => new(position, position);
}
