using System.Windows;
using System.Windows.Documents;
using System.Windows.Input;
using StickyNotions.Desktop.Editor;
using StickyNotions.Domain.Documents;

namespace StickyNotions.Desktop.Tests;

/// <summary>Editor em uma janela real, operado como o usuário faria.</summary>
internal sealed class EditorHost : IDisposable
{
    private readonly Window _window;

    public EditorHost(params Domain.Documents.Block[] blocks)
    {
        Editor = new NoteEditor();
        _window = new Window { Content = Editor, Width = 320, Height = 320, ShowActivated = false, ShowInTaskbar = false };
        _window.Show();
        Text.Load(NoteDocument.Create(blocks));
        UiThread.ProcessEvents();
    }

    public NoteEditor Editor { get; }

    public BlockEditor Text => Editor.TextArea;

    /// <summary>O que está escrito na tela, um item por parágrafo.</summary>
    public string[] Screen =>
        [.. Text.Document.Blocks.Cast<Paragraph>().Select(paragraph => new TextRange(paragraph.ContentStart, paragraph.ContentEnd).Text.ReplaceLineEndings("\n"))];

    public string[] Model => [.. Text.State.Document.Blocks.Select(block => $"{block.Type}:{block.Text.PlainText}")];

    public void Type(string text)
    {
        foreach (var character in text)
        {
            if (character == ' ')
            {
                Press(Key.Space);
                continue;
            }

            var composition = new TextComposition(InputManager.Current, Text, character.ToString());
            Text.RaiseEvent(new TextCompositionEventArgs(Keyboard.PrimaryDevice, composition)
            {
                RoutedEvent = TextCompositionManager.PreviewTextInputEvent,
            });
        }
    }

    public void Press(Key key, ModifierKeys modifiers = ModifierKeys.None) => Text.HandleKey(key, modifiers);

    /// <summary>Envia a tecla pelos eventos do WPF, para que os menus também a recebam.</summary>
    public void PressThroughEvents(Key key) => Text.RaiseEvent(
        new KeyEventArgs(Keyboard.PrimaryDevice, PresentationSource.FromVisual(Text)!, 0, key) { RoutedEvent = Keyboard.PreviewKeyDownEvent });

    public void Dispose() => _window.Close();
}
