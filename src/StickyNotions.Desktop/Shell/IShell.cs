namespace StickyNotions.Desktop.Shell;

/// <summary>O que as telas pedem ao aplicativo e que vai além dos post-its em si.</summary>
internal interface IShell
{
    void OpenManager();

    /// <summary>Mostra o post-it, traz para a frente e põe o cursor nele.</summary>
    void FocusNote(Guid id);

    void ShowError(string message);
}
