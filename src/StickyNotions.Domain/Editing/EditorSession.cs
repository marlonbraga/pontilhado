using StickyNotions.Domain.Documents;

namespace StickyNotions.Domain.Editing;

/// <summary>Sessão de edição de um post-it: estado atual e histórico para desfazer e refazer.</summary>
public sealed class EditorSession
{
    private const int HistoryLimit = 200;

    private readonly LinkedList<EditorState> _undo = new();
    private readonly Stack<EditorState> _redo = new();
    private bool _isTypingRun;

    public EditorSession(NoteDocument document) =>
        State = new EditorState(document, TextSelection.At(0, 0));

    /// <summary>Disparado quando o estado muda, inclusive só a seleção feita por comando.</summary>
    public event EventHandler? StateChanged;

    public EditorState State { get; private set; }

    /// <summary>Digita como um usuário: caractere a caractere, aplicando as conversões automáticas.</summary>
    public void Type(string text)
    {
        foreach (var rune in text.EnumerateRunes())
        {
            TypeCharacter(rune.ToString());
        }

        StateChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Executa um comando como um passo único do histórico.</summary>
    public void Execute(Func<EditorState, EditorState> command)
    {
        var next = command(State);
        if (next == State)
        {
            return;
        }

        if (!next.Document.Equals(State.Document))
        {
            Remember(State);
        }

        _isTypingRun = false;
        State = next;
        StateChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Atualiza a seleção feita pelo usuário na tela. Não entra no histórico.</summary>
    public void Select(TextSelection selection)
    {
        if (selection == State.Selection)
        {
            return;
        }

        _isTypingRun = false;
        State = State with { Selection = selection, TypingFormat = null };
    }

    /// <summary>Aceita uma mudança feita diretamente no controle de texto (composição de IME, corretor).</summary>
    public void AcceptExternalChange(EditorState state)
    {
        if (!state.Document.Equals(State.Document))
        {
            RememberTyping(startsNewRun: false);
        }

        State = state;
    }

    public void Undo()
    {
        if (_undo.Last is { } last)
        {
            _undo.RemoveLast();
            _redo.Push(State);
            Restore(last.Value);
        }
    }

    public void Redo()
    {
        if (_redo.TryPop(out var next))
        {
            _undo.AddLast(State);
            Restore(next);
        }
    }

    private void TypeCharacter(string character)
    {
        RememberTyping(startsNewRun: character == " " || !State.Selection.IsEmpty);
        State = TextCommands.InsertText(State, character);
        if (TypingRules.TryApply(State) is { } converted)
        {
            // Guarda o texto literal para que desfazer reverta só a conversão (F05-27).
            Remember(State);
            State = converted;
            _isTypingRun = false;
        }
    }

    private void RememberTyping(bool startsNewRun)
    {
        if (!_isTypingRun || startsNewRun)
        {
            Remember(State);
        }

        _redo.Clear();
        _isTypingRun = true;
    }

    private void Remember(EditorState state)
    {
        _undo.AddLast(state);
        _redo.Clear();
        if (_undo.Count > HistoryLimit)
        {
            _undo.RemoveFirst();
        }
    }

    private void Restore(EditorState state)
    {
        _isTypingRun = false;
        State = state;
        StateChanged?.Invoke(this, EventArgs.Empty);
    }
}
