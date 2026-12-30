using System.Drawing;
using System.Windows.Forms;

namespace StickyNotions.Desktop.Shell;

/// <summary>Ações oferecidas pela bandeja.</summary>
internal sealed record TrayActions(Action CreateNote, Action OpenManager, Action ShowAll, Action HideAll, Action Exit);

/// <summary>Ícone na bandeja do sistema (F10-01 e F10-02).</summary>
internal sealed class TrayIcon : IDisposable
{
    private readonly NotifyIcon _icon;
    private readonly Icon _image;
    private readonly ContextMenuStrip _menu;

    public TrayIcon(TrayActions actions, StartupRegistration registration)
    {
        var resource = System.Windows.Application.GetResourceStream(new Uri("pack://application:,,,/StickyNotions;component/Assets/sticky-notions.ico"));
        using (var stream = resource.Stream)
        {
            _image = new Icon(stream, SystemInformation.SmallIconSize);
        }

        var startup = new ToolStripMenuItem("Iniciar com o Windows") { CheckOnClick = true };
        startup.Click += (_, _) => registration.SetEnabled(startup.Checked);

        _menu = new ContextMenuStrip { ShowCheckMargin = true, ShowImageMargin = false };
        _menu.Items.Add("Novo post-it", null, (_, _) => actions.CreateNote());
        _menu.Items.Add("Gerenciar post-its", null, (_, _) => actions.OpenManager());
        _menu.Items.Add(new ToolStripSeparator());
        _menu.Items.Add("Mostrar todos", null, (_, _) => actions.ShowAll());
        _menu.Items.Add("Esconder todos", null, (_, _) => actions.HideAll());
        _menu.Items.Add(new ToolStripSeparator());
        _menu.Items.Add(startup);
        _menu.Items.Add("Sair", null, (_, _) => actions.Exit());
        _menu.Opening += (_, _) => startup.Checked = registration.IsEnabled;

        _icon = new NotifyIcon { Icon = _image, Text = AppInfo.Name, ContextMenuStrip = _menu, Visible = true };
        _icon.DoubleClick += (_, _) => actions.OpenManager();
    }

    /// <summary>Texto mostrado ao passar o mouse sobre o ícone.</summary>
    internal string Text => _icon.Text;

    public void ShowWarning(string message) => _icon.ShowBalloonTip(10_000, AppInfo.Name, message, ToolTipIcon.Warning);

    public void Dispose()
    {
        _icon.Visible = false;
        _icon.Dispose();
        _menu.Dispose();
        _image.Dispose();
    }
}
