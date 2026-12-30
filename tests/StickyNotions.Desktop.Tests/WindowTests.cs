using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using StickyNotions.Desktop.Manager;
using StickyNotions.Desktop.Notes;
using StickyNotions.Desktop.Shell;
using StickyNotions.Desktop.Themes;
using StickyNotions.Domain.Notes;

namespace StickyNotions.Desktop.Tests;

public sealed class WindowTests : IDisposable
{
    private readonly TestBoard _test = new();

    public void Dispose() => _test.Dispose();

    [Fact] // F01-05
    public void Windows_follow_the_visibility_of_the_notes() => UiThread.Run(() =>
    {
        var windows = new NoteWindows(_test.Board, _test.Shell);
        var note = _test.AddNote("a");
        Assert.Equal(1, windows.Count);

        _test.Board.SetVisibility(note.Id, false);
        Assert.Equal(0, windows.Count);

        _test.Board.SetVisibility(note.Id, true);
        _test.Board.Delete(note.Id);
        Assert.Equal(0, windows.Count);
        windows.CloseAll();
    });

    [Fact] // F01-09
    public void Closing_the_window_only_hides_the_note() => UiThread.Run(() =>
    {
        var note = _test.AddNote("a");
        var window = OpenNote(note);

        window.Close();
        UiThread.ProcessEvents();

        Assert.False(_test.Board.Find(note.Id)!.IsVisible);
        window.CloseForReal();
    });

    [Fact] // F02-06
    public void Moving_the_window_updates_the_note() => UiThread.Run(() =>
    {
        var note = _test.AddNote("a");
        var window = OpenNote(note);

        (window.Left, window.Top) = (40, 60);
        UiThread.ProcessEvents();

        var bounds = _test.Board.Find(note.Id)!.Bounds;
        Assert.Equal((40.0, 60.0), (bounds.Left, bounds.Top));
        window.CloseForReal();
    });

    [Fact] // F02-01, F02-02, F02-04 e F02-05
    public void Note_window_is_minimal() => UiThread.Run(() =>
    {
        var window = OpenNote(_test.AddNote("a"));

        Assert.Equal(WindowStyle.None, window.WindowStyle);
        Assert.True(window.Topmost);
        Assert.False(window.ShowInTaskbar);
        Assert.Single(Descendants(window).OfType<ButtonBase>(), button => button is not RepeatButton && button.IsVisible);
        window.CloseForReal();
    });

    [Fact] // F08
    public void Manager_window_opens_and_releases_the_board() => UiThread.Run(() =>
    {
        _test.AddNote("a");
        var viewModel = new ManagerViewModel(_test.Board, _test.Shell, action => action());
        var window = new ManagerWindow(viewModel) { ShowActivated = false };
        window.Show();
        window.Close();

        _test.AddNote("b");

        Assert.Single(viewModel.Cards);
    });

    [Fact] // F03-04
    public void Every_color_has_enough_contrast()
    {
        Assert.Equal(Enum.GetValues<NoteColor>().Length, NoteTheme.All.Count);
        Assert.All(NoteTheme.All, theme => Assert.True(Contrast(theme.InkColor, theme.BackgroundColor) >= 7, theme.Name));
    }

    private static double Contrast(Color first, Color second)
    {
        var (a, b) = (Luminance(first), Luminance(second));
        return (Math.Max(a, b) + 0.05) / (Math.Min(a, b) + 0.05);
    }

    private static double Luminance(Color color)
    {
        static double Linear(byte channel)
        {
            var value = channel / 255.0;
            return value <= 0.03928 ? value / 12.92 : Math.Pow((value + 0.055) / 1.055, 2.4);
        }

        return (0.2126 * Linear(color.R)) + (0.7152 * Linear(color.G)) + (0.0722 * Linear(color.B));
    }

    private static IEnumerable<DependencyObject> Descendants(DependencyObject parent) =>
        Enumerable.Range(0, VisualTreeHelper.GetChildrenCount(parent))
            .Select(index => VisualTreeHelper.GetChild(parent, index))
            .SelectMany(child => Descendants(child).Prepend(child));

    private NoteWindow OpenNote(Note note)
    {
        var window = new NoteWindow(new NoteViewModel(_test.Board, _test.Shell, note), note.Bounds);
        window.Show();
        UiThread.ProcessEvents();
        return window;
    }
}
