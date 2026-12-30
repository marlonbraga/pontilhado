using StickyNotions.Desktop.Notes;
using StickyNotions.Domain.Notes;

namespace StickyNotions.Desktop.Tests;

public sealed class NoteMenuViewModelTests : IDisposable
{
    private readonly TestBoard _test = new();

    public void Dispose() => _test.Dispose();

    [Fact] // F01-07
    public void Delete_asks_for_confirmation() => UiThread.Run(() =>
    {
        var note = _test.AddNote("importante");
        var menu = MenuOf(note);

        menu.DeleteCommand.Execute(null);
        Assert.Equal("Confirmar exclusão", menu.DeleteLabel);
        Assert.NotNull(_test.Board.Find(note.Id));

        menu.DeleteCommand.Execute(null);
        Assert.Null(_test.Board.Find(note.Id));
    });

    [Fact] // F01-07
    public void Blank_note_is_deleted_at_once() => UiThread.Run(() =>
    {
        var note = _test.AddNote("  ");

        MenuOf(note).DeleteCommand.Execute(null);

        Assert.Null(_test.Board.Find(note.Id));
    });

    [Fact]
    public void Reopening_the_menu_forgets_the_confirmation() => UiThread.Run(() =>
    {
        var menu = MenuOf(_test.AddNote("importante"));
        menu.DeleteCommand.Execute(null);

        menu.Reset();

        Assert.Equal("Excluir", menu.DeleteLabel);
    });

    [Fact]
    public void Delete_failure_is_shown() => UiThread.Run(() =>
    {
        var note = _test.AddNote("");
        _test.Store.IsBroken = true;

        MenuOf(note).DeleteCommand.Execute(null);

        Assert.Equal(["arquivo em uso"], _test.Shell.Errors);
        Assert.NotNull(_test.Board.Find(note.Id));
    });

    [Fact] // F03-03 e F04-01
    public void Color_and_tags_change_the_note() => UiThread.Run(() =>
    {
        var note = _test.AddNote("a");
        var menu = MenuOf(note);

        menu.SetColorCommand.Execute(menu.Colors.Single(option => option.Theme.Key == NoteColor.Blue));
        menu.NewTag = "#casa";
        menu.AddTagCommand.Execute(null);

        var changed = _test.Board.Find(note.Id)!;
        Assert.Equal(NoteColor.Blue, changed.Color);
        Assert.Equal("casa", Assert.Single(changed.Tags).Name);
        Assert.Empty(menu.NewTag);
    });

    private NoteMenuViewModel MenuOf(Note note) => new(_test.Board, _test.Shell, note, isInNoteWindow: true);
}
