using CommunityToolkit.Mvvm.ComponentModel;
using StickyNotions.Application;
using StickyNotions.Desktop.Shell;
using StickyNotions.Desktop.Themes;
using StickyNotions.Domain.Documents;
using StickyNotions.Domain.Notes;

namespace StickyNotions.Desktop.Notes;

/// <summary>Estado de uma janela de post-it.</summary>
internal sealed class NoteViewModel : ObservableObject
{
    private readonly NoteBoard _board;

    public NoteViewModel(NoteBoard board, IShell shell, Note note)
    {
        _board = board;
        Note = note;
        Menu = new NoteMenuViewModel(board, shell, note, isInNoteWindow: true);
    }

    public Note Note { get; private set; }

    public NoteMenuViewModel Menu { get; }

    public NoteTheme Theme => NoteTheme.Of(Note.Color);

    public bool IsAlwaysOnTop => Note.IsAlwaysOnTop;

    /// <summary>Tags do rodapé; vazio quando não há nenhuma (F04-06).</summary>
    public string TagLine => string.Join("  ", Note.Tags.Select(tag => "#" + tag.Name));

    public void Update(Note note)
    {
        Note = note;
        Menu.Update(note);
        OnPropertyChanged(nameof(Theme));
        OnPropertyChanged(nameof(IsAlwaysOnTop));
        OnPropertyChanged(nameof(TagLine));
    }

    public void SetDocument(NoteDocument document) => _board.SetDocument(Note.Id, document);

    public void SetBounds(NoteBounds bounds) => _board.SetBounds(Note.Id, bounds);

    public void Hide() => _board.SetVisibility(Note.Id, false);
}
