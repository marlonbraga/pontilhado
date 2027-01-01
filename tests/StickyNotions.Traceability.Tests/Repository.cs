namespace StickyNotions.Traceability.Tests;

/// <summary>Acha a raiz do repositório e lê os arquivos que a verificação cruza.</summary>
internal static class Repository
{
    public const string MarksPath = ".specs/VERIFICACAO.md";
    public const string CiPath = ".github/workflows/ci.yml";
    public const string ReleasePath = ".github/workflows/release.yml";

    private static readonly string[] BuildFolders = ["bin", "obj"];

    private static string Root { get; } = FindRoot();

    public static string Read(string path) => File.ReadAllText(Path.Combine(Root, path));

    public static IReadOnlyList<string> SpecPaths() =>
        NotEmpty([.. Directory.EnumerateDirectories(Path.Combine(Root, ".specs/features")).Select(folder => Relative(folder) + "/spec.md").Order(StringComparer.Ordinal)], "especificação");

    public static IReadOnlyList<string> TestPaths() =>
        NotEmpty([.. Directory.EnumerateFiles(Path.Combine(Root, "tests"), "*.cs", SearchOption.AllDirectories)
            .Select(Relative)
            .Where(path => !path.Split('/').Any(BuildFolders.Contains))
            .Order(StringComparer.Ordinal)], "arquivo de teste");

    public static TraceabilityMatrix Matrix() => TraceabilityMatrix.Build(
        Reading<Criterion>.Merge(SpecPaths().Select(path => SpecReader.Read(path, Read(path)))),
        Reading<Citation>.Merge(
        [
            .. TestPaths().Select(path => CitationReader.ReadTests(path, Read(path))),
            CitationReader.ReadWorkflow(CiPath, Read(CiPath)),
            CitationReader.ReadWorkflow(ReleasePath, Read(ReleasePath)),
        ]),
        MarkReader.Read(Read(MarksPath)));

    private static string Relative(string path) => Path.GetRelativePath(Root, path).Replace('\\', '/');

    private static List<string> NotEmpty(List<string> paths, string kind) =>
        paths.Count > 0 ? paths : throw new InvalidOperationException($"Nenhum(a) {kind} foi encontrado(a) em {Root}.");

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
