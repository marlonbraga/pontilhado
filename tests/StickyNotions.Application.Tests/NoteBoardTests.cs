using Microsoft.Extensions.Time.Testing;
using StickyNotions.Domain.Documents;
using StickyNotions.Domain.Notes;

namespace StickyNotions.Application.Tests;

public sealed class NoteBoardTests : IDisposable
{
    private readonly FakeTimeProvider _time = new(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero));
    private readonly FakeNoteStore _store = new();
    private readonly AutoSaver _saver;
    private readonly NoteBoard _board;
    private readonly List<NoteChangeKind> _changes = [];

    public NoteBoardTests()
    {
        _saver = new AutoSaver(_store, _time);
        _board = new NoteBoard(_store, _saver, _time);
        _board.Changed += (_, change) => _changes.Add(change.Kind);
    }

    public void Dispose() => _saver.Dispose();

    [Fact] // F01-01
    public void New_note_is_blank_visible_and_on_top()
    {
        var note = _board.Create();

        Assert.True(note.Document.IsBlank);
        Assert.True(note.IsVisible);
        Assert.True(note.IsAlwaysOnTop);
        Assert.Equal([NoteChangeKind.Created], _changes);
    }

    [Fact] // F01-02
    public void Note_created_from_another_inherits_color_and_does_not_cover_it()
    {
        var first = _board.Create();
        _board.SetColor(first.Id, NoteColor.Green);

        var second = _board.Create(first.Id);
        var third = _board.Create(first.Id);

        Assert.Equal(NoteColor.Green, second.Color);
        Assert.Equal(3, new[] { first.Bounds.Left, second.Bounds.Left, third.Bounds.Left }.Distinct().Count());
    }

    [Fact] // F01-03
    public void Welcome_note_appears_only_on_the_first_run()
    {
        var store = new FakeNoteStore { IsFirstRun = true };
        using var saver = new AutoSaver(store, _time);
        var firstRun = new NoteBoard(store, saver, _time);

        firstRun.Load();
        _board.Load();

        Assert.False(Assert.Single(firstRun.Notes).Document.IsBlank);
        Assert.Empty(_board.Notes);
    }

    [Fact] // F01-05
    public void Hiding_keeps_the_note_and_its_edit_date()
    {
        var note = _board.Create();
        _time.Advance(TimeSpan.FromMinutes(1));

        _board.SetVisibility(note.Id, false);
        _saver.Flush();

        Assert.False(_store.Saved[note.Id].IsVisible);
        Assert.Equal(note.UpdatedAt, _board.Find(note.Id)!.UpdatedAt);
    }

    [Fact] // F01-04
    public void Editing_updates_the_date_and_is_saved()
    {
        var note = _board.Create();
        var document = NoteDocument.Create([Block.Of(BlockType.ToDo, "oi")]);
        _time.Advance(TimeSpan.FromMinutes(1));

        _board.SetDocument(note.Id, document);
        _time.Advance(AutoSaver.MaxDelay);

        Assert.Equal(document, _store.Saved[note.Id].Document);
        Assert.Equal(note.UpdatedAt.AddMinutes(1), _store.Saved[note.Id].UpdatedAt);
    }

    [Fact]
    public void Repeating_a_value_does_not_notify()
    {
        var note = _board.Create();
        _changes.Clear();

        _board.SetColor(note.Id, note.Color);
        _board.SetDocument(note.Id, NoteDocument.Create([Block.Empty]));
        _board.SetBounds(note.Id, note.Bounds);

        Assert.Empty(_changes);
    }

    [Fact] // F01-08
    public void Deleting_removes_the_note_and_the_file()
    {
        var note = _board.Create();
        _saver.Flush();

        _board.Delete(note.Id);

        Assert.Empty(_board.Notes);
        Assert.Empty(_store.Saved);
    }

    [Fact]
    public void Note_stays_when_the_file_cannot_be_deleted()
    {
        var note = _board.Create();
        _store.IsBroken = true;

        Assert.Throws<NoteStoreException>(() => _board.Delete(note.Id));

        Assert.NotNull(_board.Find(note.Id));
        _store.IsBroken = false;
    }

    [Fact] // F04
    public void Tags_reuse_the_known_spelling()
    {
        var first = _board.Create();
        var second = _board.Create();

        Assert.True(_board.AddTag(first.Id, "Casa"));
        Assert.True(_board.AddTag(second.Id, "#casa"));
        Assert.False(_board.AddTag(second.Id, "  "));

        Assert.Equal("Casa", Assert.Single(_board.AllTags()).Name);
        Assert.Equal("Casa", Assert.Single(_board.Find(second.Id)!.Tags).Name);
    }

    [Fact] // F08-07
    public void All_notes_can_be_hidden_and_shown()
    {
        _board.Create();
        _board.Create();

        _board.SetVisibilityOfAll(false);
        Assert.DoesNotContain(_board.Notes, note => note.IsVisible);

        _board.SetVisibilityOfAll(true);
        Assert.DoesNotContain(_board.Notes, note => !note.IsVisible);
    }
}
