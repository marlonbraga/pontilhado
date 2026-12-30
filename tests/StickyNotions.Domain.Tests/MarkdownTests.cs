using StickyNotions.Domain.Documents;
using StickyNotions.Domain.Markdown;
using static StickyNotions.Domain.Documents.Block;

namespace StickyNotions.Domain.Tests;

public class MarkdownTests
{
    private const string Sample =
        """
        # Título
        texto com **negrito**, *itálico*, `código`, ~~riscado~~, ==destaque==, <u>sublinhado</u> e [link](https://exemplo.com)
        - item
            - sub-item
        1. um
        2. dois
        - [ ] pendente
        - [x] feito
        > citação
        ---
        ```
        var a = "**b**";
          recuado
        ```
        """;

    [Fact]
    public void Reading_and_writing_preserves_the_content() =>
        Assert.Equal(Sample.ReplaceLineEndings("\n"), MarkdownWriter.Write(MarkdownReader.Read(Sample)));

    [Fact]
    public void Reads_block_types()
    {
        BlockType[] expected =
        [
            BlockType.Heading1, BlockType.Text, BlockType.BulletedList, BlockType.BulletedList, BlockType.NumberedList,
            BlockType.NumberedList, BlockType.ToDo, BlockType.ToDo, BlockType.Quote, BlockType.Divider, BlockType.Code,
        ];

        Assert.Equal(expected, MarkdownReader.Read(Sample).Blocks.Select(block => block.Type));
    }

    [Fact]
    public void Unsafe_links_stay_as_text()
    {
        var block = Assert.Single(MarkdownReader.Read("[x](javascript:alert)").Blocks);

        Assert.Equal("[x](javascript:alert)", block.Text.PlainText);
        Assert.Null(Assert.Single(block.Text.Spans).Format.Link);
    }

    [Fact]
    public void Spaces_stay_outside_the_markers()
    {
        var text = RichText.From([new("a", default), new(" b ", new(InlineStyle.Bold)), new("c", default)]);

        Assert.Equal("a **b** c", MarkdownWriter.Write(NoteDocument.Create([new Block(BlockType.Text, text)])));
    }

    [Fact] // F06-26
    public void Plain_reading_ignores_markup() =>
        Assert.Equal([Of(BlockType.Text, "# a"), Of(BlockType.Text, "**b**")], MarkdownReader.ReadPlain("# a\r\n**b**\r\n").Blocks);
}
