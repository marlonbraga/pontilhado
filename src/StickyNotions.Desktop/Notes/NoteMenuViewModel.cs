using System.Collections.Immutable;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StickyNotions.Application;
using StickyNotions.Desktop.Shell;
using StickyNotions.Desktop.Themes;
using StickyNotions.Domain.Notes;

namespace StickyNotions.Desktop.Notes;

/// <summary>Opções de um post-it, usadas no menu do próprio post-it e no do cartão do gerenciador.</summary>
internal sealed partial class NoteMenuViewModel : ObservableObject
{
    private readonly NoteBoard _board;
    private readonly IShell _shell;
    private Note _note;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DeleteLabel))]
    private bool _isConfirmingDelete;

    [ObservableProperty]
    private string _newTag = string.Empty;

    /// <param name="board">Post-its.</param>
    /// <param name="shell">Aplicativo.</param>
    /// <param name="note">Post-it a que o menu se refere.</param>
    /// <param name="isInNoteWindow">Falso no gerenciador, onde algumas opções não se aplicam.</param>
    public NoteMenuViewModel(NoteBoard board, IShell shell, Note note, bool isInNoteWindow)
    {
        _board = board;
        _shell = shell;
        _note = note;
        IsInNoteWindow = isInNoteWindow;
        Colors = [.. NoteTheme.All.Select(theme => new ColorOption(theme))];
        Update(note);
    }

    /// <summary>Uma ação foi concluída e o menu deve fechar.</summary>
    public event EventHandler? CloseRequested;

    public bool IsInNoteWindow { get; }

    public ImmutableArray<ColorOption> Colors { get; }

    public ImmutableArray<Tag> Tags => _note.Tags;

    public bool IsAlwaysOnTop => _note.IsAlwaysOnTop;

    public string VisibilityLabel => _note.IsVisible ? "Esconder" : "Mostrar";

    public string DeleteLabel => IsConfirmingDelete ? "Confirmar exclusão" : "Excluir";

    public void Update(Note note)
    {
        _note = note;
        foreach (var option in Colors)
        {
            option.IsSelected = option.Theme.Key == note.Color;
        }

        OnPropertyChanged(nameof(Tags));
        OnPropertyChanged(nameof(IsAlwaysOnTop));
        OnPropertyChanged(nameof(VisibilityLabel));
    }

    /// <summary>Volta ao estado inicial quando o menu é reaberto.</summary>
    public void Reset()
    {
        IsConfirmingDelete = false;
        NewTag = string.Empty;
    }

    [RelayCommand]
    private void CreateNote()
    {
        Close();
        _shell.FocusNote(_board.Create(_note.Id).Id);
    }

    [RelayCommand]
    private void SetColor(ColorOption option) => _board.SetColor(_note.Id, option.Theme.Key);

    [RelayCommand]
    private void AddTag()
    {
        _board.AddTag(_note.Id, NewTag);
        NewTag = string.Empty;
    }

    [RelayCommand]
    private void RemoveTag(Tag tag) => _board.RemoveTag(_note.Id, tag);

    [RelayCommand]
    private void ToggleAlwaysOnTop() => _board.SetAlwaysOnTop(_note.Id, !_note.IsAlwaysOnTop);

    [RelayCommand]
    private void OpenManager()
    {
        Close();
        _shell.OpenManager();
    }

    [RelayCommand]
    private void ToggleVisibility()
    {
        Close();
        _board.SetVisibility(_note.Id, !_note.IsVisible);
    }

    /// <summary>O primeiro clique pede confirmação, exceto se não há nada a perder (F01-07).</summary>
    [RelayCommand]
    private void Delete()
    {
        if (!IsConfirmingDelete && !_note.Document.IsBlank)
        {
            IsConfirmingDelete = true;
            return;
        }

        Close();
        try
        {
            _board.Delete(_note.Id);
        }
        catch (NoteStoreException exception)
        {
            _shell.ShowError(exception.Message);
        }
    }

    private void Close() => CloseRequested?.Invoke(this, EventArgs.Empty);
}

/// <summary>Cor disponível no menu.</summary>
internal sealed partial class ColorOption(NoteTheme theme) : ObservableObject
{
    [ObservableProperty]
    private bool _isSelected;

    public NoteTheme Theme { get; } = theme;
}
