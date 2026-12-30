using StickyNotions.Domain.Documents;
using StickyNotions.Domain.Notes;

namespace StickyNotions.Application;

/// <summary>
/// Todos os post-its do usuário e os casos de uso sobre eles. É a única porta de entrada para
/// alterar um post-it; telas reagem a <see cref="Changed"/>. Deve ser usado por uma única thread.
/// </summary>
public sealed class NoteBoard(INoteStore store, AutoSaver saver, TimeProvider time)
{
    /// <summary>Distância entre um post-it e o criado a partir dele (F01-02).</summary>
    private const double CascadeOffset = 36;

    private readonly Dictionary<Guid, Note> _notes = [];

    public event EventHandler<NoteChangedEventArgs>? Changed;

    public IReadOnlyCollection<Note> Notes => _notes.Values;

    /// <summary>Carrega os post-its gravados e devolve os avisos de leitura.</summary>
    public IReadOnlyList<string> Load()
    {
        var content = store.Load();
        foreach (var note in content.Notes)
        {
            _notes[note.Id] = note;
        }

        if (content.IsFirstRun)
        {
            Add(NewNote() with { Document = WelcomeNote.Document, Bounds = WelcomeNote.Bounds });
        }

        return content.Warnings;
    }

    public Note? Find(Guid id) => _notes.GetValueOrDefault(id);

    /// <summary>Cria um post-it vazio. A partir de outro, herda a cor e aparece ao lado (F01-02).</summary>
    public Note Create(Guid? nearId = null)
    {
        var note = NewNote();
        if (nearId is { } id && Find(id) is { } near)
        {
            note = note with
            {
                Color = near.Color,
                Bounds = (NoteBounds.Default with { Left = near.Bounds.Left, Top = near.Bounds.Top }).Offset(CascadeOffset),
            };
        }

        while (_notes.Values.Any(existing => existing.IsVisible && IsSamePlace(existing.Bounds, note.Bounds)))
        {
            note = note with { Bounds = note.Bounds.Offset(CascadeOffset) };
        }

        return Add(note);
    }

    public void SetDocument(Guid id, NoteDocument document) =>
        Edit(id, note => note.Document.Equals(document) ? note : note with { Document = document });

    public void SetColor(Guid id, NoteColor color) => Edit(id, note => note with { Color = color });

    /// <summary>Adiciona uma tag digitada pelo usuário. Devolve falso se o nome não é válido.</summary>
    public bool AddTag(Guid id, string name)
    {
        if (!Tag.TryCreate(name, out var tag))
        {
            return false;
        }

        // Reaproveita a grafia já usada em outros post-its, para "casa" e "Casa" não aparecerem como duas tags.
        var known = AllTags().FirstOrDefault(tag.Equals) ?? tag;
        Edit(id, note => note.AddTag(known));
        return true;
    }

    public void RemoveTag(Guid id, Tag tag) => Edit(id, note => note.RemoveTag(tag));

    public void SetBounds(Guid id, NoteBounds bounds) => Update(id, note => note with { Bounds = bounds });

    public void SetAlwaysOnTop(Guid id, bool isAlwaysOnTop) => Update(id, note => note with { IsAlwaysOnTop = isAlwaysOnTop });

    public void SetVisibility(Guid id, bool isVisible) => Update(id, note => note with { IsVisible = isVisible });

    public void SetVisibilityOfAll(bool isVisible)
    {
        foreach (var id in _notes.Keys.ToList())
        {
            SetVisibility(id, isVisible);
        }
    }

    /// <summary>Exclui definitivamente. Se o arquivo não puder ser removido, o post-it permanece.</summary>
    public void Delete(Guid id)
    {
        if (Find(id) is { } note)
        {
            saver.Delete(id);
            _notes.Remove(id);
            Changed?.Invoke(this, new NoteChangedEventArgs(NoteChangeKind.Deleted, note));
        }
    }

    public IReadOnlyList<Tag> AllTags() =>
        [.. _notes.Values.SelectMany(note => note.Tags).Distinct().OrderBy(tag => tag.Name, StringComparer.CurrentCultureIgnoreCase)];

    private static bool IsSamePlace(NoteBounds first, NoteBounds second) =>
        Math.Abs(first.Left - second.Left) < CascadeOffset / 2 && Math.Abs(first.Top - second.Top) < CascadeOffset / 2;

    private Note NewNote()
    {
        var now = time.GetUtcNow();
        return new Note { Id = Guid.NewGuid(), CreatedAt = now, UpdatedAt = now };
    }

    private Note Add(Note note)
    {
        _notes.Add(note.Id, note);
        saver.Enqueue(note);
        Changed?.Invoke(this, new NoteChangedEventArgs(NoteChangeKind.Created, note));
        return note;
    }

    /// <summary>Mudança que conta como edição e, portanto, atualiza a data.</summary>
    private void Edit(Guid id, Func<Note, Note> change) => Update(id, note =>
    {
        var changed = change(note);
        return changed == note ? note : changed with { UpdatedAt = time.GetUtcNow() };
    });

    private void Update(Guid id, Func<Note, Note> change)
    {
        if (Find(id) is not { } current || change(current) is var updated && updated == current)
        {
            return;
        }

        _notes[id] = updated;
        saver.Enqueue(updated);
        Changed?.Invoke(this, new NoteChangedEventArgs(NoteChangeKind.Updated, updated));
    }
}
