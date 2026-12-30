using StickyNotions.Application;
using StickyNotions.Desktop.Shell;
using StickyNotions.Domain.Documents;
using StickyNotions.Domain.Notes;

namespace StickyNotions.Desktop.Tests;

internal sealed class FakeShell : IShell
{
    public List<Guid> Focused { get; } = [];

    public List<string> Errors { get; } = [];

    public int ManagerOpenings { get; private set; }

    public void OpenManager() => ManagerOpenings++;

    public void FocusNote(Guid id) => Focused.Add(id);

    public void ShowError(string message) => Errors.Add(message);
}

internal sealed class MemoryStore : INoteStore
{
    public bool IsBroken { get; set; }

    public NoteStoreContent Load() => new([], IsFirstRun: false, []);

    public void Save(Note note)
    {
    }

    public void Delete(Guid id)
    {
        if (IsBroken)
        {
            throw new NoteStoreException("arquivo em uso");
        }
    }
}

/// <summary>Quadro de post-its em memória para testar telas.</summary>
internal sealed class TestBoard : IDisposable
{
    private readonly AutoSaver _saver;

    public TestBoard()
    {
        _saver = new AutoSaver(Store, TimeProvider.System);
        Board = new NoteBoard(Store, _saver, TimeProvider.System);
    }

    public MemoryStore Store { get; } = new();

    public NoteBoard Board { get; }

    public FakeShell Shell { get; } = new();

    public Note AddNote(string text)
    {
        var note = Board.Create();
        Board.SetDocument(note.Id, NoteDocument.Create([Block.Of(BlockType.Text, text)]));
        return Board.Find(note.Id)!;
    }

    public void Dispose() => _saver.Dispose();
}
