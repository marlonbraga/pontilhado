# F05: Escrita no estilo Notion

Como usuário do Notion, quero que meus hábitos de digitação funcionem aqui sem adaptação.

> **Fonte da tabela.** As tabelas refletem o comportamento conhecido do Notion no Windows. A página oficial
> (<https://www.notion.com/help/keyboard-shortcuts>) não pôde ser consultada durante a escrita. Ao notar diferença, corrija aqui primeiro.

## Símbolos (convertem ao digitar espaço)

| Id | Digitar | Resultado |
|---|---|---|
| F05-01 | `->` + espaço | `→` |
| F05-02 | `<-` + espaço | `←` |
| F05-03 | `<->` + espaço | `↔` |
| F05-04 | `=>` + espaço | `⇒` |
| F05-05 | `>=`, `<=`, `!=` + espaço | `≥`, `≤`, `≠` |
| F05-06 | `--` + espaço | `—` |

O espaço digitado é mantido depois do símbolo. A conversão funciona em qualquer posição da linha.

## Blocos (no início da linha)

| Id | Digitar | Resultado |
|---|---|---|
| F05-10 | `-`, `*` ou `+` + espaço | Lista com marcador |
| F05-11 | `1.` (ou outro número), `a.` ou `i.` + espaço | Lista numerada |
| F05-12 | `[]` ou `[ ]` + espaço; `[x]` + espaço | Tarefa; tarefa concluída |
| F05-13 | `#`, `##`, `###` + espaço | Título 1, 2, 3 |
| F05-14 | `>` + espaço | Lista recolhível (toggle) |
| F05-15 | `"` + espaço | Citação |
| F05-16 | ` ``` ` | Bloco de código |
| F05-17 | `---` | Divisor |

A conversão preserva o texto que já existia depois do cursor.

## Estilos dentro do texto

| Id | Digitar | Resultado |
|---|---|---|
| F05-20 | `**texto**` | **negrito** |
| F05-21 | `*texto*` ou `_texto_` | *itálico* |
| F05-22 | `` `texto` `` | `código` |
| F05-23 | `~texto~` ou `~~texto~~` | ~~tachado~~ |

| Id | Critério |
|---|---|
| F05-24 | Os marcadores somem e o que for digitado em seguida não herda o estilo. |
| F05-25 | Marcadores vazios ou com espaço colado por dentro (`* texto *`) não convertem. `_` no meio de palavra (`nome_do_arquivo_x`) também não. |
| F05-26 | Nada é convertido dentro de bloco de código ou de código no texto. |
| F05-27 | `Ctrl+Z` logo após uma conversão desfaz só a conversão e devolve os caracteres digitados. |

## Comportamento dos blocos

| Id | Critério |
|---|---|
| F05-30 | `Enter` divide o bloco. Listas e tarefas continuam no bloco seguinte (a nova tarefa nasce desmarcada). Depois de título ou citação vem texto comum. |
| F05-39 | `Enter` em um toggle aberto cria um item dentro dele; em um toggle recolhido, cria outro toggle abaixo. |
| F05-31 | `Enter` em item vazio de lista reduz um nível de recuo; no nível zero, vira texto. |
| F05-32 | `Shift+Enter` quebra a linha dentro do mesmo bloco. |
| F05-33 | `Backspace` no início de um bloco formatado o transforma em texto. Em texto recuado, reduz o recuo. Em texto no nível zero, junta com o bloco anterior. |
| F05-34 | `Tab` e `Shift+Tab` aumentam e reduzem o recuo, levando os sub-itens junto. Um item só pode ficar um nível abaixo do anterior. |
| F05-35 | A numeração é recalculada automaticamente e varia por nível: `1.`, `a.`, `i.`. |
| F05-36 | Clicar na caixa de uma tarefa marca ou desmarca. Tarefas concluídas ficam riscadas e esmaecidas. |
| F05-37 | Clicar na seta de um toggle recolhe ou expande os itens recuados abaixo dele. O estado é persistido. |
| F05-38 | Dentro do bloco de código, `Enter` cria uma nova linha; em uma última linha vazia, sai do bloco. `Tab` insere dois espaços. |
