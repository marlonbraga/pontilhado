using System.Collections.Immutable;

namespace StickyNotions.Domain.Documents;

/// <summary>
/// Conteúdo de um post-it: lista plana de blocos em que a hierarquia vem do recuo.
/// Garante ao menos um bloco e recuos sem saltos.
/// </summary>
public sealed class NoteDocument : IEquatable<NoteDocument>
{
    public static readonly NoteDocument Empty = new([Block.Empty]);

    private readonly ImmutableArray<Block> _blocks;

    private NoteDocument(ImmutableArray<Block> blocks) => _blocks = blocks;

    public IReadOnlyList<Block> Blocks => _blocks;

    public bool IsBlank => _blocks.All(block => block.Type != BlockType.Divider && string.IsNullOrWhiteSpace(block.Text.PlainText));

    public static NoteDocument Create(IEnumerable<Block> blocks)
    {
        var normalized = NormalizeIndents(blocks);
        return normalized.IsEmpty ? Empty : new NoteDocument(normalized);
    }

    public NoteDocument Replace(int index, Block block) => Create(_blocks.SetItem(index, block));

    /// <summary>Substitui <paramref name="count"/> blocos a partir de <paramref name="index"/>.</summary>
    public NoteDocument Splice(int index, int count, params IEnumerable<Block> replacement) =>
        Create(_blocks.RemoveRange(index, count).InsertRange(index, replacement));

    /// <summary>Índice logo depois do último descendente do bloco.</summary>
    public int SubtreeEnd(int index)
    {
        var end = index + 1;
        while (end < _blocks.Length && _blocks[end].Indent > _blocks[index].Indent)
        {
            end++;
        }

        return end;
    }

    /// <summary>Índices dos ancestrais, do mais próximo ao mais distante.</summary>
    public IEnumerable<int> Ancestors(int index)
    {
        var indent = _blocks[index].Indent;
        for (var candidate = index - 1; candidate >= 0 && indent > 0; candidate--)
        {
            if (_blocks[candidate].Indent < indent)
            {
                indent = _blocks[candidate].Indent;
                yield return candidate;
            }
        }
    }

    /// <summary>Índices dos blocos que não estão dentro de um toggle recolhido.</summary>
    public IEnumerable<int> VisibleIndices()
    {
        for (var index = 0; index < _blocks.Length;)
        {
            yield return index;
            index = _blocks[index].IsCollapsed ? SubtreeEnd(index) : index + 1;
        }
    }

    public string ToPlainText() => string.Join('\n', _blocks.Select(block => block.Text.PlainText));

    public bool Equals(NoteDocument? other) =>
        other is not null && (ReferenceEquals(this, other) || _blocks.AsSpan().SequenceEqual(other._blocks.AsSpan()));

    public override bool Equals(object? obj) => Equals(obj as NoteDocument);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        foreach (var block in _blocks)
        {
            hash.Add(block);
        }

        return hash.ToHashCode();
    }

    /// <summary>
    /// Refaz os recuos a partir da relação entre os blocos. Assim irmãos continuam irmãos
    /// mesmo quando o pai é removido, o que um simples limite máximo não garantiria.
    /// </summary>
    private static ImmutableArray<Block> NormalizeIndents(IEnumerable<Block> blocks)
    {
        var openLevels = new Stack<int>();
        var result = ImmutableArray.CreateBuilder<Block>();
        foreach (var block in blocks)
        {
            while (openLevels.Count > 0 && openLevels.Peek() >= block.Indent)
            {
                openLevels.Pop();
            }

            result.Add(block.Indent == openLevels.Count ? block : block with { Indent = openLevels.Count });
            openLevels.Push(block.Indent);
        }

        return result.ToImmutable();
    }
}
