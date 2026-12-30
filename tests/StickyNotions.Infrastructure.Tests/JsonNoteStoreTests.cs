using StickyNotions.Application;
using StickyNotions.Domain.Documents;
using StickyNotions.Domain.Notes;

namespace StickyNotions.Infrastructure.Tests;

public sealed class JsonNoteStoreTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("sticky-notions-").FullName;
    private readonly string _directory;
    private readonly JsonNoteStore _store;

    public JsonNoteStoreTests()
    {
        _directory = Path.Combine(_root, "notas");
        _store = new JsonNoteStore(_directory);
    }

    public void Dispose() => Directory.Delete(_root, recursive: true);

    [Fact] // F09-01
    public void Everything_survives_a_round_trip()
    {
        Tag.TryCreate("casa", out var tag);
        var text = RichText.From(
        [
            new("ação → ", default),
            new("forte", new(InlineStyle.Bold | InlineStyle.Highlight)),
            new("site", new(InlineStyle.None, "https://exemplo.com")),
        ]);
        var note = NewNote() with
        {
            Color = NoteColor.Lilac,
            Bounds = new NoteBounds(-10.5, 20, 333, 222),
            IsVisible = false,
            IsAlwaysOnTop = false,
            Document = NoteDocument.Create(
            [
                new Block(BlockType.Toggle, text, IsCollapsed: true),
                new Block(BlockType.ToDo, RichText.From("feito"), 1, IsChecked: true),
                new Block(BlockType.Divider, RichText.Empty),
                new Block(BlockType.Code, RichText.From("a\n  b")),
            ]),
        };
        note = note.AddTag(tag!);

        _store.Save(note);
        var loaded = Assert.Single(_store.Load().Notes);

        Assert.Equal(note.Document, loaded.Document);
        Assert.Equal(note.Tags.AsEnumerable(), loaded.Tags.AsEnumerable());
        Assert.Equal(note with { Tags = [] }, loaded with { Tags = [] });
    }

    [Fact]
    public void Files_are_readable_by_people()
    {
        var note = NewNote() with { Document = NoteDocument.Create([Block.Of(BlockType.ToDo, "comprar pão → já")]) };

        _store.Save(note);
        var json = File.ReadAllText(PathOf(note.Id));

        Assert.Contains("comprar pão → já", json, StringComparison.Ordinal);
        Assert.Contains("\"type\": \"toDo\"", json, StringComparison.Ordinal);
    }

    [Fact] // F01-03
    public void First_run_is_when_the_folder_does_not_exist()
    {
        Assert.True(_store.Load().IsFirstRun);
        Assert.False(_store.Load().IsFirstRun);
    }

    [Fact] // F09-04
    public void Saving_again_replaces_and_leaves_no_temporary_file()
    {
        var note = NewNote();
        _store.Save(note);
        _store.Save(note with { Color = NoteColor.Pink });

        Assert.Single(Directory.GetFiles(_directory));
        Assert.Equal(NoteColor.Pink, Assert.Single(_store.Load().Notes).Color);
    }

    [Theory] // F09-05
    [InlineData("")]
    [InlineData("{ \"version\": 1, \"blo")]
    [InlineData("[]")]
    [InlineData("null")]
    [InlineData("{ \"version\": 1 }")]
    [InlineData("{ \"version\": \"x\" }")]
    public void Corrupted_file_is_set_aside_and_the_others_load(string content)
    {
        var good = NewNote();
        _store.Save(good);
        var bad = PathOf(Guid.NewGuid());
        File.WriteAllText(bad, content);

        var result = _store.Load();

        Assert.Equal(good.Id, Assert.Single(result.Notes).Id);
        Assert.Single(result.Warnings);
        Assert.False(File.Exists(bad));
        Assert.Equal(content, File.ReadAllText(bad + ".corrompido"));
    }

    [Fact] // F09-07
    public void File_from_a_newer_version_is_left_untouched()
    {
        var path = PathOf(Guid.NewGuid());
        Directory.CreateDirectory(_directory);
        File.WriteAllText(path, "{ \"version\": 99, \"novidade\": true }");

        var result = _store.Load();

        Assert.Empty(result.Notes);
        Assert.Single(result.Warnings);
        Assert.True(File.Exists(path));
    }

    [Fact] // F09-06
    public void Write_failure_becomes_a_store_exception()
    {
        File.WriteAllText(_directory, "um arquivo no lugar da pasta");

        Assert.Throws<NoteStoreException>(() => _store.Save(NewNote()));
    }

    [Fact]
    public void Deleting_twice_is_harmless()
    {
        var note = NewNote();
        _store.Save(note);

        _store.Delete(note.Id);
        _store.Delete(note.Id);

        Assert.Empty(_store.Load().Notes);
    }

    private static Note NewNote() => new()
    {
        Id = Guid.NewGuid(),
        CreatedAt = new DateTimeOffset(2026, 1, 2, 3, 4, 5, TimeSpan.Zero),
        UpdatedAt = new DateTimeOffset(2026, 2, 3, 4, 5, 6, TimeSpan.Zero),
    };

    private string PathOf(Guid id) => Path.Combine(_directory, id + ".json");
}
