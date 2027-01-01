namespace StickyNotions.Traceability.Tests;

/// <summary>Classifica cada critério pela prova que tem e reúne os problemas.</summary>
internal sealed class TraceabilityMatrix
{
    private readonly List<Criterion> _automated = [];
    private readonly List<Criterion> _releaseOnly = [];
    private readonly List<ManualMark> _manual = [];
    private readonly List<BlockedMark> _blocked = [];
    private readonly List<string> _unverified = [];
    private readonly List<string> _problems;

    private TraceabilityMatrix(IReadOnlyList<Criterion> criteria, IEnumerable<string> problems)
    {
        Total = criteria.Count;
        _problems = [.. problems];
    }

    public int Total { get; }

    /// <summary>Inclui os de <see cref="ReleaseOnly"/>.</summary>
    public IReadOnlyList<Criterion> Automated => _automated;

    /// <summary>Provados somente por um passo do <c>release.yml</c>, que não roda no PR.</summary>
    public IReadOnlyList<Criterion> ReleaseOnly => _releaseOnly;

    public IReadOnlyList<ManualMark> Manual => _manual;

    public IReadOnlyList<BlockedMark> Blocked => _blocked;

    public IReadOnlyList<string> Problems => _problems;

    /// <summary>Os itens de <see cref="Problems"/> que são critérios sem citação nem marca.</summary>
    public IReadOnlyList<string> Unverified => _unverified;

    public static TraceabilityMatrix Build(Reading<Criterion> criteria, Reading<Citation> citations, Reading<Mark> marks)
    {
        var distinct = criteria.Items.DistinctBy(criterion => criterion.Id).ToList();
        var known = distinct.Select(criterion => criterion.Id).ToHashSet();
        var matrix = new TraceabilityMatrix(distinct,
        [
            .. criteria.Problems,
            .. citations.Problems,
            .. marks.Problems,
            .. criteria.Items.Except(distinct).Select(criterion => $"{criterion.Path}:{criterion.Line}: {criterion.Id} já foi usado em outro critério"),
            .. citations.Items.Where(citation => !known.Contains(citation.Id)).Select(citation => Unknown(citation.Path, citation.Line, citation.Id)),
            .. marks.Items.Where(mark => !known.Contains(mark.Id)).Select(mark => Unknown(Repository.MarksPath, mark.Line, mark.Id)),
        ]);

        var citationsById = citations.Items.ToLookup(citation => citation.Id);
        var marksById = marks.Items.ToDictionary(mark => mark.Id);
        foreach (var criterion in distinct)
        {
            matrix.Classify(criterion, [.. citationsById[criterion.Id]], marksById.GetValueOrDefault(criterion.Id));
        }

        return matrix;
    }

    private static string Unknown(string path, int line, string id) => $"{path}:{line}: {id} não existe em nenhuma especificação";

    private void Classify(Criterion criterion, List<Citation> citations, Mark? mark)
    {
        var defect = citations.Find(citation => !citation.IsClean);
        switch (mark)
        {
            case BlockedMark blocked when blocked.FoundByHand || citations.Exists(citation => citation.Tolerated || citation.KnownDefectCard == blocked.Card):
                _blocked.Add(blocked);
                break;
            case BlockedMark blocked:
                _problems.Add($"{Repository.MarksPath}:{blocked.Line}: {criterion.Id} está bloqueado por #{blocked.Card}, mas nenhum teste desse defeito o cita");
                break;
            case not null when defect is not null:
                _problems.Add($"{defect.Path}:{defect.Line}: {criterion.Id} tem um defeito conhecido, mas está marcado como manual; marque como bloqueado");
                break;
            case ManualMark manual:
                _manual.Add(manual);
                break;
            case null when defect is not null:
                _problems.Add($"{defect.Path}:{defect.Line}: {criterion.Id} tem um defeito conhecido e precisa da marca \"bloqueado\" em {Repository.MarksPath}");
                break;
            case null when citations.Count == 0:
                _unverified.Add($"{criterion.Path}:{criterion.Line}: {criterion.Id} sem verificação; cite-o no nome de um teste ou passo do CI, ou marque-o em {Repository.MarksPath}");
                _problems.Add(_unverified[^1]);
                break;
            default:
                _automated.Add(criterion);
                if (citations.TrueForAll(citation => citation.Path == Repository.ReleasePath))
                {
                    _releaseOnly.Add(criterion);
                }

                break;
        }
    }
}
