using System.Globalization;
using System.Text;

namespace StickyNotions.Domain;

/// <summary>Normaliza texto para comparações que ignoram acentos e maiúsculas.</summary>
public static class TextNormalizer
{
    public static string Fold(string text)
    {
        var folded = new StringBuilder(text.Length);
        foreach (var character in text.Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark)
            {
                folded.Append(char.ToLowerInvariant(character));
            }
        }

        return folded.ToString().Normalize(NormalizationForm.FormC);
    }
}
