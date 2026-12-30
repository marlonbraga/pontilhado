using StickyNotions.Domain.Documents;
using StickyNotions.Domain.Markdown;
using StickyNotions.Domain.Notes;

namespace StickyNotions.Application;

/// <summary>Post-it da primeira execução (F01-03).</summary>
internal static class WelcomeNote
{
    public static readonly NoteBounds Bounds = NoteBounds.Default with { Width = 340, Height = 400 };

    public static readonly NoteDocument Document = MarkdownReader.Read(
        """
        ## Olá! Este é seu primeiro post-it
        Escreva como no Notion:
        - [ ] `[]` e espaço cria uma tarefa
        - [ ] `-` e espaço cria uma lista
        - [ ] `->` e espaço cria uma seta →
        - [ ] `#` e espaço cria um título
        - [ ] `/` mostra todos os blocos
        ---
        **Selecione um texto** e use o botão direito para formatar.
        > Arraste pelo topo. O resto está no menu ⋯
        """);
}
