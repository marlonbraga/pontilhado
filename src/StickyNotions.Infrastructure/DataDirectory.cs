namespace StickyNotions.Infrastructure;

/// <summary>Pastas de dados em uso nesta execução.</summary>
/// <param name="Root">Pasta de dados do aplicativo.</param>
/// <param name="LegacyRoot">Pasta da versão 1.0.0 a migrar, ou nulo se não se deve migrar (F13-13).</param>
/// <param name="SharesFolderWithLegacy">Verdadeiro se a versão 1.0.0 usaria esta mesma pasta (F13-26).</param>
public sealed record DataLocations(string Root, string? LegacyRoot, bool SharesFolderWithLegacy)
{
    public string Notes => Path.Combine(Root, "notas");
}

/// <summary>Escolhe a pasta de dados do aplicativo (F09-01, F09-08, F13-11 e F13-12).</summary>
public static class DataDirectory
{
    public const string EnvironmentVariable = "STICKYNOTIONS_DADOS";

    public static DataLocations Current =>
        Resolve(Environment.GetEnvironmentVariable, Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData));

    public static DataLocations Resolve(Func<string, string?> variable, string appData)
    {
        var legacyDefault = Path.Combine(appData, LegacyNames.Product);
        var legacyCustom = Custom(LegacyNames.EnvironmentVariable);
        var custom = Custom(EnvironmentVariable) ?? legacyCustom;
        var root = custom ?? Path.Combine(appData, "StickyNotions");
        return new DataLocations(root, custom is null ? legacyDefault : null, IsSameFolder(root, legacyCustom ?? legacyDefault));

        string? Custom(string name) => variable(name) is { Length: > 0 } value ? Path.GetFullPath(value) : null;
    }

    private static bool IsSameFolder(string first, string second) =>
        string.Equals(Path.TrimEndingDirectorySeparator(first), Path.TrimEndingDirectorySeparator(second), StringComparison.OrdinalIgnoreCase);
}
