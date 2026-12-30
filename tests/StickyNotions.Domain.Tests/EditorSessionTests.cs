using StickyNotions.Domain.Documents;
using StickyNotions.Domain.Editing;
using static StickyNotions.Domain.Documents.Block;

namespace StickyNotions.Domain.Tests;

public class EditorSessionTests
{
    [Fact] // F06-23
    public void Undo_and_redo_go_word_by_word()
    {
        var session = Editor.Typing("um dois");

        session.Undo();
        Assert.Equal(["Text:um"], session.Dump());
        session.Undo();
        Assert.Equal(["Text:"], session.Dump());
        session.Undo();
        session.Redo();
        session.Redo();
        Assert.Equal(["Text:um dois"], session.Dump());
        session.Redo();
        Assert.Equal(["Text:um dois"], session.Dump());
    }

    [Fact]
    public void A_new_change_discards_the_redo_history()
    {
        var session = Editor.Typing("um");
        session.Undo();
        session.Type("x");

        session.Redo();

        Assert.Equal(["Text:x"], session.Dump());
    }

    [Fact]
    public void Undo_reverts_formatting()
    {
        var session = Editor.With(Of(BlockType.Text, "ab")).Selecting(0, 0, 0, 2);
        session.Execute(state => StyleCommands.Toggle(state, InlineStyle.Bold));

        session.Undo();

        Assert.Equal(InlineStyle.None, session.StyleOf("ab"));
        Assert.False(session.State.Selection.IsEmpty);
    }

    [Fact] // F06-24
    public void Select_all_takes_the_block_and_then_everything()
    {
        var session = Editor.With(Of(BlockType.Text, "um"), Of(BlockType.Text, "dois")).CaretAt(0, 1);

        session.Execute(SelectionCommands.SelectAll);
        Assert.Equal(new TextSelection(new(0, 0), new(0, 2)), session.State.Selection);

        session.Execute(SelectionCommands.SelectAll);
        Assert.Equal(new TextSelection(new(0, 0), new(1, 4)), session.State.Selection);
    }

    [Fact]
    public void External_change_enters_the_history()
    {
        var session = Editor.Blank();
        session.AcceptExternalChange(new EditorState(NoteDocument.Create([Of(BlockType.Text, "漢字")]), TextSelection.At(0, 2)));

        session.Undo();

        Assert.Equal(["Text:"], session.Dump());
    }
}
