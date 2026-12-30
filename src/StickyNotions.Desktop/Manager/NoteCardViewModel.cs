using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StickyNotions.Application;
using StickyNotions.Desktop.Notes;
using StickyNotions.Desktop.Shell;
using StickyNotions.Desktop.Themes;
using StickyNotions.Domain.Notes;

namespace StickyNotions.Desktop.Manager;

/// <summary>Cartão de um post-it no gerenciador (F08-01, F08-02 e F08-05).</summary>
internal sealed partial class NoteCardViewModel(NoteBoard board, IShell shell, Note note) : ObservableObject
{
    private static readonly CultureInfo Portuguese = CultureInfo.GetCultureInfo("pt-BR");

    private Note _note = note;

    public Guid Id => _note.Id;

    public NoteMenuViewModel Menu { get; } = new(board, shell, note, isInNoteWindow: false);

    public NoteTheme Theme => NoteTheme.Of(_note.Color);

    public string Preview => NotePreview.Create(_note.Document) is { Length: > 0 } preview ? preview : "Post-it vazio";

    public string TagLine => string.Join("  ", _note.Tags.Select(tag => "#" + tag.Name));

    public bool IsHidden => !_note.IsVisible;

    public string Footer
    {
        get
        {
            var date = _note.UpdatedAt.ToLocalTime().ToString("d MMM yyyy, HH:mm", Portuguese);
            return IsHidden ? "Escondido · " + date : date;
        }
    }

    public void Update(Note note)
    {
        if (note == _note)
        {
            return;
        }

        _note = note;
        Menu.Update(note);
        OnPropertyChanged(string.Empty);
    }

    [RelayCommand]
    private void Open() => shell.FocusNote(_note.Id);
}
