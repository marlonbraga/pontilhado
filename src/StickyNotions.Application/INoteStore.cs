using StickyNotions.Domain.Notes;

namespace StickyNotions.Application;

/// <summary>Armazenamento de post-its. Falhas de gravação são sinalizadas com <see cref="NoteStoreException"/>.</summary>
public interface INoteStore
{
    NoteStoreContent Load();

    void Save(Note note);

    void Delete(Guid id);
}

/// <param name="Notes">Post-its lidos com sucesso.</param>
/// <param name="IsFirstRun">Verdadeiro se nada foi gravado neste computador ainda.</param>
/// <param name="Warnings">Problemas encontrados que não impediram a abertura.</param>
public sealed record NoteStoreContent(IReadOnlyList<Note> Notes, bool IsFirstRun, IReadOnlyList<string> Warnings);
