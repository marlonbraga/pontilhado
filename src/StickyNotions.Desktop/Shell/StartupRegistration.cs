using Microsoft.Win32;

namespace StickyNotions.Desktop.Shell;

/// <summary>Inicialização junto com o Windows, só para o usuário atual (F10-04).</summary>
/// <param name="user">Raiz do registro do usuário.</param>
internal sealed class StartupRegistration(RegistryKey user)
{
    /// <summary>Argumento que distingue a abertura automática da manual.</summary>
    public const string Argument = "--inicializacao";

    private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";

    /// <summary>Onde o Gerenciador de Tarefas guarda o que o usuário desativou.</summary>
    private const string ApprovedKey = @"Software\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run";

    private const string ValueName = "StickyNotions";

    public bool IsEnabled
    {
        get
        {
            using var key = user.OpenSubKey(RunKey);
            return key?.GetValue(ValueName) is not null;
        }
    }

    public void SetEnabled(bool isEnabled)
    {
        using var key = user.CreateSubKey(RunKey);
        if (isEnabled)
        {
            key.SetValue(ValueName, $"\"{Environment.ProcessPath}\" {Argument}");
        }
        else
        {
            key.DeleteValue(ValueName, throwOnMissingValue: false);
        }
    }

    /// <summary>Substitui a inicialização de outra versão por esta, sem reativar o que estava desativado (F13-23).</summary>
    public void TakeOver(string legacyName)
    {
        using var run = user.OpenSubKey(RunKey, writable: true);
        if (run?.GetValue(legacyName) is null)
        {
            return;
        }

        using var approved = user.OpenSubKey(ApprovedKey, writable: true);
        if (!IsEnabled)
        {
            if (approved?.GetValue(legacyName) is { } state)
            {
                approved.SetValue(ValueName, state, approved.GetValueKind(legacyName));
            }

            SetEnabled(true);
        }

        run.DeleteValue(legacyName);
        approved?.DeleteValue(legacyName, throwOnMissingValue: false);
    }
}
