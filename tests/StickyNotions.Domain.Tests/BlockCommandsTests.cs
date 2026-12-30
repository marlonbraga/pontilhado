using StickyNotions.Domain.Documents;
using StickyNotions.Domain.Editing;
using static StickyNotions.Domain.Documents.Block;

namespace StickyNotions.Domain.Tests;

public class BlockCommandsTests
{
    private static Block Item(string text, int indent = 0) => Of(BlockType.BulletedList, text, indent);

    [Fact] // F05-34
    public void Tab_indents_with_children_and_only_one_level_below_the_previous()
    {
        var session = Editor.With(Item("a"), Item("b"), Item("c", 1)).CaretAt(1, 0);

        session.Execute(BlockCommands.Indent);
        session.Execute(BlockCommands.Indent);

        Assert.Equal(["BulletedList:a", ".BulletedList:b", "..BulletedList:c"], session.Dump());
    }

    [Fact]
    public void Shift_tab_outdents_with_children()
    {
        var session = Editor.With(Item("a"), Item("b", 1), Item("c", 2)).CaretAt(1, 0);

        session.Execute(BlockCommands.Outdent);

        Assert.Equal(["BulletedList:a", "BulletedList:b", ".BulletedList:c"], session.Dump());
    }

    [Fact]
    public void First_block_cannot_be_indented()
    {
        var session = Editor.With(Item("a")).CaretAt(0, 0);

        session.Execute(BlockCommands.Indent);

        Assert.Equal(["BulletedList:a"], session.Dump());
    }

    [Fact] // F06-10 a F06-16
    public void Setting_the_same_type_twice_returns_to_text()
    {
        var session = Editor.With(Of(BlockType.Text, "a"), Of(BlockType.Quote, "b")).Selecting(0, 0, 1, 1);

        session.Execute(state => BlockCommands.SetType(state, BlockType.ToDo));
        Assert.Equal(["ToDo:a", "ToDo:b"], session.Dump());

        session.Execute(state => BlockCommands.SetType(state, BlockType.ToDo));
        Assert.Equal(["Text:a", "Text:b"], session.Dump());
    }

    [Fact] // F05-36, F06-20
    public void Activate_toggles_a_task_and_a_toggle()
    {
        var session = Editor.With(Of(BlockType.ToDo, "a"), Of(BlockType.Toggle, "b")).CaretAt(0, 0);

        session.Execute(BlockCommands.Activate);
        session.CaretAt(1, 0).Execute(BlockCommands.Activate);

        Assert.True(session.Block(0).IsChecked);
        Assert.True(session.Block(1).IsCollapsed);
    }

    [Fact] // F05-37
    public void Collapsing_hides_children_and_rescues_the_caret()
    {
        var session = Editor.With(Of(BlockType.Toggle, "pai"), Item("f", 1), Item("n", 2), Item("x")).CaretAt(2, 1);

        session.Execute(state => BlockCommands.ToggleCollapsed(state, 0));

        Assert.Equal([0, 3], session.State.Document.VisibleIndices());
        Assert.Equal(TextSelection.At(0, 3), session.State.Selection);
    }

    [Fact] // F06-21
    public void Duplicate_copies_the_block_with_children_and_moves_to_the_copy()
    {
        var session = Editor.With(Item("a"), Item("b", 1), Item("c")).CaretAt(0, 1);

        session.Execute(BlockCommands.Duplicate);

        Assert.Equal(["BulletedList:a", ".BulletedList:b", "BulletedList:a", ".BulletedList:b", "BulletedList:c"], session.Dump());
        Assert.Equal(TextSelection.At(2, 1), session.State.Selection);
    }

    [Fact] // F06-22
    public void Blocks_move_past_whole_siblings()
    {
        var session = Editor.With(Item("a"), Item("a1", 1), Item("b"), Item("b1", 1)).CaretAt(2, 1);

        session.Execute(BlockCommands.MoveUp);
        Assert.Equal(["BulletedList:b", ".BulletedList:b1", "BulletedList:a", ".BulletedList:a1"], session.Dump());
        Assert.Equal(TextSelection.At(0, 1), session.State.Selection);

        session.Execute(BlockCommands.MoveDown);
        Assert.Equal(["BulletedList:a", ".BulletedList:a1", "BulletedList:b", ".BulletedList:b1"], session.Dump());
        Assert.Equal(TextSelection.At(2, 1), session.State.Selection);
    }

    [Fact]
    public void Moving_at_the_edges_does_nothing()
    {
        var session = Editor.With(Item("a"), Item("b")).CaretAt(0, 0);
        session.Execute(BlockCommands.MoveUp);
        session.CaretAt(1, 0).Execute(BlockCommands.MoveDown);

        Assert.Equal(["BulletedList:a", "BulletedList:b"], session.Dump());
    }
}
