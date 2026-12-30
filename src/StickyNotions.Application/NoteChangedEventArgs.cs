using StickyNotions.Domain.Notes;

namespace StickyNotions.Application;

public enum NoteChangeKind
{
    Created,
    Updated,
    Deleted,
}

public sealed class NoteChangedEventArgs(NoteChangeKind kind, Note note) : EventArgs
{
    public NoteChangeKind Kind { get; } = kind;

    public Note Note { get; } = note;
}
