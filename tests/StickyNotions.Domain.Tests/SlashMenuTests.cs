using StickyNotions.Domain.Documents;
using StickyNotions.Domain.Editing;

namespace StickyNotions.Domain.Tests;

public class SlashMenuTests
{
    [Theory] // F06-30
    [InlineData("/", "")]
    [InlineData("/tit", "tit")]
    [InlineData("texto /h1", "h1")]
    [InlineData("e/ou", null)]
    [InlineData("texto", null)]
    [InlineData("```/", null)]
    public void Query_is_the_text_after_the_slash(string typed, string? expected) =>
        Assert.Equal(expected, SlashMenu.GetQuery(Editor.Typing(typed).State));

    [Theory] // F06-31
    [InlineData("titulo 1", BlockType.Heading1)]
    [InlineData("h1", BlockType.Heading1)]
    [InlineData("TODO", BlockType.ToDo)]
    [InlineData("tarefa", BlockType.ToDo)]
    [InlineData("cita", BlockType.Quote)]
    [InlineData("divid", BlockType.Divider)]
    public void Search_accepts_portuguese_and_english_without_accents(string query, BlockType expected) =>
        Assert.Equal(expected, Assert.Single(SlashMenu.Search(query)).Type);

    [Fact] // F06-34
    public void Search_without_matches_is_empty()
    {
        Assert.Empty(SlashMenu.Search("xyz"));
        Assert.Empty(SlashMenu.Search(" "));
        Assert.Equal(SlashMenu.Items.Count, SlashMenu.Search("").Count);
    }

    [Fact] // F06-33
    public void Apply_removes_the_command_and_converts()
    {
        var session = Editor.Typing("comprar /todo");

        session.Execute(state => SlashMenu.Apply(state, SlashMenu.Search("todo")[0]));

        Assert.Equal(["ToDo:comprar "], session.Dump());
    }
}
