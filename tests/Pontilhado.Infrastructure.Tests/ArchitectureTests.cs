using System.Reflection;
using Pontilhado.Application;
using Pontilhado.Domain.Notes;

namespace Pontilhado.Infrastructure.Tests;

/// <summary>Protege a direção das dependências descrita em docs/arquitetura.md.</summary>
public class ArchitectureTests
{
    [Fact]
    public void Domain_depends_on_no_other_project() => Assert.Empty(ProjectReferences(typeof(Note).Assembly));

    [Fact]
    public void Application_depends_only_on_the_domain() =>
        Assert.Equal(["Pontilhado.Domain"], ProjectReferences(typeof(NoteBoard).Assembly));

    [Fact]
    public void Infrastructure_does_not_depend_on_the_interface() =>
        Assert.DoesNotContain("Pontilhado.Desktop", ProjectReferences(typeof(JsonNoteStore).Assembly));

    private static string[] ProjectReferences(Assembly assembly) =>
        [.. assembly.GetReferencedAssemblies().Select(name => name.Name!).Where(name => name.StartsWith("Pontilhado", StringComparison.Ordinal))];
}
