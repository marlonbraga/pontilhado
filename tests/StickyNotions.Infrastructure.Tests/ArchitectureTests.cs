using System.Reflection;
using System.Xml.Linq;
using StickyNotions.Application;
using StickyNotions.Domain.Notes;

namespace StickyNotions.Infrastructure.Tests;

/// <summary>Protege a direção das dependências descrita em docs/arquitetura.md.</summary>
public class ArchitectureTests
{
    [Fact]
    public void Domain_depends_on_no_other_project() => Assert.Empty(ProjectReferences(typeof(Note).Assembly));

    [Fact]
    public void Application_depends_only_on_the_domain() =>
        Assert.Equal(["StickyNotions.Domain"], ProjectReferences(typeof(NoteBoard).Assembly));

    [Fact]
    public void Infrastructure_does_not_depend_on_the_interface() =>
        Assert.DoesNotContain("StickyNotions.Desktop", ProjectReferences(typeof(JsonNoteStore).Assembly));

    [Fact(DisplayName = "F13-02 a solução, os projetos e o executável usam o nome StickyNotions")]
    public void Solution_projects_and_executable_use_the_new_name()
    {
        var projects = Repository.Files().Where(path => path.EndsWith(".csproj", StringComparison.Ordinal)).ToList();
        var solution = XDocument.Load(Path.Combine(Repository.Root, "StickyNotions.slnx"));
        var desktop = XDocument.Load(Path.Combine(Repository.Root, "src/StickyNotions.Desktop/StickyNotions.Desktop.csproj"));

        Assert.Equal(9, projects.Count);
        Assert.All(projects, path => Assert.Matches(@"^(src|tests)/(StickyNotions\.[\w.]+)/\2\.csproj$", path));
        Assert.Equal(projects.Order(), solution.Descendants("Project").Select(project => project.Attribute("Path")!.Value).Order());
        Assert.Equal("StickyNotions", desktop.Descendants("AssemblyName").Single().Value);
        Assert.Equal("StickyNotions.Desktop", desktop.Descendants("RootNamespace").Single().Value);
    }

    [Fact(DisplayName = "F13-02 todo namespace do código começa com StickyNotions")]
    public void Every_namespace_uses_the_new_name()
    {
        var namespaces = Repository.Files()
            .Where(path => path.EndsWith(".cs", StringComparison.Ordinal))
            .SelectMany(path => File.ReadLines(Path.Combine(Repository.Root, path)))
            .Where(line => line.StartsWith("namespace ", StringComparison.Ordinal))
            .ToList();

        Assert.NotEmpty(namespaces);
        Assert.All(namespaces, line => Assert.StartsWith("namespace StickyNotions.", line, StringComparison.Ordinal));
    }

    private static string[] ProjectReferences(Assembly assembly) =>
        [.. assembly.GetReferencedAssemblies().Select(name => name.Name!).Where(name => name.StartsWith("StickyNotions", StringComparison.Ordinal))];
}
