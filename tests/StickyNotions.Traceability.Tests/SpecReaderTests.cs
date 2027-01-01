namespace StickyNotions.Traceability.Tests;

public class SpecReaderTests
{
    private const string Path = ".specs/features/F98-exemplo/spec.md";

    [Fact(DisplayName = "F12-02 os critérios são os itens numerados com ID, com o arquivo e a linha")]
    public void Reads_criteria_with_their_place() =>
        Assert.Equal(
            [new("F98-01", Path, 7), new("F97-01", Path, 9), new("F98-02", Path, 19)],
            SpecReader.Read(Path, Sample.Read("spec")).Items);

    [Fact(DisplayName = "F12-01 critério sem ID, de outra pasta ou fora da lista é um problema, não some")]
    public void Unreadable_criteria_are_problems() =>
        Assert.Equal(
            [
                $"{Path}:8: critério sem ID; comece o item com **F98-NN**",
                $"{Path}:9: F97-01 não pertence à pasta F98",
                $"{Path}:23: F98-03 está fora de uma lista numerada de \"Acceptance Criteria\"",
            ],
            SpecReader.Read(Path, Sample.Read("spec")).Problems);

    [Fact(DisplayName = "F12-01 especificação sem critérios é um problema")]
    public void Empty_specification_is_a_problem() =>
        Assert.Equal([$"{Path}: nenhum critério encontrado"], SpecReader.Read(Path, "# Vazia\n").Problems);

    [Fact(DisplayName = "F12-01 as quebras de linha do Windows não mudam a leitura")]
    public void Windows_line_endings_are_the_same()
    {
        var text = Sample.Read("spec").ReplaceLineEndings("\n");

        Assert.Equal(SpecReader.Read(Path, text).Items, SpecReader.Read(Path, text.ReplaceLineEndings("\r\n")).Items);
    }
}
