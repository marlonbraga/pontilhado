using System.Collections.Immutable;

namespace StickyNotions.Domain.Documents;

/// <summary>
/// Texto formatado e imutável. Mantém-se sempre normalizado: sem trechos vazios e sem
/// trechos vizinhos de mesmo formato, de modo que textos equivalentes são iguais.
/// </summary>
public sealed class RichText : IEquatable<RichText>
{
    public static readonly RichText Empty = new([]);

    private readonly ImmutableArray<TextSpan> _spans;

    private RichText(ImmutableArray<TextSpan> spans)
    {
        _spans = spans;
        PlainText = string.Concat(spans.Select(span => span.Text));
    }

    public IReadOnlyList<TextSpan> Spans => _spans;

    public string PlainText { get; }

    public int Length => PlainText.Length;

    public static RichText From(string text, TextFormat format = default) => From([new TextSpan(text, format)]);

    public static RichText From(IEnumerable<TextSpan> spans)
    {
        var merged = ImmutableArray.CreateBuilder<TextSpan>();
        foreach (var span in spans)
        {
            if (string.IsNullOrEmpty(span.Text))
            {
                continue;
            }

            if (merged.Count > 0 && merged[^1].Format == span.Format)
            {
                merged[^1] = new TextSpan(merged[^1].Text + span.Text, span.Format);
            }
            else
            {
                merged.Add(span);
            }
        }

        return merged.Count == 0 ? Empty : new RichText(merged.ToImmutable());
    }

    public RichText Slice(int start, int end)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(start);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(end, Length);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(start, end);
        return From(SliceSpans(start, end));
    }

    public RichText Append(RichText other) => From(_spans.Concat(other._spans));

    public RichText Insert(int offset, RichText text) => Slice(0, offset).Append(text).Append(Slice(offset, Length));

    public RichText Remove(int start, int end) => Slice(0, start).Append(Slice(end, Length));

    /// <summary>Aplica uma transformação de formato ao intervalo indicado.</summary>
    public RichText Reformat(int start, int end, Func<TextFormat, TextFormat> transform)
    {
        var changed = Slice(start, end)._spans.Select(span => span with { Format = transform(span.Format) });
        return Slice(0, start).Append(From(changed)).Append(Slice(end, Length));
    }

    /// <summary>Formato que um texto digitado em <paramref name="offset"/> herda: o do caractere anterior.</summary>
    public TextFormat FormatAt(int offset)
    {
        var position = 0;
        foreach (var span in _spans)
        {
            position += span.Text.Length;
            if (offset <= position)
            {
                return offset == 0 ? TextFormat.Plain : span.Format;
            }
        }

        return TextFormat.Plain;
    }

    /// <summary>Indica se algum caractere do intervalo satisfaz a condição.</summary>
    public bool Any(int start, int end, Func<TextFormat, bool> predicate) =>
        SliceSpans(start, end).Any(span => span.Text.Length > 0 && predicate(span.Format));

    public bool Equals(RichText? other) => other is not null && _spans.AsSpan().SequenceEqual(other._spans.AsSpan());

    public override bool Equals(object? obj) => Equals(obj as RichText);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        foreach (var span in _spans)
        {
            hash.Add(span);
        }

        return hash.ToHashCode();
    }

    public override string ToString() => PlainText;

    private IEnumerable<TextSpan> SliceSpans(int start, int end)
    {
        var position = 0;
        foreach (var span in _spans)
        {
            var from = Math.Max(start - position, 0);
            var to = Math.Min(end - position, span.Text.Length);
            if (from < to)
            {
                yield return span with { Text = span.Text[from..to] };
            }

            position += span.Text.Length;
        }
    }
}
