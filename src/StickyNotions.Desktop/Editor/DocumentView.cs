using System.Windows.Documents;
using StickyNotions.Desktop.Themes;
using StickyNotions.Domain.Documents;
using StickyNotions.Domain.Editing;
using Block = StickyNotions.Domain.Documents.Block;

namespace StickyNotions.Desktop.Editor;

/// <summary>Bloco visível e o parágrafo que o representa.</summary>
internal sealed record RenderedBlock(int Index, Block Block, Paragraph Paragraph);

/// <summary>
/// Mantém um <see cref="FlowDocument"/> igual a um <see cref="NoteDocument"/> e converte posições
/// entre os dois. Cada bloco visível é um parágrafo; blocos dentro de toggles recolhidos não são desenhados.
/// </summary>
internal sealed class DocumentView(FlowDocument flow, NoteTheme theme)
{
    private List<RenderedBlock> _items = [];

    public IReadOnlyList<RenderedBlock> Items => _items;

    public NoteTheme Theme { get; private set; } = theme;

    public void SetTheme(NoteTheme theme, NoteDocument document)
    {
        Theme = theme;
        _items = [];
        flow.Blocks.Clear();
        Render(document);
    }

    /// <summary>Atualiza apenas os parágrafos que mudaram.</summary>
    public void Render(NoteDocument document)
    {
        var target = document.VisibleIndices().Select(index => (Index: index, Block: document.Blocks[index])).ToList();
        var shared = Math.Min(target.Count, _items.Count);
        var prefix = 0;
        while (prefix < shared && _items[prefix].Block == target[prefix].Block)
        {
            prefix++;
        }

        var suffix = 0;
        while (suffix < shared - prefix && _items[^(suffix + 1)].Block == target[^(suffix + 1)].Block)
        {
            suffix++;
        }

        var reusable = new Queue<Paragraph>(_items.Skip(prefix).Take(_items.Count - prefix - suffix).Select(item => item.Paragraph));
        var next = _items.Count - suffix < _items.Count ? _items[^suffix].Paragraph : null;
        var items = new List<RenderedBlock>(target.Count);
        for (var position = 0; position < target.Count; position++)
        {
            var (index, block) = target[position];
            Paragraph paragraph;
            if (position < prefix)
            {
                paragraph = _items[position].Paragraph;
            }
            else if (position >= target.Count - suffix)
            {
                paragraph = _items[position - target.Count + _items.Count].Paragraph;
            }
            else
            {
                paragraph = reusable.TryDequeue(out var existing) ? existing : InsertBefore(next);
                Fill(paragraph, block);
            }

            items.Add(new RenderedBlock(index, block, paragraph));
        }

        foreach (var leftover in reusable)
        {
            flow.Blocks.Remove(leftover);
        }

        _items = items;
    }

    /// <summary>
    /// Lê de volta um texto alterado pelo próprio controle. Devolve nulo se a estrutura de parágrafos
    /// mudou de um jeito que não corresponde aos blocos.
    /// </summary>
    public NoteDocument? ReadBack(NoteDocument document)
    {
        if (!flow.Blocks.SequenceEqual(_items.Select(item => item.Paragraph)))
        {
            return null;
        }

        for (var position = 0; position < _items.Count; position++)
        {
            var item = _items[position];
            var block = item.Block with { Text = RichText.From(ReadSpans(item.Paragraph.Inlines)) };
            if (block != item.Block)
            {
                _items[position] = item with { Block = block };
                document = document.Replace(item.Index, block);
            }
        }

        return document;
    }

    public TextPointer ToPointer(TextPosition position)
    {
        var item = _items.FirstOrDefault(candidate => candidate.Index == position.Block) ?? _items[^1];
        var consumed = 0;
        for (var pointer = item.Paragraph.ContentStart;
             pointer is not null && pointer.CompareTo(item.Paragraph.ContentEnd) < 0;
             pointer = pointer.GetNextContextPosition(LogicalDirection.Forward))
        {
            var length = LengthAhead(pointer);
            var isText = pointer.GetPointerContext(LogicalDirection.Forward) == TextPointerContext.Text;
            if (isText && position.Offset <= consumed + length)
            {
                return pointer.GetPositionAtOffset(position.Offset - consumed, LogicalDirection.Backward);
            }

            if (!isText && length > 0 && position.Offset == consumed)
            {
                return pointer;
            }

            consumed += length;
        }

        return item.Paragraph.ContentEnd;
    }

    public TextPosition ToPosition(TextPointer pointer)
    {
        var item = _items.FirstOrDefault(candidate => candidate.Paragraph == pointer.Paragraph)
            ?? _items.LastOrDefault(candidate => candidate.Paragraph.ContentStart.CompareTo(pointer) <= 0)
            ?? _items[0];
        var offset = 0;
        for (var current = item.Paragraph.ContentStart;
             current is not null && current.CompareTo(pointer) < 0 && current.CompareTo(item.Paragraph.ContentEnd) < 0;
             current = current.GetNextContextPosition(LogicalDirection.Forward))
        {
            var length = LengthAhead(current);
            var isText = current.GetPointerContext(LogicalDirection.Forward) == TextPointerContext.Text;
            offset += isText ? Math.Min(length, current.GetOffsetToPosition(pointer)) : length;
        }

        return new TextPosition(item.Index, Math.Min(offset, item.Block.Text.Length));
    }

    /// <summary>Quantos caracteres do modelo o próximo trecho do WPF representa. Uma quebra de linha conta como um.</summary>
    private static int LengthAhead(TextPointer pointer) => pointer.GetPointerContext(LogicalDirection.Forward) switch
    {
        TextPointerContext.Text => pointer.GetTextRunLength(LogicalDirection.Forward),
        TextPointerContext.ElementStart when pointer.GetAdjacentElement(LogicalDirection.Forward) is LineBreak => 1,
        _ => 0,
    };

    private static IEnumerable<TextSpan> ReadSpans(InlineCollection inlines) => inlines.SelectMany(inline => inline switch
    {
        Run run => [new TextSpan(run.Text, run.Tag is TextFormat format ? format : TextFormat.Plain)],
        LineBreak => [new TextSpan("\n", TextFormat.Plain)],
        Span span => ReadSpans(span.Inlines),
        _ => Enumerable.Empty<TextSpan>(),
    });

    private Paragraph InsertBefore(Paragraph? next)
    {
        var paragraph = new Paragraph();
        if (next is null)
        {
            flow.Blocks.Add(paragraph);
        }
        else
        {
            flow.Blocks.InsertBefore(next, paragraph);
        }

        return paragraph;
    }

    private void Fill(Paragraph paragraph, Block block)
    {
        paragraph.Inlines.Clear();
        BlockStyle.Apply(paragraph, block, Theme);
        foreach (var (text, format) in block.Text.Spans)
        {
            var lines = text.Split('\n');
            for (var line = 0; line < lines.Length; line++)
            {
                if (line > 0)
                {
                    paragraph.Inlines.Add(new LineBreak());
                }

                if (lines[line].Length > 0)
                {
                    paragraph.Inlines.Add(BlockStyle.CreateRun(lines[line], format, Theme));
                }
            }
        }
    }
}
