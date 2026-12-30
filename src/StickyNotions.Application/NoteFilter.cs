using StickyNotions.Domain;
using StickyNotions.Domain.Notes;

namespace StickyNotions.Application;

public enum VisibilityFilter
{
    All,
    Visible,
    Hidden,
}

/// <summary>Critérios do gerenciador (F08-03 e F08-04). Os critérios se somam.</summary>
public sealed record NoteFilter(string Query = "", VisibilityFilter Visibility = VisibilityFilter.All, Tag? Tag = null)
{
    public IReadOnlyList<Note> Apply(IEnumerable<Note> notes)
    {
        var words = TextNormalizer.Fold(Query).Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return [.. notes
            .Where(MatchesVisibility)
            .Where(note => Tag is null || note.Tags.Contains(Tag))
            .Where(note => MatchesWords(note, words))
            .OrderByDescending(note => note.UpdatedAt)];
    }

    private static bool MatchesWords(Note note, string[] words)
    {
        if (words.Length == 0)
        {
            return true;
        }

        var content = TextNormalizer.Fold(note.Document.ToPlainText() + "\n" + string.Join('\n', note.Tags.Select(tag => "#" + tag.Name)));
        return words.All(word => content.Contains(word, StringComparison.Ordinal));
    }

    private bool MatchesVisibility(Note note) => Visibility switch
    {
        VisibilityFilter.Visible => note.IsVisible,
        VisibilityFilter.Hidden => !note.IsVisible,
        _ => true,
    };
}
