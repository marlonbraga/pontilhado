using System.Runtime.ExceptionServices;
using System.Windows;
using System.Windows.Threading;

[assembly: Xunit.v3.Parallelization(Mode = Xunit.Sdk.ParallelMode.None)]

namespace StickyNotions.Desktop.Tests;

/// <summary>
/// Thread única de interface com os recursos do aplicativo. O WPF só aceita um
/// <see cref="System.Windows.Application"/> por processo, então todos os testes a compartilham.
/// </summary>
internal static class UiThread
{
    private static readonly Dispatcher Dispatcher = Start();

    public static void Run(Action test)
    {
        ExceptionDispatchInfo? failure = null;
        Dispatcher.Invoke(() =>
        {
            try
            {
                test();
            }
            catch (Exception exception)
            {
                failure = ExceptionDispatchInfo.Capture(exception);
            }
        });
        failure?.Throw();
    }

    /// <summary>Processa o que estiver na fila da interface, como layout e ações adiadas.</summary>
    public static void ProcessEvents() => Dispatcher.CurrentDispatcher.Invoke(() => { }, DispatcherPriority.ContextIdle);

    private static Dispatcher Start()
    {
        var ready = new TaskCompletionSource<Dispatcher>();
        var thread = new Thread(() =>
        {
            var application = new System.Windows.Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
            application.Resources.MergedDictionaries.Add(new ResourceDictionary
            {
                Source = new Uri("pack://application:,,,/StickyNotions;component/Themes/Controls.xaml"),
            });
            ready.SetResult(Dispatcher.CurrentDispatcher);
            Dispatcher.Run();
        })
        { IsBackground = true };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        return ready.Task.GetAwaiter().GetResult();
    }
}
