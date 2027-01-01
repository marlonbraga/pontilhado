using System.Text;

namespace StickyNotions.Traceability.Tests;

/// <summary>Transforma a matriz em Markdown (F12-08).</summary>
internal static class Report
{
    public static string Write(TraceabilityMatrix matrix)
    {
        var text = new StringBuilder()
            .Append("## Verificação dos critérios de aceite\n\n")
            .Append("| Critérios | Automatizados | Manuais | Bloqueados | Sem verificação |\n")
            .Append("| --- | --- | --- | --- | --- |\n")
            .Append(Invariant($"| {matrix.Total} | {matrix.Automated.Count} | {matrix.Manual.Count} | {matrix.Blocked.Count} | {matrix.Unverified.Count} |\n"));

        Section(text, "Automatizados, verificados só na Release", matrix.ReleaseOnly.Select(criterion => criterion.Id));
        Section(text, "Manuais", matrix.Manual.Select(mark => $"{mark.Id}: {mark.Reason}"));
        Section(text, "Bloqueados", matrix.Blocked.Select(mark => Invariant($"{mark.Id}: #{mark.Card}{(mark.FoundByHand ? ", roteiro manual" : "")}")));
        Section(text, "Problemas", matrix.Problems);
        return text.ToString();
    }

    /// <summary>Envia o relatório à saída do teste e, no CI, acrescenta-o ao resumo da execução.</summary>
    public static void Publish(string report, Action<string> output, string? summaryPath)
    {
        output(report);
        if (!string.IsNullOrEmpty(summaryPath))
        {
            File.AppendAllText(summaryPath, report + "\n");
        }
    }

    private static void Section(StringBuilder text, string title, IEnumerable<string> items)
    {
        var lines = items.Select(item => $"- {item}\n").ToList();
        if (lines.Count > 0)
        {
            text.Append(Invariant($"\n### {title} ({lines.Count})\n\n")).AppendJoin("", lines);
        }
    }

    private static string Invariant(FormattableString text) => FormattableString.Invariant(text);
}
