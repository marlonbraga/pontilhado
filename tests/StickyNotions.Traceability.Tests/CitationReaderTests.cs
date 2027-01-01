namespace StickyNotions.Traceability.Tests;

public class CitationReaderTests
{
    private const string TestPath = "tests/Exemplo/ExemploTests.cs";

    [Fact(DisplayName = "F12-01 só o ID no nome de um teste que sempre roda é uma citação")]
    public void Reads_ids_from_the_names_of_tests_that_run()
    {
        var reading = CitationReader.ReadTests(TestPath, Sample.Read("tests"));

        Assert.Empty(reading.Problems);
        Assert.Equal(
            [
                new("F98-01", TestPath, 5),
                new("F98-02", TestPath, 5),
                new("F98-03", TestPath, 8),
                new("F98-05", TestPath, 8),
                new("F98-06", TestPath, 28),
                new("F98-07", TestPath, 31, KnownDefectCard: 12),
                new("F98-08", TestPath, 34),
            ],
            reading.Items);
    }

    [Fact(DisplayName = "F12-01 teste que a verificação não consegue interpretar é um problema")]
    public void Unreadable_tests_are_problems()
    {
        var reading = CitationReader.ReadTests(TestPath, Sample.Read("tests-com-problemas"));

        Assert.Equal(
            [
                $"{TestPath}:1: #if em arquivo de teste; o teste pode não rodar",
                $"{TestPath}:4: escreva o atributo do teste em uma só linha",
                $"{TestPath}:10: KnownDefect.StillFails precisa do número do card, escrito na mesma linha",
            ],
            reading.Problems);
        Assert.DoesNotContain(reading.Items, citation => citation.Id == "F98-01");
    }

    [Fact(DisplayName = "F12-01 só o nome de um passo que sempre roda e pode reprovar o CI é uma citação")]
    public void Reads_ids_from_the_names_of_steps_that_run()
    {
        var reading = CitationReader.ReadWorkflow(Repository.CiPath, Sample.Read("workflow"));

        Assert.Empty(reading.Problems);
        Assert.Equal(
            [
                new("F98-01", Repository.CiPath, 14),
                new("F98-02", Repository.CiPath, 14),
                new("F98-03", Repository.CiPath, 19),
                new("F98-04", Repository.CiPath, 21, Tolerated: true),
                new("F98-05", Repository.CiPath, 49),
            ],
            reading.Items);
    }

    [Fact(DisplayName = "F12-01 workflow sem passos é um problema")]
    public void Workflow_without_steps_is_a_problem() =>
        Assert.Equal([$"{Repository.CiPath}: nenhum passo encontrado"], CitationReader.ReadWorkflow(Repository.CiPath, "on: push\n").Problems);
}
