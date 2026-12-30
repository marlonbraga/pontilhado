using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

namespace StickyNotions.Desktop.Shell;

/// <summary>Ajustes de janela que o WPF não expõe.</summary>
internal static partial class WindowStyling
{
    private const int StyleIndex = -16;
    private const nint MinimizeBox = 0x20000;
    private const nint MaximizeBox = 0x10000;
    private const int CornerPreferenceAttribute = 33;
    private const int BorderColorAttribute = 34;
    private const int RoundCorners = 2;

    /// <summary>
    /// Cantos arredondados do Windows 11, borda na cor do post-it e sem maximizar ou minimizar,
    /// para que arrastar até o topo da tela não o amplie (F02-08).
    /// </summary>
    public static void ApplyNoteStyle(Window window, Color border)
    {
        var handle = new WindowInteropHelper(window).Handle;
        if (handle == 0)
        {
            return;
        }

        SetWindowLongPtr(handle, StyleIndex, GetWindowLongPtr(handle, StyleIndex) & ~(MinimizeBox | MaximizeBox));

        // São preferências visuais: em versões sem suporte o Windows devolve um erro que pode ser ignorado.
        var corners = RoundCorners;
        _ = DwmSetWindowAttribute(handle, CornerPreferenceAttribute, ref corners, sizeof(int));
        var color = border.R | (border.G << 8) | (border.B << 16);
        _ = DwmSetWindowAttribute(handle, BorderColorAttribute, ref color, sizeof(int));
    }

    [LibraryImport("user32.dll", EntryPoint = "GetWindowLongPtrW")]
    private static partial nint GetWindowLongPtr(nint window, int index);

    [LibraryImport("user32.dll", EntryPoint = "SetWindowLongPtrW")]
    private static partial nint SetWindowLongPtr(nint window, int index, nint value);

    [LibraryImport("dwmapi.dll")]
    private static partial int DwmSetWindowAttribute(nint window, int attribute, ref int value, int size);
}
