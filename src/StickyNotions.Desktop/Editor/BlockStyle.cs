using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;
using StickyNotions.Desktop.Themes;
using StickyNotions.Domain.Documents;
using Block = StickyNotions.Domain.Documents.Block;

namespace StickyNotions.Desktop.Editor;

/// <summary>Traduz blocos e trechos para a aparência de parágrafos e textos do WPF.</summary>
internal static class BlockStyle
{
    public const double BaseFontSize = 14;
    public const double IndentWidth = 22;
    public const double MarkerWidth = 24;

    private static readonly FontFamily CodeFont = new("Cascadia Mono, Consolas, Courier New");
    private static readonly SolidColorBrush HighlightBrush = CreateFrozen(Color.FromArgb(0x73, 0xFF, 0xC4, 0x00));

    public static void Apply(Paragraph paragraph, Block block, NoteTheme theme)
    {
        var (fontSize, spaceAbove) = block.Type switch
        {
            BlockType.Heading1 => (23.0, 10.0),
            BlockType.Heading2 => (19.0, 8.0),
            BlockType.Heading3 => (16.0, 6.0),
            _ => (BaseFontSize, 2.0),
        };
        var isHeading = fontSize > BaseFontSize;
        var isDone = block is { Type: BlockType.ToDo, IsChecked: true };
        var isCode = block.Type == BlockType.Code;
        var isQuote = block.Type == BlockType.Quote;

        paragraph.FontSize = isCode ? BaseFontSize - 1 : fontSize;
        paragraph.FontWeight = isHeading ? FontWeights.SemiBold : FontWeights.Normal;
        paragraph.LineHeight = Math.Round(fontSize * 1.45);
        paragraph.Margin = new Thickness((block.Indent * IndentWidth) + (block.IsListItem ? MarkerWidth : 0), spaceAbove, 0, 2);
        paragraph.Foreground = isDone ? theme.Muted : theme.Foreground;
        paragraph.TextDecorations = isDone ? TextDecorations.Strikethrough : null;
        paragraph.Background = isCode ? theme.Subtle : null;
        paragraph.Padding = isCode ? new Thickness(10, 8, 10, 8) : new Thickness(isQuote ? 12 : 0, 0, 0, 0);
        paragraph.BorderBrush = isQuote ? theme.Foreground : null;
        paragraph.BorderThickness = new Thickness(isQuote ? 3 : 0, 0, 0, 0);
        if (isCode)
        {
            paragraph.FontFamily = CodeFont;
        }
        else
        {
            paragraph.ClearValue(TextElement.FontFamilyProperty);
        }
    }

    public static Run CreateRun(string text, TextFormat format, NoteTheme theme)
    {
        // O formato fica na Tag para poder ser lido de volta quando o próprio controle altera o texto.
        var run = new Run(text) { Tag = format };
        if (format.Has(InlineStyle.Bold))
        {
            run.FontWeight = FontWeights.Bold;
        }

        if (format.Has(InlineStyle.Italic))
        {
            run.FontStyle = FontStyles.Italic;
        }

        if (format.Has(InlineStyle.Code))
        {
            run.FontFamily = CodeFont;
            run.Background = theme.Subtle;
        }

        if (format.Has(InlineStyle.Highlight))
        {
            run.Background = HighlightBrush;
        }

        var decorations = new TextDecorationCollection();
        if (format.Has(InlineStyle.Underline) || format.Link is not null)
        {
            decorations.Add(TextDecorations.Underline);
        }

        if (format.Has(InlineStyle.Strikethrough))
        {
            decorations.Add(TextDecorations.Strikethrough);
        }

        if (decorations.Count > 0)
        {
            run.TextDecorations = decorations;
        }

        if (format.Link is not null)
        {
            run.ToolTip = $"{format.Link}\nCtrl+clique para abrir";
        }

        return run;
    }

    private static SolidColorBrush CreateFrozen(Color color)
    {
        var brush = new SolidColorBrush(color);
        brush.Freeze();
        return brush;
    }
}
