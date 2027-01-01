namespace StickyNotions.Traceability.Tests;

public class MarkReaderTests
{
    private const string Header = "# Título\n\n| Critério | Situação | Motivo ou card |\n| --- | --- | --- |\n";

    [Fact(DisplayName = "F12-03 a marca manual é aceita com o motivo")]
    public void Manual_mark_has_a_reason() =>
        Assert.Equal([new ManualMark("F98-01", 5, "Depende do Windows")], Accepted("| F98-01 | manual | Depende do Windows |"));

    [Theory(DisplayName = "F12-10 a marca de bloqueio é aceita com o card do defeito")]
    [InlineData("#12", false)]
    [InlineData("#12, roteiro manual", true)]
    public void Blocked_mark_has_a_card(string card, bool foundByHand) =>
        Assert.Equal([new BlockedMark("F98-01", 5, 12, foundByHand)], Accepted($"| F98-01 | bloqueado | {card} |"));

    [Theory(DisplayName = "F12-03 marca manual sem motivo, com situação desconhecida ou incompleta é um problema")]
    [InlineData("| F98-01 | manual | |", "F98-01 é manual e não diz por que não pode ser automatizado")]
    [InlineData("| F98-01 | Manual | Motivo |", "F98-01 tem a situação \"Manual\"; use \"manual\" ou \"bloqueado\"")]
    [InlineData("| F98-01 | manual |", "a linha precisa ter o ID do critério, a situação e o motivo ou card")]
    [InlineData("| F98-1 | manual | Motivo |", "a linha precisa ter o ID do critério, a situação e o motivo ou card")]
    public void Invalid_manual_mark_is_a_problem(string row, string problem) => AssertRejected(row, problem);

    [Theory(DisplayName = "F12-10 marca de bloqueio sem o número do card é um problema")]
    [InlineData("")]
    [InlineData("#")]
    [InlineData("#0")]
    [InlineData("12")]
    [InlineData("quebra ao abrir")]
    [InlineData("#12 talvez")]
    public void Blocked_mark_without_a_card_is_a_problem(string card) =>
        AssertRejected($"| F98-01 | bloqueado | {card} |", "F98-01 está bloqueado e não tem o card do defeito (\"#12\" ou \"#12, roteiro manual\")");

    [Fact(DisplayName = "F12-03 critério marcado duas vezes é um problema")]
    public void Repeated_mark_is_a_problem()
    {
        var reading = MarkReader.Read(Header + "| F98-01 | manual | Motivo |\n| F98-01 | bloqueado | #12 |\n");

        Assert.Equal([$"{Repository.MarksPath}:6: F98-01 aparece mais de uma vez"], reading.Problems);
    }

    [Fact(DisplayName = "F12-03 arquivo sem a tabela é um problema, e tabela vazia não é")]
    public void Missing_table_is_a_problem()
    {
        Assert.Single(MarkReader.Read("# Título\n").Problems);
        Assert.Empty(MarkReader.Read(Header).Problems);
    }

    private static IReadOnlyList<Mark> Accepted(string row)
    {
        var reading = MarkReader.Read(Header + row + "\n");
        Assert.Empty(reading.Problems);
        return reading.Items;
    }

    private static void AssertRejected(string row, string problem)
    {
        var reading = MarkReader.Read(Header + row + "\n");
        Assert.Empty(reading.Items);
        Assert.Equal([$"{Repository.MarksPath}:5: {problem}"], reading.Problems);
    }
}
