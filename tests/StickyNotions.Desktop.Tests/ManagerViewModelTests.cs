using StickyNotions.Application;
using StickyNotions.Desktop.Manager;

namespace StickyNotions.Desktop.Tests;

public sealed class ManagerViewModelTests : IDisposable
{
    private readonly TestBoard _test = new();

    public void Dispose() => _test.Dispose();

    [Fact] // F08-08
    public void Reflects_changes_and_reuses_cards() => UiThread.Run(() =>
    {
        var note = _test.AddNote("um");
        using var manager = NewManager();
        var card = Assert.Single(manager.Cards);

        _test.Board.SetVisibility(note.Id, false);
        _test.AddNote("dois");

        Assert.Equal(["dois", "um"], manager.Cards.Select(item => item.Preview));
        Assert.Same(card, manager.Cards[1]);
        Assert.True(card.IsHidden);
        Assert.StartsWith("Escondido", card.Footer, StringComparison.Ordinal);
    });

    [Fact] // F08-03 e F08-04
    public void Filters_add_up() => UiThread.Run(() =>
    {
        var bread = _test.AddNote("pão");
        _test.AddNote("pão integral");
        _test.Board.AddTag(bread.Id, "casa");
        using var manager = NewManager();

        manager.Query = "pao";
        Assert.Equal(2, manager.Cards.Count);

        manager.ToggleTagCommand.Execute(Assert.Single(manager.Tags));
        Assert.Equal(bread.Id, Assert.Single(manager.Cards).Id);

        manager.SetVisibilityCommand.Execute(VisibilityFilter.Hidden);
        Assert.Empty(manager.Cards);
        Assert.Equal("Nada encontrado com esses filtros.", manager.EmptyMessage);
    });

    [Fact]
    public void Filter_of_a_removed_tag_is_dropped() => UiThread.Run(() =>
    {
        var note = _test.AddNote("a");
        _test.AddNote("b");
        _test.Board.AddTag(note.Id, "casa");
        using var manager = NewManager();
        manager.ToggleTagCommand.Execute(manager.Tags[0]);

        _test.Board.RemoveTag(note.Id, manager.Tags[0].Tag);

        Assert.Equal(2, manager.Cards.Count);
    });

    [Fact] // F08-09
    public void Empty_board_has_its_own_message() => UiThread.Run(() =>
    {
        using var manager = NewManager();

        Assert.StartsWith("Nenhum post-it ainda", manager.EmptyMessage, StringComparison.Ordinal);
    });

    [Fact] // F08-05
    public void Opening_a_card_focuses_the_note() => UiThread.Run(() =>
    {
        var note = _test.AddNote("a");
        using var manager = NewManager();

        manager.Cards[0].OpenCommand.Execute(null);

        Assert.Equal([note.Id], _test.Shell.Focused);
    });

    private ManagerViewModel NewManager() => new(_test.Board, _test.Shell, action => action());
}
