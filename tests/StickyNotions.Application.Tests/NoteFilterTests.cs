using StickyNotions.Domain.Documents;
using StickyNotions.Domain.Notes;

namespace StickyNotions.Application.Tests;

public class NoteFilterTests
{
    private static readonly Tag Home = TagOf("Casa");
    private static readonly Note Shopping = NoteOf("Comprar pão e café", 1).AddTag(Home);
    private static readonly Note Meeting = NoteOf("Reunião às 10h", 3);
    private static readonly Note Hidden = NoteOf("Ideia de café", 2) with { IsVisible = false };
    private static readonly Note[] All = [Shopping, Meeting, Hidden];

    [Fact] // F08-01
    public void Most_recent_comes_first() => Assert.Equal([Meeting, Hidden, Shopping], new NoteFilter().Apply(All));

    [Theory] // F08-03
    [InlineData("reuniao", "Reunião às 10h")]
    [InlineData("PAO comprar", "Comprar pão e café")]
    [InlineData("#casa", "Comprar pão e café")]
    public void Search_ignores_accents_case_and_word_order(string query, string expected) =>
        Assert.Equal(expected, Assert.Single(new NoteFilter(query).Apply(All)).Document.ToPlainText());

    [Fact] // F08-04
    public void Criteria_add_up()
    {
        Assert.Equal([Hidden], new NoteFilter("café", VisibilityFilter.Hidden).Apply(All));
        Assert.Equal([Shopping], new NoteFilter("café", VisibilityFilter.Visible).Apply(All));
        Assert.Equal([Shopping], new NoteFilter(Tag: Home).Apply(All));
        Assert.Empty(new NoteFilter("café", VisibilityFilter.Hidden, Home).Apply(All));
    }

    private static Tag TagOf(string name) => Tag.TryCreate(name, out var tag) ? tag : throw new ArgumentException(name);

    private static Note NoteOf(string text, int minute) => new()
    {
        Id = Guid.NewGuid(),
        CreatedAt = default,
        UpdatedAt = DateTimeOffset.UnixEpoch.AddMinutes(minute),
        Document = NoteDocument.Create([Block.Of(BlockType.Text, text)]),
    };
}
