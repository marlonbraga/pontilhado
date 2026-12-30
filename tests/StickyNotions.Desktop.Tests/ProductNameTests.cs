using Microsoft.Win32;
using StickyNotions.Desktop.Manager;
using StickyNotions.Desktop.Shell;

namespace StickyNotions.Desktop.Tests;

public class ProductNameTests
{
    [Fact(DisplayName = "F13-01 o gerenciador mostra o nome Sticky Notions")]
    public void Manager_shows_the_name() => UiThread.Run(() =>
    {
        using var board = new TestBoard();
        var window = new ManagerWindow(new ManagerViewModel(board.Board, board.Shell, action => action()));

        Assert.Equal("Sticky Notions", window.Title);
        window.Close();
    });

    [Fact(DisplayName = "F13-01 a bandeja mostra o nome Sticky Notions")]
    public void Tray_shows_the_name() => UiThread.Run(() =>
    {
        using var tray = new TrayIcon(new TrayActions(() => { }, () => { }, () => { }, () => { }, () => { }), new StartupRegistration(Registry.CurrentUser));

        Assert.Equal("Sticky Notions", tray.Text);
    });

    [Fact(DisplayName = "F13-01 os avisos usam o nome Sticky Notions no título")]
    public void Warnings_show_the_name() => Assert.Equal("Sticky Notions", AppInfo.Name);
}
