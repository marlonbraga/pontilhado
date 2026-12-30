namespace StickyNotions.Infrastructure.Tests;

/// <summary>Arquivos do repositório, para os testes que conferem a estrutura do projeto.</summary>
internal static class Repository
{
    private static readonly string[] IgnoredFolders = [".git", ".vs", ".vscode", ".idea", ".claude", "bin", "obj", "artifacts", "TestResults"];

    public static string Root { get; } = FindRoot();

    /// <summary>Caminhos relativos à raiz, separados por "/".</summary>
    public static IEnumerable<string> Files() => FilesIn(Root).Select(path => Path.GetRelativePath(Root, path).Replace('\\', '/'));

    private static IEnumerable<string> FilesIn(string folder) =>
        Directory.EnumerateFiles(folder).Where(path => Path.GetFileName(path) != ".git").Concat( // em um worktree, .git é um arquivo
            Directory.EnumerateDirectories(folder)
                .Where(path => !IgnoredFolders.Contains(Path.GetFileName(path), StringComparer.OrdinalIgnoreCase))
                .SelectMany(FilesIn));

    private static string FindRoot()
    {
        for (var folder = new DirectoryInfo(AppContext.BaseDirectory); folder is not null; folder = folder.Parent)
        {
            if (File.Exists(Path.Combine(folder.FullName, "global.json")))
            {
                return folder.FullName;
            }
        }

        throw new InvalidOperationException("A raiz do repositório não foi encontrada.");
    }
}
