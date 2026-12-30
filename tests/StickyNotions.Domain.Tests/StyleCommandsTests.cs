using StickyNotions.Domain.Documents;
using StickyNotions.Domain.Editing;
using static StickyNotions.Domain.Documents.Block;

namespace StickyNotions.Domain.Tests;

public class StyleCommandsTests
{
    [Fact]
    public void Toggle_completes_a_partial_style_and_then_removes_it()
    {
        var session = Editor.With(Of(BlockType.Text, "abcd")).Selecting(0, 0, 0, 2);
        session.Execute(state => StyleCommands.Toggle(state, InlineStyle.Bold));
        session.Selecting(0, 0, 0, 4);

        Assert.False(StyleCommands.IsActive(session.State, InlineStyle.Bold));
        session.Execute(state => StyleCommands.Toggle(state, InlineStyle.Bold));
        Assert.Equal(InlineStyle.Bold, session.StyleOf("abcd"));

        session.Execute(state => StyleCommands.Toggle(state, InlineStyle.Bold));
        Assert.Equal(InlineStyle.None, session.StyleOf("abcd"));
    }

    [Fact]
    public void Toggle_spans_blocks_and_skips_code_blocks()
    {
        var session = Editor.With(Of(BlockType.Text, "ab"), Of(BlockType.Code, "x"), Of(BlockType.Text, "cd")).Selecting(0, 1, 2, 1);

        session.Execute(state => StyleCommands.Toggle(state, InlineStyle.Underline));

        Assert.Equal(InlineStyle.Underline, session.StyleOf("b"));
        Assert.Equal(InlineStyle.None, session.StyleOf("x", 1));
        Assert.Equal(InlineStyle.Underline, session.StyleOf("c", 2));
        Assert.True(StyleCommands.IsActive(session.State, InlineStyle.Underline));
    }

    [Fact]
    public void Toggle_without_selection_applies_to_the_next_text()
    {
        var session = Editor.Typing("a");
        session.Execute(state => StyleCommands.Toggle(state, InlineStyle.Italic));
        session.Type("bc");
        session.Execute(state => StyleCommands.Toggle(state, InlineStyle.Italic));
        session.Type("d");

        Assert.Equal(InlineStyle.Italic, session.StyleOf("bc"));
        Assert.Equal(InlineStyle.None, session.StyleOf("d"));
    }

    [Theory] // F06-05
    [InlineData("https://exemplo.com/a", "https://exemplo.com/a")]
    [InlineData("exemplo.com", "https://exemplo.com")]
    [InlineData("mailto:a@b.c", "mailto:a@b.c")]
    [InlineData("javascript:alert(1)", null)]
    [InlineData("file:///c:/windows", null)]
    [InlineData("não é link", null)]
    public void Only_safe_links_are_accepted(string address, string? expected)
    {
        var session = Editor.With(Of(BlockType.Text, "aqui")).Selecting(0, 0, 0, 4);

        session.Execute(state => StyleCommands.SetLink(state, address));

        Assert.Equal(expected, StyleCommands.CurrentLink(session.State));
    }

    [Fact]
    public void Empty_address_removes_the_link()
    {
        var session = Editor.With(Of(BlockType.Text, "aqui")).Selecting(0, 0, 0, 4);
        session.Execute(state => StyleCommands.SetLink(state, "exemplo.com"));

        session.Execute(state => StyleCommands.SetLink(state, ""));

        Assert.Null(StyleCommands.CurrentLink(session.State));
    }
}
