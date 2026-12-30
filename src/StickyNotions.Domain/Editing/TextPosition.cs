namespace StickyNotions.Domain.Editing;

/// <summary>Posição no documento: índice do bloco e deslocamento em caracteres.</summary>
public readonly record struct TextPosition(int Block, int Offset) : IComparable<TextPosition>
{
    public int CompareTo(TextPosition other) =>
        Block != other.Block ? Block.CompareTo(other.Block) : Offset.CompareTo(other.Offset);

    public static bool operator <(TextPosition left, TextPosition right) => left.CompareTo(right) < 0;

    public static bool operator >(TextPosition left, TextPosition right) => left.CompareTo(right) > 0;

    public static bool operator <=(TextPosition left, TextPosition right) => left.CompareTo(right) <= 0;

    public static bool operator >=(TextPosition left, TextPosition right) => left.CompareTo(right) >= 0;
}
