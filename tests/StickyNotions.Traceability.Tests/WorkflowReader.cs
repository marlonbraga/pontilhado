using System.Text.RegularExpressions;

namespace StickyNotions.Traceability.Tests;

/// <summary>Lê os passos de um workflow do GitHub Actions pela indentação, sem depender de uma biblioteca de YAML.</summary>
internal static partial class WorkflowReader
{
    public static IReadOnlyList<Step> Steps(string text)
    {
        var steps = new List<Step>();
        var job = new Job();
        Step? step = null;
        var inJobs = false;
        int? jobIndent = null, jobKeyIndent = null, blockIndent = null;
        var lines = text.ReplaceLineEndings("\n").Split('\n');

        for (var index = 0; index < lines.Length; index++)
        {
            var line = lines[index];
            var indent = line.Length - line.TrimStart().Length;
            if (string.IsNullOrWhiteSpace(line) || indent > blockIndent)
            {
                continue;
            }

            blockIndent = null;
            if (line.TrimStart().StartsWith('#'))
            {
                continue;
            }

            var entry = Entry().Match(line);
            var startsItem = entry.Groups["dash"].Length > 0;
            var keyIndent = entry.Success ? entry.Groups["key"].Index : indent;
            var key = entry.Groups["key"].Value.Trim('"', '\'');
            var value = Unquote(entry.Groups["value"].Value);
            if (entry.Success && BlockScalar().IsMatch(value))
            {
                blockIndent = keyIndent;
            }

            if (indent == 0)
            {
                inJobs = key == "jobs";
                (jobIndent, jobKeyIndent, step) = (null, null, null);
            }
            else if (inJobs && indent <= (jobIndent ??= indent))
            {
                (job, jobKeyIndent, step) = (new Job(), null, null);
            }
            else if (inJobs && !startsItem && indent <= (jobKeyIndent ??= indent))
            {
                job.Key = key;
                job.MayNotCount |= key is "if" or "continue-on-error";
                step = null;
            }
            else if (inJobs && job.Key == "steps")
            {
                if (startsItem && (step is null || keyIndent <= step.KeyIndent))
                {
                    steps.Add(step = new Step(job, keyIndent));
                }

                if (entry.Success && keyIndent == step?.KeyIndent)
                {
                    step.Keys[key] = value;
                    step.NameLine = key == "name" ? index + 1 : step.NameLine;
                }
            }
        }

        return steps;
    }

    private static string Unquote(string value)
    {
        value = value.Trim();
        if (value.Length > 0 && value[0] is '"' or '\'')
        {
            var end = value.IndexOf(value[0], 1);
            return end < 0 ? value : value[1..end];
        }

        return Comment().Replace(value, "").Trim();
    }

    [GeneratedRegex(@"^\s*(?<dash>-\s+)?(?<key>[\w-]+|""[\w-]+""|'[\w-]+')\s*:(?:\s+(?<value>.*))?$")]
    private static partial Regex Entry();

    [GeneratedRegex(@"^[|>][+\-\d]*$")]
    private static partial Regex BlockScalar();

    [GeneratedRegex(@"(^|\s)#.*$")]
    private static partial Regex Comment();

    internal sealed class Job
    {
        public string Key { get; set; } = "";

        public bool MayNotCount { get; set; }
    }

    internal sealed class Step(Job job, int keyIndent)
    {
        public int KeyIndent { get; } = keyIndent;

        public int NameLine { get; set; }

        /// <summary>O job tem <c>if:</c> ou <c>continue-on-error:</c>, mesmo que escritos depois dos passos.</summary>
        public bool JobMayNotCount => job.MayNotCount;

        public Dictionary<string, string> Keys { get; } = new(StringComparer.Ordinal);
    }
}
