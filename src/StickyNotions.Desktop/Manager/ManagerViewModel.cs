using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StickyNotions.Application;
using StickyNotions.Desktop.Shell;
using StickyNotions.Domain.Notes;

namespace StickyNotions.Desktop.Manager;

/// <summary>Lista, busca e filtros do gerenciador (F08).</summary>
internal sealed partial class ManagerViewModel : ObservableObject, IDisposable
{
    private readonly NoteBoard _board;
    private readonly IShell _shell;
    private readonly Action<Action> _defer;
    private bool _isRefreshPending;

    [ObservableProperty]
    private string _query = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowsAll), nameof(ShowsVisible), nameof(ShowsHidden))]
    private VisibilityFilter _visibility;

    [ObservableProperty]
    private string _emptyMessage = string.Empty;

    /// <param name="board">Post-its.</param>
    /// <param name="shell">Aplicativo.</param>
    /// <param name="defer">Adia uma ação para quando a interface estiver livre, para agrupar mudanças seguidas.</param>
    public ManagerViewModel(NoteBoard board, IShell shell, Action<Action> defer)
    {
        _board = board;
        _shell = shell;
        _defer = defer;
        board.Changed += OnBoardChanged;
        Refresh();
    }

    public ObservableCollection<NoteCardViewModel> Cards { get; } = [];

    public ObservableCollection<TagFilterViewModel> Tags { get; } = [];

    public bool ShowsAll => Visibility == VisibilityFilter.All;

    public bool ShowsVisible => Visibility == VisibilityFilter.Visible;

    public bool ShowsHidden => Visibility == VisibilityFilter.Hidden;

    public void Dispose() => _board.Changed -= OnBoardChanged;

    partial void OnQueryChanged(string value) => Refresh();

    partial void OnVisibilityChanged(VisibilityFilter value) => Refresh();

    [RelayCommand]
    private void SetVisibility(VisibilityFilter visibility) => Visibility = visibility;

    [RelayCommand]
    private void ToggleTag(TagFilterViewModel tag)
    {
        var select = !tag.IsSelected;
        foreach (var other in Tags)
        {
            other.IsSelected = select && other == tag;
        }

        Refresh();
    }

    [RelayCommand]
    private void CreateNote() => _shell.FocusNote(_board.Create().Id);

    [RelayCommand]
    private void ShowAll() => _board.SetVisibilityOfAll(true);

    [RelayCommand]
    private void HideAll() => _board.SetVisibilityOfAll(false);

    private void OnBoardChanged(object? sender, NoteChangedEventArgs e)
    {
        if (!_isRefreshPending)
        {
            _isRefreshPending = true;
            _defer(Refresh);
        }
    }

    private void Refresh()
    {
        _isRefreshPending = false;
        RefreshTags();
        var filter = new NoteFilter(Query, Visibility, Tags.FirstOrDefault(tag => tag.IsSelected)?.Tag);
        RefreshCards(filter.Apply(_board.Notes));
        EmptyMessage =
            Cards.Count > 0 ? string.Empty :
            _board.Notes.Count == 0 ? "Nenhum post-it ainda. Que tal criar o primeiro?" :
            "Nada encontrado com esses filtros.";
    }

    private void RefreshTags()
    {
        var tags = _board.AllTags();
        if (tags.Select(tag => tag.Name).SequenceEqual(Tags.Select(filter => filter.Tag.Name)))
        {
            return;
        }

        var selected = Tags.FirstOrDefault(filter => filter.IsSelected)?.Tag;
        Tags.Clear();
        foreach (var tag in tags)
        {
            Tags.Add(new TagFilterViewModel(tag) { IsSelected = tag.Equals(selected) });
        }
    }

    /// <summary>Reaproveita os cartões existentes, para não fechar um menu aberto nem perder a rolagem.</summary>
    private void RefreshCards(IReadOnlyList<Note> notes)
    {
        var ids = notes.Select(note => note.Id).ToHashSet();
        foreach (var stale in Cards.Where(card => !ids.Contains(card.Id)).ToList())
        {
            Cards.Remove(stale);
        }

        for (var position = 0; position < notes.Count; position++)
        {
            var note = notes[position];
            var card = Cards.FirstOrDefault(candidate => candidate.Id == note.Id);
            if (card is null)
            {
                Cards.Insert(position, new NoteCardViewModel(_board, _shell, note));
                continue;
            }

            card.Update(note);
            var current = Cards.IndexOf(card);
            if (current != position)
            {
                Cards.Move(current, position);
            }
        }
    }
}

/// <summary>Tag selecionável como filtro.</summary>
internal sealed partial class TagFilterViewModel(Tag tag) : ObservableObject
{
    [ObservableProperty]
    private bool _isSelected;

    public Tag Tag { get; } = tag;
}
