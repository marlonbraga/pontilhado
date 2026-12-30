using System.Globalization;
using System.Text;

namespace StickyNotions.Domain.Documents;

/// <summary>Calcula o marcador de listas numeradas (F05-35).</summary>
public static class ListNumbering
{
    private static readonly (int Value, string Symbol)[] RomanSymbols =
    [
        (1000, "m"), (900, "cm"), (500, "d"), (400, "cd"), (100, "c"), (90, "xc"),
        (50, "l"), (40, "xl"), (10, "x"), (9, "ix"), (5, "v"), (4, "iv"), (1, "i"),
    ];

    public static string GetMarker(NoteDocument document, int index)
    {
        var number = GetNumber(document, index);
        return (document.Blocks[index].Indent % 3) switch
        {
            1 => ToLetters(number),
            2 => ToRoman(number),
            _ => number.ToString(CultureInfo.InvariantCulture),
        } + ".";
    }

    private static int GetNumber(NoteDocument document, int index)
    {
        var indent = document.Blocks[index].Indent;
        var number = 1;
        for (var previous = index - 1; previous >= 0; previous--)
        {
            var block = document.Blocks[previous];
            if (block.Indent > indent)
            {
                continue;
            }

            if (block.Indent < indent || block.Type != BlockType.NumberedList)
            {
                break;
            }

            number++;
        }

        return number;
    }

    private static string ToLetters(int number)
    {
        var letters = string.Empty;
        for (; number > 0; number = (number - 1) / 26)
        {
            letters = (char)('a' + ((number - 1) % 26)) + letters;
        }

        return letters;
    }

    private static string ToRoman(int number)
    {
        var roman = new StringBuilder();
        foreach (var (value, symbol) in RomanSymbols)
        {
            for (; number >= value; number -= value)
            {
                roman.Append(symbol);
            }
        }

        return roman.ToString();
    }
}
