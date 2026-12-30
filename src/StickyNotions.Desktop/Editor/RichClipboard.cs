using System.Runtime.InteropServices;
using System.Windows;
using StickyNotions.Domain.Documents;
using StickyNotions.Domain.Markdown;

namespace StickyNotions.Desktop.Editor;

/// <summary>
/// Área de transferência. Outros programas recebem Markdown; ao colar em outro post-it, o conteúdo
/// original é recuperado enquanto o texto na área de transferência for o que foi copiado daqui.
/// </summary>
internal static class RichClipboard
{
    private static (string Text, NoteDocument Document)? LastCopy;

    /// <summary>Devolve falso se outro programa estiver bloqueando a área de transferência.</summary>
    public static bool TryCopy(NoteDocument document)
    {
        var text = MarkdownWriter.Write(document).ReplaceLineEndings("\r\n");
        try
        {
            Clipboard.SetDataObject(new DataObject(DataFormats.UnicodeText, text), copy: true);
            LastCopy = (text, document);
            return true;
        }
        catch (ExternalException)
        {
            return false;
        }
    }

    public static (string Text, NoteDocument? Document)? Read()
    {
        try
        {
            if (!Clipboard.ContainsText())
            {
                return null;
            }

            var text = Clipboard.GetText();
            return (text, LastCopy is { } copy && copy.Text == text ? copy.Document : null);
        }
        catch (ExternalException)
        {
            return null;
        }
    }
}
