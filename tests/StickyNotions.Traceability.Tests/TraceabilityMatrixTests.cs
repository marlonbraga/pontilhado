namespace StickyNotions.Traceability.Tests;

public class TraceabilityMatrixTests
{
    private const string Id = "F98-01";
    private const string SpecPath = ".specs/features/F98-exemplo/spec.md";
    private const string TestPath = "tests/Exemplo/ExemploTests.cs";

    private static readonly Citation Clean = new(Id, TestPath, 5);
    private static readonly Citation Defect = new(Id, TestPath, 9, KnownDefectCard: 12);
    private static readonly Citation Tolerated = new(Id, Repository.CiPath, 20, Tolerated: true);
    private static readonly Citation Release = new(Id, Repository.ReleasePath, 30);
    private static readonly ManualMark Manual = new(Id, 8, "Depende do Windows");
    private static readonly BlockedMark Blocked = new(Id, 8, 12, FoundByHand: false);

    [Fact(DisplayName = "F12-01 critério sem citação nem marca é um problema com o ID")]
    public void Criterion_without_verification_is_a_problem()
    {
        var matrix = Build([]);

        Assert.Equal([$"{SpecPath}:7: {Id} sem verificação; cite-o no nome de um teste ou passo do CI, ou marque-o em {Repository.MarksPath}"], matrix.Problems);
        Assert.Equal(matrix.Problems, matrix.Unverified);
        Assert.Empty(matrix.Automated);
    }

    [Fact(DisplayName = "F12-02 ID inexistente em teste, passo ou marca é um problema com o arquivo e a linha")]
    public void Unknown_id_is_a_problem()
    {
        var matrix = Build(
            [Clean, new("F98-77", TestPath, 6), new("F98-78", Repository.CiPath, 21)],
            new ManualMark("F98-79", 9, "Motivo"));

        Assert.Equal(
            [
                $"{TestPath}:6: F98-77 não existe em nenhuma especificação",
                $"{Repository.CiPath}:21: F98-78 não existe em nenhuma especificação",
                $"{Repository.MarksPath}:9: F98-79 não existe em nenhuma especificação",
            ],
            matrix.Problems);
    }

    [Fact(DisplayName = "F12-02 o mesmo ID em dois critérios é um problema, mesmo em especificações diferentes")]
    public void Repeated_id_is_a_problem()
    {
        var matrix = TraceabilityMatrix.Build(new([new(Id, SpecPath, 7), new(Id, "outra/spec.md", 3)], []), new([Clean], []), new([], []));

        Assert.Equal([$"outra/spec.md:3: {Id} já foi usado em outro critério"], matrix.Problems);
        Assert.Equal(1, matrix.Total);
    }

    [Fact(DisplayName = "F12-08 critério provado só na Release conta como automatizado e aparece à parte")]
    public void Release_only_criterion_is_told_apart()
    {
        var release = Build([Release]);
        Assert.Equal(Id, Assert.Single(release.Automated).Id);
        Assert.Equal(Id, Assert.Single(release.ReleaseOnly).Id);

        var both = Build([Release, Clean]);
        Assert.Single(both.Automated);
        Assert.Empty(both.ReleaseOnly);
        Assert.Empty(release.Problems.Concat(both.Problems));
    }

    [Fact(DisplayName = "F12-03 critério manual é aceito com ou sem um teste que cubra uma parte")]
    public void Manual_criterion_is_accepted()
    {
        foreach (var matrix in new[] { Build([], Manual), Build([Clean], Manual) })
        {
            Assert.Equal([Manual], matrix.Manual);
            Assert.Empty(matrix.Automated);
            Assert.Empty(matrix.Problems);
        }
    }

    [Fact(DisplayName = "F12-10 critério bloqueado é aceito com o teste do mesmo card, um passo tolerado ou o roteiro manual")]
    public void Blocked_criterion_is_accepted()
    {
        var byHand = Blocked with { FoundByHand = true };
        foreach (var matrix in new[] { Build([Defect, Clean], Blocked), Build([Tolerated], Blocked), Build([], byHand) })
        {
            Assert.Equal(12, Assert.Single(matrix.Blocked).Card);
            Assert.Empty(matrix.Automated);
            Assert.Empty(matrix.Problems);
        }
    }

    [Fact(DisplayName = "F12-07 bloqueio sem o teste do mesmo defeito é um problema")]
    public void Blocked_criterion_needs_the_test_of_its_defect()
    {
        foreach (var citations in new Citation[][] { [], [Clean], [Defect with { KnownDefectCard = 13 }] })
        {
            var matrix = Build(citations, Blocked);

            Assert.Equal([$"{Repository.MarksPath}:8: {Id} está bloqueado por #12, mas nenhum teste desse defeito o cita"], matrix.Problems);
            Assert.Empty(matrix.Blocked);
        }
    }

    [Fact(DisplayName = "F12-07 defeito conhecido sem a marca de bloqueio é um problema, mesmo com outro teste que passa")]
    public void Known_defect_needs_the_blocked_mark()
    {
        Assert.Equal([$"{TestPath}:9: {Id} tem um defeito conhecido e precisa da marca \"bloqueado\" em {Repository.MarksPath}"], Build([Clean, Defect]).Problems);
        Assert.Equal([$"{Repository.CiPath}:20: {Id} tem um defeito conhecido e precisa da marca \"bloqueado\" em {Repository.MarksPath}"], Build([Tolerated]).Problems);
        Assert.Equal([$"{TestPath}:9: {Id} tem um defeito conhecido, mas está marcado como manual; marque como bloqueado"], Build([Defect], Manual).Problems);
    }

    [Fact(DisplayName = "F12-01 os problemas dos leitores chegam à matriz")]
    public void Reader_problems_are_kept()
    {
        var matrix = TraceabilityMatrix.Build(new([new(Id, SpecPath, 7)], ["a"]), new([Clean], ["b"]), new([], ["c"]));

        Assert.Equal(["a", "b", "c"], matrix.Problems);
    }

    private static TraceabilityMatrix Build(Citation[] citations, params Mark[] marks) =>
        TraceabilityMatrix.Build(new([new(Id, SpecPath, 7)], []), new(citations, []), new(marks, []));
}
