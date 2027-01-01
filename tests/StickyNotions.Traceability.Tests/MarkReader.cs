using System.Globalization;
using System.Text.RegularExpressions;

namespace StickyNotions.Traceability.Tests;

/// <summary>Lê a tabela de critérios manuais e bloqueados.</summary>
internal static partial class MarkReader
{
    public static Reading<Mark> Read(string text)
    {
        var marks = new List<Mark>();
        var problems = new List<string>();
        var lines = text.ReplaceLineEndings("\n").Split('\n');
        var header = Array.FindIndex(lines, line => Header().IsMatch(line));
        if (header < 0 || header + 1 >= lines.Length || !Separator().IsMatch(lines[header + 1]))
        {
            return new([], [$"{Repository.MarksPath}: a tabela \"Critério | Situação | Motivo ou card\" não foi encontrada"]);
        }

        for (var index = 0; index < lines.Length; index++)
        {
            if (index == header || index == header + 1 || !lines[index].TrimStart().StartsWith('|'))
            {
                continue;
            }

            var mark = ReadRow(lines[index], index + 1, out var problem);
            if (mark is null)
            {
                problems.Add($"{Repository.MarksPath}:{index + 1}: {problem}");
            }
            else if (marks.Exists(other => other.Id == mark.Id))
            {
                problems.Add($"{Repository.MarksPath}:{index + 1}: {mark.Id} aparece mais de uma vez");
            }
            else
            {
                marks.Add(mark);
            }
        }

        return new(marks, problems);
    }

    private static Mark? ReadRow(string row, int line, out string problem)
    {
        problem = "";
        var cells = row.Trim().Trim('|').Split('|').Select(cell => cell.Trim()).ToArray();
        if (cells.Length != 3 || !Id().IsMatch(cells[0]))
        {
            problem = "a linha precisa ter o ID do critério, a situação e o motivo ou card";
            return null;
        }

        var (id, detail) = (cells[0], cells[2]);
        switch (cells[1])
        {
            case "manual" when detail.Length > 0:
                return new ManualMark(id, line, detail);
            case "manual":
                problem = $"{id} é manual e não diz por que não pode ser automatizado";
                return null;
            case "bloqueado" when Card().Match(detail) is { Success: true } card:
                return new BlockedMark(id, line, int.Parse(card.Groups[1].Value, CultureInfo.InvariantCulture), card.Groups[2].Success);
            case "bloqueado":
                problem = $"{id} está bloqueado e não tem o card do defeito (\"#12\" ou \"#12, roteiro manual\")";
                return null;
            default:
                problem = $"{id} tem a situação \"{cells[1]}\"; use \"manual\" ou \"bloqueado\"";
                return null;
        }
    }

    [GeneratedRegex(@"^\|\s*Critério\s*\|\s*Situação\s*\|\s*Motivo ou card\s*\|\s*$")]
    private static partial Regex Header();

    [GeneratedRegex(@"^\|(\s*:?-+:?\s*\|){3}\s*$")]
    private static partial Regex Separator();

    [GeneratedRegex(@"^F\d\d-\d\d$")]
    private static partial Regex Id();

    [GeneratedRegex(@"^#([1-9]\d{0,8})(, roteiro manual)?$")]
    private static partial Regex Card();
}
