namespace StickyNotions.Desktop.Shell;

/// <summary>Garante uma instância por usuário e avisa a existente quando outra tenta abrir (F10-03).</summary>
internal sealed class SingleInstance : IDisposable
{
    private readonly EventWaitHandle _signal;
    private RegisteredWaitHandle? _registration;

    public SingleInstance(string name)
    {
        _signal = new EventWaitHandle(false, EventResetMode.AutoReset, @"Local\" + name, out var createdNew);
        IsFirst = createdNew;
    }

    public bool IsFirst { get; }

    public void SignalFirst() => _signal.Set();

    /// <summary>O aviso chega em uma thread do pool.</summary>
    public void OnSignal(Action action) =>
        _registration = ThreadPool.RegisterWaitForSingleObject(_signal, (_, _) => action(), null, Timeout.Infinite, executeOnlyOnce: false);

    public void Dispose()
    {
        _registration?.Unregister(null);
        _signal.Dispose();
    }
}
