using System.Xml.Linq;

namespace StickyNotions.Traceability.Tests;

/// <summary>Aplica a verificação ao repositório real (AD-005).</summary>
public class RepositoryTraceabilityTests(ITestOutputHelper output)
{
    [Fact(DisplayName = "F12-02 F12-03 F12-08 F12-10 o repositório não tem ID inexistente nem marca inválida, e o relatório é mostrado")]
    public void Repository_has_no_problems()
    {
        var matrix = Repository.Matrix();

        // Antes da asserção, para existir também quando o teste falha.
        Report.Publish(Report.Write(matrix), output.WriteLine, Environment.GetEnvironmentVariable("GITHUB_STEP_SUMMARY"));

        // Critério sem verificação só aparece no relatório até a S6 da F12.
        var problems = matrix.Problems.Except(matrix.Unverified).ToList();
        Assert.True(problems.Count == 0, string.Join('\n', problems));
    }

    [Fact(DisplayName = "a verificação só lê texto: não referencia nenhum projeto do aplicativo")]
    public void Project_has_no_references() =>
        Assert.Empty(XDocument.Parse(Repository.Read("tests/StickyNotions.Traceability.Tests/StickyNotions.Traceability.Tests.csproj")).Descendants("ProjectReference"));
}
