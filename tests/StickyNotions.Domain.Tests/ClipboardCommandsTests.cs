using StickyNotions.Domain.Documents;
using StickyNotions.Domain.Editing;
using static StickyNotions.Domain.Documents.Block;

namespace StickyNotions.Domain.Tests;

public class ClipboardCommandsTests
{
    [Fact]
    public void Part_of_a_block_is_copied_without_its_type()
    {
        var session = Editor.With(Of(BlockType.Heading1, "título")).Selecting(0, 0, 0, 3);

        Assert.Equal([Of(BlockType.Text, "tít")], ClipboardCommands.Extract(session.State).Blocks);
    }

    [Fact]
    public void Several_blocks_keep_their_types()
    {
        var session = Editor.With(Of(BlockType.ToDo, "um"), Of(BlockType.Quote, "dois")).Selecting(0, 1, 1, 2);

        Assert.Equal([Of(BlockType.ToDo, "m"), Of(BlockType.Quote, "do")], ClipboardCommands.Extract(session.State).Blocks);
    }

    [Fact]
    public void Markdown_is_interpreted_when_pasting()
    {
        var session = Editor.Blank();

        session.Execute(state => ClipboardCommands.Paste(state, "# T\r\n- [x] feito\r\n"));

        Assert.Equal(["Heading1:T", "ToDo:feito"], session.Dump());
        Assert.True(session.Block(1).IsChecked);
    }

    [Fact]
    public void Pasting_into_code_is_literal()
    {
        var session = Editor.Typing("```");

        session.Execute(state => ClipboardCommands.Paste(state, "# a\n- b"));

        Assert.Equal(["Code:# a\n- b"], session.Dump());
    }

    [Fact] // F06-05
    public void Address_over_a_selection_becomes_a_link()
    {
        var session = Editor.With(Of(BlockType.Text, "veja aqui")).Selecting(0, 5, 0, 9);

        session.Execute(state => ClipboardCommands.Paste(state, "https://exemplo.com"));

        Assert.Equal(["Text:veja aqui"], session.Dump());
        Assert.Equal("https://exemplo.com", session.Block().Text.Spans[^1].Format.Link);
    }
}
