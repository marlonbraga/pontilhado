using StickyNotions.Domain.Documents;
using static StickyNotions.Domain.Documents.Block;

namespace StickyNotions.Domain.Tests;

public class DocumentTests
{
    [Fact]
    public void Rich_text_is_always_normalized()
    {
        var bold = new TextFormat(InlineStyle.Bold);

        var text = RichText.From([new("a", bold), new("", default), new("b", bold), new("c", default)]);

        Assert.Equal([new TextSpan("ab", bold), new TextSpan("c", default)], text.Spans);
        Assert.Equal(text, RichText.From("ab", bold).Append(RichText.From("c")));
    }

    [Theory]
    [InlineData(new[] { 2, 2 }, new[] { 0, 0 })]
    [InlineData(new[] { 0, 3, 3, 1 }, new[] { 0, 1, 1, 1 })]
    [InlineData(new[] { 0, 1, 2, 0, 1 }, new[] { 0, 1, 2, 0, 1 })]
    public void Indents_never_skip_levels(int[] given, int[] expected)
    {
        var document = NoteDocument.Create(given.Select(indent => Of(BlockType.Text, "", indent)));

        Assert.Equal(expected, document.Blocks.Select(block => block.Indent));
    }

    [Fact]
    public void There_is_always_one_block() => Assert.Equal(NoteDocument.Empty, NoteDocument.Create([]));

    [Fact] // F05-35
    public void Numbers_follow_position_and_level()
    {
        var document = NoteDocument.Create(
        [
            Of(BlockType.NumberedList, "1"), Of(BlockType.NumberedList, "a", 1), Of(BlockType.NumberedList, "b", 1),
            Of(BlockType.NumberedList, "i", 2), Of(BlockType.NumberedList, "2"), Of(BlockType.Text, "x"),
            Of(BlockType.NumberedList, "1"),
        ]);

        var markers = Enumerable.Range(0, document.Blocks.Count)
            .Where(index => document.Blocks[index].Type == BlockType.NumberedList)
            .Select(index => ListNumbering.GetMarker(document, index));

        Assert.Equal(["1.", "a.", "b.", "i.", "2.", "1."], markers);
    }

    [Fact]
    public void Long_lists_keep_valid_letters_and_romans()
    {
        var letters = NoteDocument.Create(Enumerable.Range(0, 28).Select(index => Of(BlockType.NumberedList, "", index == 0 ? 0 : 1)));
        var romans = NoteDocument.Create(Enumerable.Range(0, 11).Select(index => Of(BlockType.NumberedList, "", Math.Min(index, 2))));

        Assert.Equal("aa.", ListNumbering.GetMarker(letters, 27));
        Assert.Equal("ix.", ListNumbering.GetMarker(romans, 10));
    }
}
