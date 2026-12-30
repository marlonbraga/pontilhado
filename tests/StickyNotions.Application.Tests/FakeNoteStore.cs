using StickyNotions.Domain.Notes;

namespace StickyNotions.Application.Tests;

internal sealed class FakeNoteStore : INoteStore
{
    public Dictionary<Guid, Note> Saved { get; } = [];

    public int SaveCount { get; private set; }

    public bool IsFirstRun { get; init; }

    public bool IsBroken { get; set; }

    public NoteStoreContent Load() => new([.. Saved.Values], IsFirstRun, []);

    public void Save(Note note)
    {
        ThrowIfBroken();
        SaveCount++;
        Saved[note.Id] = note;
    }

    public void Delete(Guid id)
    {
        ThrowIfBroken();
        Saved.Remove(id);
    }

    private void ThrowIfBroken()
    {
        if (IsBroken)
        {
            throw new NoteStoreException("disco cheio");
        }
    }
}
