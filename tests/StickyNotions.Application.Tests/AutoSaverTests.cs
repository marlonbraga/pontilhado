using Microsoft.Extensions.Time.Testing;
using StickyNotions.Domain.Notes;

namespace StickyNotions.Application.Tests;

public sealed class AutoSaverTests : IDisposable
{
    private readonly FakeTimeProvider _time = new();
    private readonly FakeNoteStore _store = new();
    private readonly AutoSaver _saver;
    private readonly Note _note = new() { Id = Guid.NewGuid(), CreatedAt = default, UpdatedAt = default };

    public AutoSaverTests() => _saver = new AutoSaver(_store, _time);

    public void Dispose() => _saver.Dispose();

    [Fact] // F09-02
    public void Saves_only_the_latest_version_after_a_quiet_period()
    {
        _saver.Enqueue(_note);
        _time.Advance(AutoSaver.QuietPeriod / 2);
        _saver.Enqueue(_note with { Color = NoteColor.Blue });
        _time.Advance(AutoSaver.QuietPeriod / 2);
        Assert.Equal(0, _store.SaveCount);

        _time.Advance(AutoSaver.QuietPeriod / 2);

        Assert.Equal(1, _store.SaveCount);
        Assert.Equal(NoteColor.Blue, _store.Saved[_note.Id].Color);
    }

    [Fact] // F09-02
    public void Continuous_typing_does_not_postpone_saving_forever()
    {
        for (var elapsed = TimeSpan.Zero; elapsed < AutoSaver.MaxDelay; elapsed += AutoSaver.QuietPeriod / 2)
        {
            _saver.Enqueue(_note);
            _time.Advance(AutoSaver.QuietPeriod / 2);
        }

        Assert.Equal(1, _store.SaveCount);
    }

    [Fact] // F09-06
    public void Failure_is_reported_once_and_retried()
    {
        var failures = 0;
        _saver.SaveFailed += (_, _) => failures++;
        _store.IsBroken = true;
        _saver.Enqueue(_note);
        _time.Advance(AutoSaver.QuietPeriod);
        _time.Advance(AutoSaver.RetryDelay);
        Assert.Equal(1, failures);

        _store.IsBroken = false;
        _time.Advance(AutoSaver.RetryDelay);

        Assert.True(_store.Saved.ContainsKey(_note.Id));
    }

    [Fact] // F01-08
    public void Deleted_note_is_not_saved_again()
    {
        _saver.Enqueue(_note);

        _saver.Delete(_note.Id);
        _time.Advance(AutoSaver.MaxDelay);

        Assert.Empty(_store.Saved);
    }

    [Fact] // F09-03
    public void Dispose_saves_what_is_pending()
    {
        _saver.Enqueue(_note);

        _saver.Dispose();

        Assert.True(_store.Saved.ContainsKey(_note.Id));
    }
}
