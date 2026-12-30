namespace StickyNotions.Infrastructure.Tests;

/// <summary>O nome antigo só aparece onde nome-antigo.txt permite (F13-03 e AD-008).</summary>
public class OldNameTests
{
    private const string AllowedFile = "tests/StickyNotions.Infrastructure.Tests/nome-antigo.txt";

    // Dividido para que este arquivo não seja uma ocorrência.
    private const string OldName = "ponti" + "lhado";

    private static readonly string[] BinaryExtensions = [".png", ".ico"];

    [Fact(DisplayName = "F13-03 o repositório só tem o nome antigo nas exceções registradas")]
    public void Repository_has_the_old_name_only_where_allowed()
    {
        var files = Repository.Files()
            .Where(path => path != AllowedFile && !BinaryExtensions.Contains(Path.GetExtension(path)))
            .Select(path => (path, File.ReadAllText(Path.Combine(Repository.Root, path))))
            .ToList();

        Assert.True(files.Count > 100, "A varredura encontrou poucos arquivos.");
        Assert.Empty(Problems(files, File.ReadAllLines(Path.Combine(Repository.Root, AllowedFile))));
    }

    [Fact(DisplayName = "F13-03 nome antigo fora das exceções é apontado, no texto e no caminho")]
    public void Unlisted_occurrence_is_a_problem()
    {
        var problems = Problems([("a.md", "O " + OldName.ToUpperInvariant()), (OldName + "/b.md", "nada")], []);

        Assert.Equal(["a.md: 1 linha(s) com o nome antigo, 0 permitida(s)", OldName + "/b.md: nome antigo no caminho"], problems);
    }

    [Fact(DisplayName = "F13-03 quantidade diferente da registrada é apontada")]
    public void Different_count_is_a_problem()
    {
        var text = OldName + "\n" + OldName;

        Assert.Empty(Problems([("a.md", text)], ["a.md\t2\tmotivo"]));
        Assert.Equal(["a.md: 2 linha(s) com o nome antigo, 1 permitida(s)"], Problems([("a.md", text)], ["a.md\t1\tmotivo"]));
        Assert.Equal(["a.md: 0 linha(s) com o nome antigo, 2 permitida(s)"], Problems([("a.md", "")], ["a.md\t2\tmotivo"]));
        Assert.Equal(["b.md: exceção para um arquivo que não existe"], Problems([], ["b.md\t2\tmotivo"]));
    }

    [Fact(DisplayName = "F13-03 uma pasta terminada em barra permite qualquer quantidade")]
    public void Folder_entry_allows_any_count() =>
        Assert.Empty(Problems([("specs/a.md", OldName), ("specs/b.md", "nada")], ["specs/\t*\tmotivo"]));

    /// <param name="files"></param>
    /// <param name="allowed">Linhas "caminho, tabulação, quantidade, tabulação, motivo". Uma pasta termina em "/" e usa "*".</param>
    private static List<string> Problems(IReadOnlyList<(string Path, string Text)> files, IEnumerable<string> allowed)
    {
        var entries = allowed.Select(line => line.Split('\t')).ToList();
        Assert.All(entries, entry => Assert.True(entry.Length == 3 && entry[2].Length > 0, "Exceção sem quantidade ou motivo: " + entry[0]));
        var folders = entries.Where(entry => entry[0].EndsWith('/') && entry[1] == "*").Select(entry => entry[0]).ToList();
        var counts = entries.Where(entry => !entry[0].EndsWith('/')).ToDictionary(entry => entry[0], entry => int.Parse(entry[1], System.Globalization.CultureInfo.InvariantCulture));

        var problems = new List<string>();
        foreach (var (path, text) in files.Where(file => !folders.Any(folder => file.Path.StartsWith(folder, StringComparison.Ordinal))))
        {
            if (path.Contains(OldName, StringComparison.OrdinalIgnoreCase))
            {
                problems.Add($"{path}: nome antigo no caminho");
            }

            var found = text.Split('\n').Count(line => line.Contains(OldName, StringComparison.OrdinalIgnoreCase));
            var expected = counts.GetValueOrDefault(path);
            if (found != expected)
            {
                problems.Add($"{path}: {found} linha(s) com o nome antigo, {expected} permitida(s)");
            }
        }

        problems.AddRange(counts.Keys.Except(files.Select(file => file.Path)).Select(path => $"{path}: exceção para um arquivo que não existe"));
        return problems;
    }
}
