using System.IO;
using System.Windows;
using System.Windows.Threading;
using Microsoft.Win32;
using StickyNotions.Application;
using StickyNotions.Desktop.Manager;
using StickyNotions.Desktop.Shell;
using StickyNotions.Infrastructure;

namespace StickyNotions.Desktop;

/// <summary>Ponto de entrada: monta as partes e coordena o ciclo de vida do aplicativo.</summary>
public sealed partial class App : System.Windows.Application, IShell, IDisposable
{
    private readonly SingleInstance _instance = new("StickyNotions");
    private readonly DataLocations _data = DataDirectory.Current;
    private readonly StartupRegistration _startup = new(Registry.CurrentUser);
    private LegacyTakeover? _legacy;
    private AutoSaver? _saver;
    private NoteBoard? _board;
    private NoteWindows? _windows;
    private ManagerWindow? _manager;
    private TrayIcon? _tray;

    public void OpenManager()
    {
        if (_manager is null)
        {
            _manager = new ManagerWindow(new ManagerViewModel(
                _board!,
                this,
                action => Dispatcher.BeginInvoke(action, DispatcherPriority.Background)));
            _manager.Closed += (_, _) => _manager = null;
            _manager.Show();
        }

        if (_manager.WindowState == WindowState.Minimized)
        {
            _manager.WindowState = WindowState.Normal;
        }

        _manager.Activate();
    }

    public void FocusNote(Guid id)
    {
        _board!.SetVisibility(id, true);
        _windows!.Focus(id);
    }

    public void ShowError(string message) => MessageBox.Show(message, AppInfo.Name, MessageBoxButton.OK, MessageBoxImage.Warning);

    public void Dispose()
    {
        _tray?.Dispose();
        _saver?.Dispose();
        _legacy?.Dispose();
        _instance.Dispose();
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        if (!_instance.IsFirst)
        {
            _instance.SignalFirst();
            Shutdown();
            return;
        }

        DispatcherUnhandledException += OnUnhandledException;
        var store = new JsonNoteStore(_data.Notes);
        _saver = new AutoSaver(store, TimeProvider.System);
        _board = new NoteBoard(store, _saver, TimeProvider.System);
        _windows = new NoteWindows(_board, this);

        IReadOnlyList<string> warnings;
        try
        {
            _legacy = new LegacyTakeover(LegacyNames.Product, _data, _startup, AskToCloseLegacy);
            if (!_legacy.Run())
            {
                Shutdown();
                return;
            }

            warnings = _board.Load();
        }
        catch (NoteStoreException exception)
        {
            ShowError(exception.Message);
            Shutdown();
            return;
        }

        _tray = new TrayIcon(new TrayActions(CreateNote, OpenManager, () => _board.SetVisibilityOfAll(true), () => _board.SetVisibilityOfAll(false), Shutdown), _startup);
        _saver.SaveFailed += (_, failure) => Dispatcher.BeginInvoke(() =>
            _tray.ShowWarning(failure.Exception.Message + "\nO Sticky Notions continuará tentando. Não desligue o computador ainda."));
        _instance.OnSignal(() => Dispatcher.BeginInvoke(OpenManager));
        _legacy.OnSignal(() => Dispatcher.BeginInvoke(OpenManager));

        _windows.OpenVisible();
        if (_windows.Count == 0 && !e.Args.Contains(StartupRegistration.Argument))
        {
            OpenManager();
        }

        if (warnings.Count > 0)
        {
            _tray.ShowWarning(string.Join('\n', warnings));
        }
    }

    protected override void OnSessionEnding(SessionEndingCancelEventArgs e)
    {
        base.OnSessionEnding(e);

        // O Windows pode encerrar o processo a qualquer momento depois daqui (F09-03).
        _saver?.Flush();
        _windows?.CloseAll();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        Dispose();
        base.OnExit(e);
    }

    private new void Shutdown()
    {
        if (_saver is not null && !_saver.Flush())
        {
            var answer = MessageBox.Show(
                "Há alterações que não puderam ser salvas. Sair mesmo assim?",
                AppInfo.Name,
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning,
                MessageBoxResult.No);
            if (answer != MessageBoxResult.Yes)
            {
                return;
            }
        }

        _windows?.CloseAll();
        base.Shutdown();
    }

    private static bool AskToCloseLegacy() =>
        MessageBox.Show(
            $"O {LegacyNames.Product} está aberto. Feche-o pelo ícone ao lado do relógio, em \"Sair\", para continuar com as suas notas no {AppInfo.Name}.",
            AppInfo.Name,
            MessageBoxButton.RetryCancel,
            MessageBoxImage.Information) == MessageBoxResult.Retry;

    private void CreateNote() => FocusNote(_board!.Create().Id);

    private void OnUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        // Um defeito em uma ação não deve derrubar o aplicativo com textos ainda não gravados.
        var isSaved = _saver?.Flush() ?? true;
        var log = Path.Combine(_data.Root, "erros.log");
        try
        {
            File.AppendAllText(log, $"{DateTimeOffset.Now:O} {e.Exception}\n\n");
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            // Sem lugar para registrar, resta avisar.
        }

        var status = isSaved ? "Suas notas foram salvas." : "Há notas que ainda não puderam ser salvas.";
        ShowError($"Ocorreu um erro inesperado. {status}\n\n{e.Exception.Message}\n\nDetalhes em {log}");
        e.Handled = true;
    }
}
