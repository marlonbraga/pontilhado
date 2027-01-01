using System.Globalization;
using System.Text.RegularExpressions;

namespace StickyNotions.Traceability.Tests;

/// <summary>Extrai as citações que valem como prova: o ID no nome de um teste ou de um passo do CI que sempre roda.</summary>
internal static partial class CitationReader
{
    private const string OwnProject = "tests/StickyNotions.Traceability.Tests/";

    public static Reading<Citation> ReadTests(string path, string text)
    {
        var citations = new List<Citation>();
        var problems = new List<string>();
        var source = new CSharpText(text);
        var code = source.Code.Split('\n');
        var bare = source.Bare.Split('\n');
        var starts = Enumerable.Range(0, bare.Length).Where(index => TestAttribute().IsMatch(bare[index])).ToList();

        problems.AddRange(Enumerable.Range(0, bare.Length)
            .Where(index => Conditional().IsMatch(bare[index]))
            .Select(index => $"{path}:{index + 1}: #if em arquivo de teste; o teste pode não rodar"));

        for (var position = 0; position < starts.Count; position++)
        {
            var start = starts[position];
            var end = position + 1 < starts.Count ? starts[position + 1] : bare.Length;
            if (!ClosesOnSameLine(bare[start]))
            {
                problems.Add($"{path}:{start + 1}: escreva o atributo do teste em uma só linha");
                continue;
            }

            var cards = KnownDefectCards(path, start, bare[start..end], problems);
            if (Skipped().IsMatch(bare[start]))
            {
                continue;
            }

            foreach (var id in Ids(DisplayName().Match(code[start]).Groups[1].Value))
            {
                citations.AddRange(cards.Count == 0
                    ? [new Citation(id, path, start + 1)]
                    : cards.Select(card => new Citation(id, path, start + 1, card)));
            }
        }

        return new(citations, problems);
    }

    public static Reading<Citation> ReadWorkflow(string path, string text)
    {
        var steps = WorkflowReader.Steps(text);
        var citations = steps
            .Where(step => !step.JobMayNotCount && !step.Keys.ContainsKey("if"))
            .Where(step => !step.Keys.TryGetValue("continue-on-error", out var value) || value == "true")
            .SelectMany(step => Ids(step.Keys.GetValueOrDefault("name", ""))
                .Select(id => new Citation(id, path, step.NameLine, Tolerated: step.Keys.ContainsKey("continue-on-error"))));

        return new([.. citations], steps.Count > 0 ? [] : [$"{path}: nenhum passo encontrado"]);
    }

    private static List<int> KnownDefectCards(string path, int start, string[] section, List<string> problems)
    {
        var cards = new List<int>();
        for (var index = 0; index < section.Length; index++)
        {
            foreach (Match call in KnownDefect().Matches(section[index]))
            {
                if (int.TryParse(call.Groups[1].Value, NumberStyles.None, CultureInfo.InvariantCulture, out var card) && card > 0)
                {
                    cards.Add(card);
                }
                else if (!path.StartsWith(OwnProject, StringComparison.Ordinal))
                {
                    problems.Add($"{path}:{start + index + 1}: KnownDefect.StillFails precisa do número do card, escrito na mesma linha");
                }
            }
        }

        return cards;
    }

    private static bool ClosesOnSameLine(string line)
    {
        var depth = 0;
        foreach (var character in line)
        {
            depth += character switch { '[' => 1, ']' => -1, _ => 0 };
            if (character == ']' && depth == 0)
            {
                return true;
            }
        }

        return false;
    }

    private static IEnumerable<string> Ids(string name) => Id().Matches(name).Select(match => match.Value).Distinct();

    // Aceita qualquer quantidade de dígitos: um ID digitado errado aparece como inexistente em vez de sumir.
    [GeneratedRegex(@"\bF\d+-\d+\b")]
    private static partial Regex Id();

    [GeneratedRegex(@"^\s*\[(Fact|Theory)\b")]
    private static partial Regex TestAttribute();

    [GeneratedRegex(@"\bDisplayName\s*=\s*""((?:[^""\\]|\\.)*)""")]
    private static partial Regex DisplayName();

    [GeneratedRegex(@"\b(Skip\w*|Explicit)\s*=")]
    private static partial Regex Skipped();

    [GeneratedRegex(@"^\s*#\s*if\b")]
    private static partial Regex Conditional();

    [GeneratedRegex(@"\bKnownDefect\s*\.\s*StillFails\s*\(\s*([^,)\s]*)")]
    private static partial Regex KnownDefect();
}
