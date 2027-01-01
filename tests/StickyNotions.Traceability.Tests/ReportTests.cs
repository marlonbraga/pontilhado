namespace StickyNotions.Traceability.Tests;

public class ReportTests
{
    [Fact(DisplayName = "F12-08 o relatório mostra os totais, os manuais com motivo, os bloqueados com card e, à parte, os da Release")]
    public void Report_has_every_part()
    {
        var criteria = Enumerable.Range(1, 6).Select(number => new Criterion($"F98-0{number}", "spec.md", number)).ToList();
        var matrix = TraceabilityMatrix.Build(
            new(criteria, []),
            new([new("F98-01", "a.cs", 1), new("F98-02", Repository.ReleasePath, 2), new("F98-04", "a.cs", 3, KnownDefectCard: 12)], []),
            new([new ManualMark("F98-03", 5, "Depende do Windows"), new BlockedMark("F98-04", 6, 12, false), new BlockedMark("F98-05", 7, 13, true)], []));

        Assert.Equal(
            $"""
            ## Verificação dos critérios de aceite

            | Critérios | Automatizados | Manuais | Bloqueados | Sem verificação |
            | --- | --- | --- | --- | --- |
            | 6 | 2 | 1 | 2 | 1 |

            ### Automatizados, verificados só na Release (1)

            - F98-02

            ### Manuais (1)

            - F98-03: Depende do Windows

            ### Bloqueados (2)

            - F98-04: #12
            - F98-05: #13, roteiro manual

            ### Problemas (1)

            - spec.md:6: F98-06 sem verificação; cite-o no nome de um teste ou passo do CI, ou marque-o em {Repository.MarksPath}

            """.ReplaceLineEndings("\n"),
            Report.Write(matrix));
    }

    [Fact(DisplayName = "F12-08 o relatório vai para a saída do teste e para o resumo do CI, sem apagar o que já havia")]
    public void Report_is_published()
    {
        var summary = Path.GetTempFileName();
        try
        {
            File.WriteAllText(summary, "antes\n");
            var output = new List<string>();

            Report.Publish("relatório", output.Add, summary);
            Report.Publish("sem CI", output.Add, null);

            Assert.Equal(["relatório", "sem CI"], output);
            Assert.Equal("antes\nrelatório\n", File.ReadAllText(summary));
        }
        finally
        {
            File.Delete(summary);
        }
    }
}
