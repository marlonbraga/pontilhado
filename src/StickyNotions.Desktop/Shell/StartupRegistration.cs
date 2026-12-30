using Microsoft.Win32;

namespace StickyNotions.Desktop.Shell;

/// <summary>Inicialização junto com o Windows, só para o usuário atual (F10-04).</summary>
internal static class StartupRegistration
{
    /// <summary>Argumento que distingue a abertura automática da manual.</summary>
    public const string Argument = "--inicializacao";

    private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string ValueName = "StickyNotions";

    public static bool IsEnabled
    {
        get
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKey);
            return key?.GetValue(ValueName) is not null;
        }
    }

    public static void SetEnabled(bool isEnabled)
    {
        using var key = Registry.CurrentUser.CreateSubKey(RunKey);
        if (isEnabled)
        {
            key.SetValue(ValueName, $"\"{Environment.ProcessPath}\" {Argument}");
        }
        else
        {
            key.DeleteValue(ValueName, throwOnMissingValue: false);
        }
    }
}
