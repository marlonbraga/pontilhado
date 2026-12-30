using StickyNotions.Domain.Documents;
using StickyNotions.Domain.Editing;
using static StickyNotions.Domain.Documents.Block;

namespace StickyNotions.Domain.Tests;

public class TextCommandsTests
{
    [Theory] // F05-30
    [InlineData(BlockType.Text, BlockType.Text)]
    [InlineData(BlockType.Heading1, BlockType.Text)]
    [InlineData(BlockType.Quote, BlockType.Text)]
    [InlineData(BlockType.BulletedList, BlockType.BulletedList)]
    [InlineData(BlockType.NumberedList, BlockType.NumberedList)]
    [InlineData(BlockType.ToDo, BlockType.ToDo)]
    public void Enter_splits_the_block(BlockType type, BlockType next)
    {
        var session = Editor.With(Of(type, "umdois") with { IsChecked = type == BlockType.ToDo }).CaretAt(0, 2);

        session.Execute(TextCommands.SplitBlock);

        Assert.Equal([$"{type}:um", $"{next}:dois"], session.Dump());
        Assert.False(session.Block(1).IsChecked);
        Assert.Equal(TextSelection.At(1, 0), session.State.Selection);
    }

    [Fact]
    public void Enter_at_the_start_pushes_the_block_down()
    {
        var session = Editor.With(Of(BlockType.Heading1, "Título")).CaretAt(0, 0);

        session.Execute(TextCommands.SplitBlock);

        Assert.Equal(["Text:", "Heading1:Título"], session.Dump());
    }

    [Fact]
    public void Enter_in_an_open_toggle_creates_a_child_and_in_a_collapsed_one_a_sibling()
    {
        var open = Editor.With(Of(BlockType.Toggle, "pai")).CaretAt(0, 3);
        open.Execute(TextCommands.SplitBlock);
        Assert.Equal(["Toggle:pai", ".Text:"], open.Dump());

        var collapsed = Editor
            .With(Of(BlockType.Toggle, "pai") with { IsCollapsed = true }, Of(BlockType.Text, "filho", 1))
            .CaretAt(0, 3);
        collapsed.Execute(TextCommands.SplitBlock);
        Assert.Equal(["Toggle:pai", ".Text:filho", "Toggle:"], collapsed.Dump());
        Assert.True(collapsed.Block().IsCollapsed);
    }

    [Fact] // F05-31
    public void Enter_in_an_empty_item_outdents_and_then_leaves_the_list()
    {
        var session = Editor.With(Of(BlockType.BulletedList, "a"), Of(BlockType.BulletedList, "", 1)).CaretAt(1, 0);

        session.Execute(TextCommands.SplitBlock);
        Assert.Equal(["BulletedList:a", "BulletedList:"], session.Dump());

        session.Execute(TextCommands.SplitBlock);
        Assert.Equal(["BulletedList:a", "Text:"], session.Dump());
    }

    [Fact] // F05-33
    public void Backspace_at_the_start_unformats_then_outdents_then_joins()
    {
        var session = Editor.With(Of(BlockType.Text, "a"), Of(BlockType.ToDo, "b", 1)).CaretAt(1, 0);

        session.Execute(TextCommands.DeleteBackward);
        Assert.Equal(["Text:a", ".Text:b"], session.Dump());

        session.Execute(TextCommands.DeleteBackward);
        Assert.Equal(["Text:a", "Text:b"], session.Dump());

        session.Execute(TextCommands.DeleteBackward);
        Assert.Equal(["Text:ab"], session.Dump());
        Assert.Equal(TextSelection.At(0, 1), session.State.Selection);
    }

    [Fact]
    public void Backspace_below_a_divider_removes_the_divider()
    {
        var session = Editor.With(Of(BlockType.Divider, ""), Of(BlockType.Text, "a")).CaretAt(1, 0);

        session.Execute(TextCommands.DeleteBackward);

        Assert.Equal(["Text:a"], session.Dump());
    }

    [Theory]
    [InlineData("a👨‍👩‍👧")]
    [InlineData("ae\u0301")]
    public void Backspace_removes_a_whole_visible_character(string text)
    {
        var session = Editor.With(Of(BlockType.Text, text)).CaretAt(0, text.Length);

        session.Execute(TextCommands.DeleteBackward);

        Assert.Equal(["Text:a"], session.Dump());
    }

    [Fact]
    public void Backspace_into_a_collapsed_toggle_reveals_it()
    {
        var session = Editor.With(
            Of(BlockType.Toggle, "pai") with { IsCollapsed = true },
            Of(BlockType.Text, "filho", 1),
            Of(BlockType.Text, "fim")).CaretAt(2, 0);

        session.Execute(TextCommands.DeleteBackward);

        Assert.Equal(["Toggle:pai", ".Text:filhofim"], session.Dump());
        Assert.False(session.Block().IsCollapsed);
    }

    [Fact]
    public void Delete_at_the_end_joins_the_next_block()
    {
        var session = Editor.With(Of(BlockType.Text, "a"), Of(BlockType.ToDo, "b")).CaretAt(0, 1);

        session.Execute(TextCommands.DeleteForward);

        Assert.Equal(["Text:ab"], session.Dump());
    }

    [Theory]
    [InlineData("um dois", 7, "um ")]
    [InlineData("um dois  ", 9, "um ")]
    [InlineData("fim...", 6, "fim")]
    public void Delete_word_backward_stops_at_word_boundaries(string text, int caret, string expected)
    {
        var session = Editor.With(Of(BlockType.Text, text)).CaretAt(0, caret);

        session.Execute(TextCommands.DeleteWordBackward);

        Assert.Equal([$"Text:{expected}"], session.Dump());
    }

    [Fact]
    public void Typing_over_a_selection_across_blocks_joins_what_is_left()
    {
        var session = Editor
            .With(Of(BlockType.ToDo, "abc"), Of(BlockType.Text, "meio"), Of(BlockType.Quote, "xyz"))
            .Selecting(0, 1, 2, 2);

        session.Type("-");

        Assert.Equal(["ToDo:a-z"], session.Dump());
        Assert.Equal(TextSelection.At(0, 2), session.State.Selection);
    }

    [Fact] // F05-38
    public void Enter_in_code_adds_a_line_and_leaves_from_an_empty_last_line()
    {
        var session = Editor.Typing("```a");

        session.Execute(TextCommands.SplitBlock);
        Assert.Equal(["Code:a\n"], session.Dump());

        session.Execute(TextCommands.SplitBlock);
        Assert.Equal(["Code:a", "Text:"], session.Dump());
    }

    [Fact]
    public void Tab_in_code_inserts_two_spaces()
    {
        var session = Editor.Typing("```a");

        session.Execute(BlockCommands.Indent);

        Assert.Equal(["Code:a  "], session.Dump());
    }

    [Fact]
    public void Pasted_blocks_merge_with_the_text_around_the_caret()
    {
        var session = Editor.With(Of(BlockType.Text, "inicio fim")).CaretAt(0, 7);

        session.Execute(state => TextCommands.InsertBlocks(state, [Of(BlockType.Text, "A"), Of(BlockType.ToDo, "B")]));

        Assert.Equal(["Text:inicio A", "ToDo:Bfim"], session.Dump());
        Assert.Equal(TextSelection.At(1, 1), session.State.Selection);
    }

    [Fact]
    public void Pasting_into_an_empty_block_keeps_the_pasted_type()
    {
        var session = Editor.Blank();

        session.Execute(state => TextCommands.InsertBlocks(state, [Of(BlockType.Heading1, "T"), Of(BlockType.Divider, "")]));

        Assert.Equal(["Heading1:T", "Divider:", "Text:"], session.Dump());
        Assert.Equal(TextSelection.At(2, 0), session.State.Selection);
    }

    [Fact]
    public void Typing_on_a_divider_starts_a_block_below()
    {
        var session = Editor.With(Of(BlockType.Divider, "")).CaretAt(0, 0);

        session.Type("ab");

        Assert.Equal(["Divider:", "Text:ab"], session.Dump());
    }
}
