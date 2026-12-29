# F06: Atalhos de teclado e menu `/`

Como usuário do Notion, quero formatar sem tirar as mãos do teclado.

## Estilos

| Id | Atalho | Ação |
|---|---|---|
| F06-01 | `Ctrl+B` / `Ctrl+I` / `Ctrl+U` | Negrito / itálico / sublinhado |
| F06-02 | `Ctrl+Shift+S` | Tachado |
| F06-03 | `Ctrl+E` | Código no texto |
| F06-04 | `Ctrl+Shift+H` | Destaque |
| F06-05 | `Ctrl+K` | Adicionar, trocar ou remover link do texto selecionado |

Com seleção, o atalho alterna o estilo: se todo o trecho já o tem, remove. Sem seleção, vale para o que for digitado a seguir.
Colar um endereço `http(s)` sobre um texto selecionado cria um link. `Ctrl+clique` abre links `http`, `https` e `mailto`; outros esquemas são ignorados.

## Tipos de bloco

`Ctrl+Shift+número`, como no Notion para Windows. `Ctrl+Alt+número` também funciona e é a alternativa quando o Windows reserva
`Ctrl+Shift+0` para trocar o idioma do teclado. `AltGr+número` continua digitando `¹`, `²` e `³`.

| Id | Número | Tipo |
|---|---|---|
| F06-10 | `0` | Texto |
| F06-11 | `1`, `2`, `3` | Título 1, 2, 3 |
| F06-12 | `4` | Tarefa |
| F06-13 | `5` | Lista com marcador |
| F06-14 | `6` | Lista numerada |
| F06-15 | `7` | Toggle |
| F06-16 | `8` | Bloco de código |

## Edição

| Id | Atalho | Ação |
|---|---|---|
| F06-20 | `Ctrl+Enter` | Marca/desmarca a tarefa; recolhe/expande o toggle |
| F06-21 | `Ctrl+D` | Duplica o bloco |
| F06-22 | `Ctrl+Shift+↑` / `Ctrl+Shift+↓` | Move o bloco, com seus sub-itens |
| F06-23 | `Ctrl+Z` / `Ctrl+Y` ou `Ctrl+Shift+Z` | Desfaz / refaz, inclusive formatação |
| F06-24 | `Ctrl+A` | Primeiro seleciona o bloco; de novo, todo o post-it |
| F06-25 | `Ctrl+C` / `Ctrl+X` / `Ctrl+V` | Entre post-its, preserva a formatação. Para outros programas, copia como Markdown. Ao colar texto, o Markdown é interpretado. |
| F06-26 | `Ctrl+Shift+V` | Cola sem interpretar formatação |

## Menu `/`

| Id | Critério |
|---|---|
| F06-30 | Digitar `/` no início do bloco ou depois de um espaço abre a lista de blocos. |
| F06-31 | Continuar digitando filtra por nomes em português e em inglês, sem diferenciar acentos: `/titulo`, `/h1`, `/todo`, `/tarefa`. |
| F06-32 | `↑` e `↓` navegam; `Enter` ou `Tab` aplica; `Esc` fecha e mantém o texto. Clicar também aplica. |
| F06-33 | Aplicar remove o `/comando` digitado e transforma o bloco atual. |
| F06-34 | Sem resultados, o menu desaparece e o texto permanece. |
