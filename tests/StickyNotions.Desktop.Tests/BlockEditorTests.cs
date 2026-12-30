using System.Windows.Documents;
using System.Windows.Input;
using StickyNotions.Desktop.Themes;
using StickyNotions.Domain.Documents;
using StickyNotions.Domain.Notes;
using Block = StickyNotions.Domain.Documents.Block;
using TextSelection = StickyNotions.Domain.Editing.TextSelection;

namespace StickyNotions.Desktop.Tests;

public class BlockEditorTests
{
    [Fact]
    public void Typing_applies_notion_rules_on_screen() => UiThread.Run(() =>
    {
        using var host = new EditorHost();

        host.Type("- a -> b");
        host.Press(Key.Enter);
        host.Type("**c**d");

        Assert.Equal(["BulletedList:a → b", "BulletedList:cd"], host.Model);
        Assert.Equal(["a → b", "cd"], host.Screen);
    });

    [Fact]
    public void Dead_key_followed_by_a_letter_arrives_as_two_characters() => UiThread.Run(() =>
    {
        // Em teclados com acentos, "~" seguido de uma letra que não o aceita chega em um único evento.
        using var host = new EditorHost();
        host.Type("a");
        host.Text.RaiseEvent(new TextCompositionEventArgs(Keyboard.PrimaryDevice, new TextComposition(InputManager.Current, host.Text, "~x"))
        {
            RoutedEvent = TextCompositionManager.PreviewTextInputEvent,
        });

        Assert.Equal(["Text:a~x"], host.Model);
    });

    [Fact]
    public void Every_position_converts_to_the_screen_and_back() => UiThread.Run(() =>
    {
        var text = RichText.From(
        [
            new("ab", default), new("cd\nef", new(InlineStyle.Bold)), new("\n\n", default), new("g", new(InlineStyle.Code)),
        ]);
        using var host = new EditorHost(new Block(BlockType.Text, text), Block.Empty, Block.Of(BlockType.ToDo, "fim"));

        for (var index = 0; index < 3; index++)
        {
            for (var offset = 0; offset <= host.Text.State.Document.Blocks[index].Text.Length; offset++)
            {
                var expected = TextSelection.At(index, offset);
                host.Text.Execute(state => state with { Selection = TextSelection.At(2, 0) });
                host.Text.Execute(state => state with { Selection = expected });

                // Mover o cursor na tela faz o editor reler a posição a partir do WPF.
                var caret = host.Text.CaretPosition;
                host.Text.CaretPosition = host.Text.Document.ContentEnd;
                host.Text.CaretPosition = caret;
                Assert.Equal(expected, host.Text.State.Selection);
            }
        }
    });

    [Fact]
    public void Selection_on_screen_reaches_the_model_with_its_direction() => UiThread.Run(() =>
    {
        using var host = new EditorHost(Block.Of(BlockType.Text, "abc"), Block.Of(BlockType.Text, "def"));
        var first = (Paragraph)host.Text.Document.Blocks.FirstBlock;
        var last = (Paragraph)host.Text.Document.Blocks.LastBlock;

        host.Text.Selection.Select(last.ContentEnd, first.ContentStart);

        Assert.Equal(new TextSelection(new(1, 3), new(0, 0)), host.Text.State.Selection);
    });

    [Fact]
    public void Text_written_by_the_control_itself_is_read_back() => UiThread.Run(() =>
    {
        // É assim que chegam textos de IMEs e do painel de emojis.
        using var host = new EditorHost(new Block(BlockType.Quote, RichText.From("a", new(InlineStyle.Bold))));
        var edits = 0;
        host.Text.ContentEdited += (_, _) => edits++;

        ((Run)((Paragraph)host.Text.Document.Blocks.FirstBlock).Inlines.FirstInline).Text = "a漢字";

        Assert.Equal(["Quote:a漢字"], host.Model);
        Assert.Equal(InlineStyle.Bold, host.Text.State.Document.Blocks[0].Text.Spans[0].Format.Style);
        Assert.True(edits > 0);
    });

    [Fact]
    public void Undo_restores_screen_and_model() => UiThread.Run(() =>
    {
        using var host = new EditorHost();
        host.Type("-> ");

        host.Press(Key.Z, ModifierKeys.Control);
        Assert.Equal(["-> "], host.Screen);

        host.Press(Key.Y, ModifierKeys.Control);
        Assert.Equal(["→ "], host.Screen);
    });

    [Theory]
    [InlineData(Key.D1, BlockType.Heading1)]
    [InlineData(Key.D4, BlockType.ToDo)]
    [InlineData(Key.D8, BlockType.Code)]
    public void Ctrl_shift_number_changes_the_block(Key key, BlockType expected) => UiThread.Run(() =>
    {
        using var host = new EditorHost(Block.Of(BlockType.Text, "a"));

        host.Press(key, ModifierKeys.Control | ModifierKeys.Shift);

        Assert.Equal([$"{expected}:a"], host.Model);
    });

    [Fact]
    public void Native_formatting_shortcuts_are_blocked() => UiThread.Run(() =>
    {
        using var host = new EditorHost(Block.Of(BlockType.Text, "a"));

        Assert.True(host.Text.HandleKey(Key.R, ModifierKeys.Control));
        Assert.True(host.Text.HandleKey(Key.L, ModifierKeys.Control | ModifierKeys.Shift));
        Assert.False(host.Text.HandleKey(Key.Left, ModifierKeys.Control));
        Assert.False(host.Text.HandleKey(Key.C, ModifierKeys.Control));
    });

    [Fact] // F05-37
    public void Collapsed_children_are_not_drawn_and_a_click_reveals_them() => UiThread.Run(() =>
    {
        using var host = new EditorHost(
            Block.Of(BlockType.Toggle, "pai") with { IsCollapsed = true },
            Block.Of(BlockType.Text, "filho", 1),
            Block.Of(BlockType.Text, "fim"));
        Assert.Equal(["pai", "fim"], host.Screen);

        host.Editor.Markers.Click(Assert.Single(host.Editor.Markers.Markers));

        Assert.Equal(["pai", "filho", "fim"], host.Screen);
    });

    [Fact] // F05-36
    public void Clicking_a_box_checks_the_task() => UiThread.Run(() =>
    {
        using var host = new EditorHost(Block.Of(BlockType.ToDo, "a"));

        host.Editor.Markers.Click(Assert.Single(host.Editor.Markers.Markers));

        Assert.True(host.Text.State.Document.Blocks[0].IsChecked);
    });

    [Fact]
    public void Editing_one_block_keeps_the_other_paragraphs() => UiThread.Run(() =>
    {
        using var host = new EditorHost(Block.Of(BlockType.Text, "a"), Block.Of(BlockType.Text, "b"), Block.Of(BlockType.Text, "c"));
        var before = host.Text.Document.Blocks.ToList();
        host.Text.Execute(state => state with { Selection = TextSelection.At(1, 1) });

        host.Press(Key.Enter);

        var after = host.Text.Document.Blocks.ToList();
        Assert.Equal(["a", "b", "", "c"], host.Screen);
        Assert.Same(before[0], after[0]);
        Assert.Same(before[2], after[3]);
    });

    [Fact]
    public void Changing_the_theme_keeps_content_and_caret() => UiThread.Run(() =>
    {
        using var host = new EditorHost(Block.Of(BlockType.Text, "abc"));
        host.Text.Execute(state => state with { Selection = TextSelection.At(0, 2) });

        host.Text.Theme = NoteTheme.Of(NoteColor.Graphite);

        Assert.Equal(["abc"], host.Screen);
        Assert.Equal(TextSelection.At(0, 2), host.Text.State.Selection);
    });
}
