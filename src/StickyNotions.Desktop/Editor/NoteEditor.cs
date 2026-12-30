using System.Windows.Controls;

namespace StickyNotions.Desktop.Editor;

/// <summary>Editor completo: área de escrita, marcadores e menus.</summary>
internal sealed class NoteEditor : Grid
{
    public NoteEditor()
    {
        TextArea = new BlockEditor();
        Markers = new MarkerLayer(TextArea);
        SlashMenu = new SlashMenuPopup(TextArea);
        Formatting = new FormattingPopup(TextArea);
        Children.Add(TextArea);
        Children.Add(Markers);
        Children.Add(SlashMenu);
        Children.Add(Formatting);
    }

    public BlockEditor TextArea { get; }

    internal MarkerLayer Markers { get; }

    internal SlashMenuPopup SlashMenu { get; }

    internal FormattingPopup Formatting { get; }
}
