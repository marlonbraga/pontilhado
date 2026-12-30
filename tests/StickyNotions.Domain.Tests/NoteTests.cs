using StickyNotions.Domain.Notes;

namespace StickyNotions.Domain.Tests;

public class NoteTests
{
    private static readonly NoteBounds Screen = new(0, 0, 1920, 1040);

    private static Tag TagOf(string name) => Tag.TryCreate(name, out var tag) ? tag : throw new ArgumentException(name);

    [Theory] // F04-03 e F04-05
    [InlineData("  casa  ", "casa")]
    [InlineData("#casa", "casa")]
    [InlineData("lista   de\tcompras", "lista de compras")]
    [InlineData("1234567890123456789012345678901234", "123456789012345678901234567890")]
    public void Tag_names_are_cleaned(string typed, string expected) => Assert.Equal(expected, TagOf(typed).Name);

    [Theory]
    [InlineData("")]
    [InlineData(" # ")]
    [InlineData(null)]
    public void Blank_tags_are_rejected(string? typed) => Assert.False(Tag.TryCreate(typed, out _));

    [Fact] // F04-02 e F04-04
    public void Tags_ignore_case()
    {
        var note = new Note { Id = Guid.NewGuid(), CreatedAt = default, UpdatedAt = default }.AddTag(TagOf("Casa"));

        Assert.Same(note, note.AddTag(TagOf("casa")));
        Assert.Empty(note.RemoveTag(TagOf("CASA")).Tags);
    }

    [Fact] // F02-07
    public void Reachable_notes_do_not_move()
    {
        NoteBounds second = new(1920, 0, 1920, 1040);
        NoteBounds note = new(2000, 50, 300, 300);

        Assert.Equal(note, note.EnsureReachable([Screen, second]));
    }

    [Theory]
    [InlineData(5000, 5000, 1620, 740)]
    [InlineData(-900, 100, 0, 100)]
    [InlineData(100, -200, 100, 0)]
    [InlineData(100, 1035, 100, 740)]
    public void Unreachable_notes_come_back_to_the_first_screen(double left, double top, double expectedLeft, double expectedTop) =>
        Assert.Equal(new NoteBounds(expectedLeft, expectedTop, 300, 300), new NoteBounds(left, top, 300, 300).EnsureReachable([Screen]));
}
