using StickyNotions.Domain.Notes;

namespace StickyNotions.Application;

/// <summary>
/// Agrupa mudanças e grava em segundo plano (F09-02 e F09-06). Pode ser usado de qualquer thread.
/// </summary>
public sealed class AutoSaver : IDisposable
{
    public static readonly TimeSpan QuietPeriod = TimeSpan.FromMilliseconds(500);
    public static readonly TimeSpan MaxDelay = TimeSpan.FromSeconds(5);
    public static readonly TimeSpan RetryDelay = TimeSpan.FromSeconds(5);

    private readonly INoteStore _store;
    private readonly TimeProvider _time;
    private readonly ITimer _timer;
    private readonly Dictionary<Guid, Note> _pending = [];
    private readonly Lock _pendingGate = new();

    /// <summary>Serializa o acesso ao disco, para que uma gravação em curso não ressuscite um post-it excluído.</summary>
    private readonly Lock _storeGate = new();
    private DateTimeOffset? _oldestChange;
    private bool _hasReportedFailure;

    public AutoSaver(INoteStore store, TimeProvider time)
    {
        _store = store;
        _time = time;
        _timer = time.CreateTimer(_ => Flush(), null, Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan);
    }

    /// <summary>Uma sequência de falhas de gravação começou. Disparado uma vez até a próxima gravação bem-sucedida.</summary>
    public event EventHandler<SaveFailedEventArgs>? SaveFailed;

    public void Enqueue(Note note)
    {
        lock (_pendingGate)
        {
            _pending[note.Id] = note;
            var now = _time.GetUtcNow();
            _oldestChange ??= now;
            var untilDeadline = _oldestChange.Value + MaxDelay - now;
            var delay = untilDeadline < QuietPeriod ? untilDeadline : QuietPeriod;
            Schedule(delay > TimeSpan.Zero ? delay : TimeSpan.Zero);
        }
    }

    /// <summary>Descarta gravações pendentes do post-it e o remove do armazenamento.</summary>
    public void Delete(Guid id)
    {
        lock (_storeGate)
        {
            _store.Delete(id);
            lock (_pendingGate)
            {
                _pending.Remove(id);
            }
        }
    }

    /// <summary>Grava agora tudo o que está pendente. Devolve falso se algo não pôde ser gravado.</summary>
    public bool Flush()
    {
        NoteStoreException? failure = null;
        lock (_storeGate)
        {
            List<Note> batch;
            lock (_pendingGate)
            {
                batch = [.. _pending.Values];
                _pending.Clear();
                _oldestChange = null;
            }

            foreach (var note in batch)
            {
                try
                {
                    _store.Save(note);
                }
                catch (NoteStoreException exception)
                {
                    failure = exception;
                    Requeue(note);
                }
            }

            if (failure is null)
            {
                _hasReportedFailure = batch.Count == 0 && _hasReportedFailure;
                return true;
            }
        }

        ReportOnce(failure);
        return false;
    }

    public void Dispose()
    {
        _timer.Dispose();
        Flush();
    }

    private void Requeue(Note note)
    {
        lock (_pendingGate)
        {
            // Se houve uma mudança mais nova enquanto gravava, ela prevalece.
            _pending.TryAdd(note.Id, note);
            Schedule(RetryDelay);
        }
    }

    private void Schedule(TimeSpan delay) => _timer.Change(delay, Timeout.InfiniteTimeSpan);

    private void ReportOnce(NoteStoreException failure)
    {
        if (!_hasReportedFailure)
        {
            _hasReportedFailure = true;
            SaveFailed?.Invoke(this, new SaveFailedEventArgs(failure));
        }
    }
}

public sealed class SaveFailedEventArgs(NoteStoreException exception) : EventArgs
{
    public NoteStoreException Exception { get; } = exception;
}
