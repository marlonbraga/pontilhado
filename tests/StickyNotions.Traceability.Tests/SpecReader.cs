using System.Text.RegularExpressions;

namespace StickyNotions.Traceability.Tests;

/// <summary>Extrai os critérios de um <c>spec.md</c>: itens numerados sob "Acceptance Criteria" que começam com o ID.</summary>
internal static partial class SpecReader
{
    public static Reading<Criterion> Read(string path, string text)
    {
        var criteria = new List<Criterion>();
        var problems = new List<string>();
        var feature = path.Split('/')[^2].Split('-')[0];
        var inCriteria = false;
        var lines = text.ReplaceLineEndings("\n").Split('\n');

        for (var index = 0; index < lines.Length; index++)
        {
            var line = lines[index];
            var place = $"{path}:{index + 1}";
            if (SectionStart().IsMatch(line))
            {
                inCriteria = line.StartsWith("**Acceptance Criteria**", StringComparison.Ordinal);
                continue;
            }

            var id = CriterionItem().Match(line);
            if (inCriteria && NumberedItem().IsMatch(line))
            {
                if (!id.Success)
                {
                    problems.Add($"{place}: critério sem ID; comece o item com **{feature}-NN**");
                    continue;
                }

                if (!id.Groups[1].Value.StartsWith(feature + "-", StringComparison.Ordinal))
                {
                    problems.Add($"{place}: {id.Groups[1].Value} não pertence à pasta {feature}");
                }

                criteria.Add(new(id.Groups[1].Value, path, index + 1));
            }
            else if (id.Success)
            {
                problems.Add($"{place}: {id.Groups[1].Value} está fora de uma lista numerada de \"Acceptance Criteria\"");
            }
        }

        if (criteria.Count == 0)
        {
            problems.Add($"{path}: nenhum critério encontrado");
        }

        return new(criteria, problems);
    }

    [GeneratedRegex(@"^(#{1,6} |\*\*)")]
    private static partial Regex SectionStart();

    [GeneratedRegex(@"^\d+[.)] ")]
    private static partial Regex NumberedItem();

    [GeneratedRegex(@"^\s*(?:\d+[.)]|[-*])\s+\*\*(F\d\d-\d\d)\*\* ")]
    private static partial Regex CriterionItem();
}
