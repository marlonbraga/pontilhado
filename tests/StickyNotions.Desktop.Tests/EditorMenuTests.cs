using System.Windows;
using System.Windows.Input;
using StickyNotions.Domain.Documents;
using StickyNotions.Domain.Editing;

namespace StickyNotions.Desktop.Tests;

public class EditorMenuTests
{
    [Fact] // F06-30 a F06-33
    public void Slash_menu_filters_and_applies_with_the_keyboard() => UiThread.Run(() =>
    {
        using var host = new EditorHost();
        host.Type("/tit");
        Assert.True(host.Editor.SlashMenu.IsOpen);
        Assert.Equal(["Título 1", "Título 2", "Título 3"], host.Editor.SlashMenu.VisibleItems.Select(item => item.Name));

        host.PressThroughEvents(Key.Down);
        host.PressThroughEvents(Key.Enter);

        Assert.False(host.Editor.SlashMenu.IsOpen);
        Assert.Equal(["Heading2:"], host.Model);
    });

    [Fact] // F06-32 e F06-34
    public void Slash_menu_leaves_the_text_when_dismissed_or_without_matches() => UiThread.Run(() =>
    {
        using var host = new EditorHost();
        host.Type("/t");
        host.PressThroughEvents(Key.Escape);
        host.Type("o");
        Assert.False(host.Editor.SlashMenu.IsOpen);

        host.Type(" /zzz");
        Assert.False(host.Editor.SlashMenu.IsOpen);
        Assert.Equal(["Text:/to /zzz"], host.Model);
    });

    [Fact] // F07-01 a F07-05
    public void Formatting_menu_keeps_the_selection() => UiThread.Run(() =>
    {
        using var host = new EditorHost(Block.Of(BlockType.Text, "abc"));
        host.Press(Key.A, ModifierKeys.Control);
        var selection = host.Text.State.Selection;

        host.Editor.Formatting.ShowActions(new Rect(10, 10, 1, 1));

        Assert.True(host.Editor.Formatting.IsOpen);
        Assert.False(selection.IsEmpty);
        Assert.Equal(selection, host.Text.State.Selection);
        host.Editor.Formatting.IsOpen = false;
    });

    [Fact] // F03-01
    public void Editor_state_is_empty_for_a_new_note() => UiThread.Run(() =>
    {
        using var host = new EditorHost();

        Assert.Equal(EditorState.Empty, host.Text.State);
    });
}
