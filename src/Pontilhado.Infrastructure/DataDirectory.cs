namespace Pontilhado.Infrastructure;

/// <summary>Pasta de dados do aplicativo (F09-01 e F09-08).</summary>
public static class DataDirectory
{
    public const string EnvironmentVariable = "PONTILHADO_DADOS";

    public static string Root =>
        Environment.GetEnvironmentVariable(EnvironmentVariable) is { Length: > 0 } custom
            ? Path.GetFullPath(custom)
            : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Pontilhado");

    public static string Notes => Path.Combine(Root, "notas");
}
