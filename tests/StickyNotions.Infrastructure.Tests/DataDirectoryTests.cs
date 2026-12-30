namespace StickyNotions.Infrastructure.Tests;

public class DataDirectoryTests
{
    private static readonly string AppData = Path.GetFullPath("appdata");
    private static readonly string First = Path.GetFullPath("primeira");
    private static readonly string Second = Path.GetFullPath("segunda");
    private static readonly string Legacy = Path.Combine(AppData, "Pontilhado");

    [Fact(DisplayName = "F13-05 sem variáveis, usa a pasta nova e migra a antiga")]
    public void Without_variables_the_new_folder_is_used()
    {
        var expected = new DataLocations(Path.Combine(AppData, "StickyNotions"), Legacy, SharesFolderWithLegacy: false);

        Assert.Equal(expected, Resolve(null, null));
        Assert.Equal(expected, Resolve("", ""));
        Assert.Equal(Path.Combine(AppData, "StickyNotions", "notas"), expected.Notes);
    }

    [Fact(DisplayName = "F13-11 STICKYNOTIONS_DADOS prevalece sobre PONTILHADO_DADOS")]
    public void New_variable_wins()
    {
        Assert.Equal(First, Resolve(First, null).Root);
        Assert.Equal(First, Resolve(First, Second).Root);
    }

    [Fact(DisplayName = "F13-12 PONTILHADO_DADOS sozinha continua valendo")]
    public void Old_variable_alone_is_accepted()
    {
        Assert.Equal(Second, Resolve(null, Second).Root);
        Assert.Equal(Second, Resolve("", Second).Root);
    }

    [Fact(DisplayName = "F13-13 com qualquer variável definida não há pasta a migrar")]
    public void Any_variable_disables_the_migration()
    {
        Assert.Null(Resolve(First, null).LegacyRoot);
        Assert.Null(Resolve(null, Second).LegacyRoot);
        Assert.Null(Resolve(First, Second).LegacyRoot);
    }

    [Fact(DisplayName = "F13-26 reconhece quando a versão antiga usaria a mesma pasta")]
    public void Shared_folder_is_recognized()
    {
        Assert.True(Resolve(null, Second).SharesFolderWithLegacy);
        Assert.True(Resolve(Second.ToUpperInvariant() + Path.DirectorySeparatorChar, Second).SharesFolderWithLegacy);
        Assert.True(Resolve(Legacy, null).SharesFolderWithLegacy);
        Assert.False(Resolve(First, Second).SharesFolderWithLegacy);
        Assert.False(Resolve(First, null).SharesFolderWithLegacy);
    }

    private static DataLocations Resolve(string? current, string? legacy) =>
        DataDirectory.Resolve(name => name switch { "STICKYNOTIONS_DADOS" => current, "PONTILHADO_DADOS" => legacy, _ => null }, AppData);
}
