using System.Windows;
using StickyNotions.Application;
using StickyNotions.Desktop.Notes;
using StickyNotions.Domain.Notes;

namespace StickyNotions.Desktop.Shell;

/// <summary>Mantém uma janela aberta para cada post-it visível.</summary>
internal sealed class NoteWindows
{
    private readonly NoteBoard _board;
    private readonly IShell _shell;
    private readonly Dictionary<Guid, (NoteWindow Window, NoteViewModel ViewModel)> _windows = [];

    public NoteWindows(NoteBoard board, IShell shell)
    {
        _board = board;
        _shell = shell;
        board.Changed += OnBoardChanged;
    }

    public int Count => _windows.Count;

    public void OpenVisible()
    {
        foreach (var note in _board.Notes.Where(note => note.IsVisible).ToList())
        {
            Synchronize(note);
        }
    }

    public void Focus(Guid id)
    {
        if (_windows.TryGetValue(id, out var entry))
        {
            entry.Window.FocusEditor();
        }
    }

    public void CloseAll()
    {
        _board.Changed -= OnBoardChanged;
        foreach (var (window, _) in _windows.Values)
        {
            window.CloseForReal();
        }

        _windows.Clear();
    }

    private static NoteBounds VirtualScreen() => new(
        SystemParameters.VirtualScreenLeft,
        SystemParameters.VirtualScreenTop,
        SystemParameters.VirtualScreenWidth,
        SystemParameters.VirtualScreenHeight);

    private static NoteBounds PrimaryWorkArea()
    {
        var area = SystemParameters.WorkArea;
        return new NoteBounds(area.Left, area.Top, area.Width, area.Height);
    }

    private void OnBoardChanged(object? sender, NoteChangedEventArgs e)
    {
        if (e.Kind == NoteChangeKind.Deleted)
        {
            Close(e.Note.Id);
        }
        else
        {
            Synchronize(e.Note);
        }
    }

    private void Synchronize(Note note)
    {
        if (!note.IsVisible)
        {
            Close(note.Id);
        }
        else if (_windows.TryGetValue(note.Id, out var entry))
        {
            entry.ViewModel.Update(note);
        }
        else
        {
            Open(note);
        }
    }

    private void Open(Note note)
    {
        var viewModel = new NoteViewModel(_board, _shell, note);
        var window = new NoteWindow(viewModel, KeepReachable(note.Bounds));
        _windows.Add(note.Id, (window, viewModel));
        window.Show();
    }

    private void Close(Guid id)
    {
        if (_windows.Remove(id, out var entry))
        {
            entry.Window.CloseForReal();
        }
    }

    /// <summary>Se o post-it não estiver em nenhuma tela, volta para a tela principal (F02-07).</summary>
    private static NoteBounds KeepReachable(NoteBounds bounds)
    {
        var reachable = bounds.EnsureReachable([VirtualScreen()]);
        return reachable == bounds ? bounds : bounds.EnsureReachable([PrimaryWorkArea()]);
    }
}
