using System.Text.RegularExpressions;

namespace StickyNotions.Infrastructure.Tests;

/// <summary>O que o usuário lê e baixa antes de ter o aplicativo.</summary>
public partial class PublicationTests
{
    [Theory(DisplayName = "F13-21 os links do repositório apontam para marlonbraga/sticky-notions")]
    [InlineData("README.md", 5)]
    [InlineData("scripts/instalar.ps1", 1)]
    public void Repository_links_use_the_new_address(string file, int expected)
    {
        var links = RepositoryLink().Matches(Read(file)).Select(match => match.Groups[1].Value).ToList();

        Assert.Equal(Enumerable.Repeat("sticky-notions", expected), links);
    }

    [Fact(DisplayName = "F13-22 o README informa que o app não é oficial nem afiliado à Notion")]
    public void Readme_has_the_disclaimer() =>
        Assert.Contains("Não é um produto oficial da Notion nem é afiliado a ela.", Read("README.md"), StringComparison.Ordinal);

    [Fact(DisplayName = "F13-24 a release se chama Sticky Notions e recebe os arquivos do pacote")]
    public void Release_uses_the_new_name()
    {
        var workflow = Read(".github/workflows/release.yml");

        Assert.Contains("tags: ['v*']", workflow, StringComparison.Ordinal);
        Assert.Contains("./scripts/empacotar.ps1 -Versao ($env:GITHUB_REF_NAME.Substring(1))", workflow, StringComparison.Ordinal);
        Assert.Contains("--title \"Sticky Notions $env:GITHUB_REF_NAME\"", workflow, StringComparison.Ordinal);
        Assert.Contains("gh release upload $env:GITHUB_REF_NAME (Get-Item artifacts/release/*)", workflow, StringComparison.Ordinal);
    }

    private static string Read(string file) => File.ReadAllText(Path.Combine(Repository.Root, file));

    [GeneratedRegex(@"marlonbraga/([\w-]+)")]
    private static partial Regex RepositoryLink();
}
