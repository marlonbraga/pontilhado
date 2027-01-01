namespace StickyNotions.Traceability.Tests;

/// <summary>O que um leitor encontrou. Problemas são devolvidos, e não lançados, para que uma execução mostre todos.</summary>
internal sealed record Reading<T>(IReadOnlyList<T> Items, IReadOnlyList<string> Problems)
{
    public static Reading<T> Merge(IEnumerable<Reading<T>> readings)
    {
        var all = readings.ToList();
        return new([.. all.SelectMany(reading => reading.Items)], [.. all.SelectMany(reading => reading.Problems)]);
    }
}

internal sealed record Criterion(string Id, string Path, int Line);

/// <param name="Id"></param>
/// <param name="Path"></param>
/// <param name="Line"></param>
/// <param name="KnownDefectCard">Card do defeito, quando o teste usa <c>KnownDefect.StillFails</c>.</param>
/// <param name="Tolerated">O passo do CI pode falhar sem reprovar (<c>continue-on-error: true</c>).</param>
internal sealed record Citation(string Id, string Path, int Line, int? KnownDefectCard = null, bool Tolerated = false)
{
    public bool IsClean => KnownDefectCard is null && !Tolerated;
}

internal abstract record Mark(string Id, int Line);

internal sealed record ManualMark(string Id, int Line, string Reason) : Mark(Id, Line);

/// <param name="Id"></param>
/// <param name="Line"></param>
/// <param name="Card"></param>
/// <param name="FoundByHand">O defeito foi visto no roteiro manual, sem teste que o reproduza.</param>
internal sealed record BlockedMark(string Id, int Line, int Card, bool FoundByHand) : Mark(Id, Line);
