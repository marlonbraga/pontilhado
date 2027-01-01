namespace StickyNotions.Traceability.Tests;

/// <summary>
/// Código C# sem comentários (<see cref="Code"/>) e também sem o conteúdo dos textos (<see cref="Bare"/>).
/// O que sai vira espaço, e cada posição continua na mesma linha e coluna nas duas versões.
/// </summary>
internal sealed class CSharpText
{
    private readonly string _source;
    private readonly char[] _code;
    private readonly char[] _bare;
    private int _position;

    public CSharpText(string source)
    {
        _source = source.ReplaceLineEndings("\n");
        _code = _source.ToCharArray();
        _bare = _source.ToCharArray();
        Scan();
        Code = new string(_code);
        Bare = new string(_bare);
    }

    public string Code { get; }

    public string Bare { get; }

    private void Scan()
    {
        while (_position < _source.Length)
        {
            if (At("//"))
            {
                Blank(EndOfLine(), _code, _bare);
            }
            else if (At("/*"))
            {
                Blank(After("*/", _position + 2), _code, _bare);
            }
            else if (_source[_position] == '\'')
            {
                Blank(EndOfQuoted('\''), _bare);
            }
            else if (_source[_position] == '"')
            {
                Blank(EndOfString(), _bare);
            }
            else
            {
                _position++;
            }
        }
    }

    private int EndOfString()
    {
        var quotes = 0;
        while (_position + quotes < _source.Length && _source[_position + quotes] == '"')
        {
            quotes++;
        }

        if (quotes >= 3)
        {
            return After(new string('"', quotes), _position + quotes);
        }

        var verbatim = Before(1) == '@' || (Before(1) == '$' && Before(2) == '@');
        return verbatim ? EndOfVerbatim() : EndOfQuoted('"');
    }

    private int EndOfVerbatim()
    {
        for (var index = _position + 1; index < _source.Length; index++)
        {
            if (_source[index] != '"')
            {
                continue;
            }

            if (index + 1 < _source.Length && _source[index + 1] == '"')
            {
                index++;
                continue;
            }

            return index + 1;
        }

        return _source.Length;
    }

    private int EndOfQuoted(char quote)
    {
        for (var index = _position + 1; index < _source.Length && _source[index] != '\n'; index++)
        {
            if (_source[index] == '\\')
            {
                index++;
            }
            else if (_source[index] == quote)
            {
                return index + 1;
            }
        }

        return EndOfLine();
    }

    private bool At(string text) => string.CompareOrdinal(_source, _position, text, 0, text.Length) == 0;

    private char Before(int distance) => _position >= distance ? _source[_position - distance] : '\0';

    private int EndOfLine()
    {
        var end = _source.IndexOf('\n', _position);
        return end < 0 ? _source.Length : end;
    }

    private int After(string text, int start)
    {
        var index = _source.IndexOf(text, start, StringComparison.Ordinal);
        return index < 0 ? _source.Length : index + text.Length;
    }

    private void Blank(int end, params char[][] targets)
    {
        for (; _position < end; _position++)
        {
            if (_source[_position] == '\n')
            {
                continue;
            }

            foreach (var target in targets)
            {
                target[_position] = ' ';
            }
        }
    }
}
