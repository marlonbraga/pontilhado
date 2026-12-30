# Escrita no estilo Notion Specification

**Approved**: 2026-12-29 - user: "pode aprovar"

> Migrada da especificação anterior do projeto. Descreve o que já está implementado.

## Problem Statement

Quem usa o Notion espera que os mesmos hábitos de digitação funcionem no post-it.

## Out of Scope

| Feature | Reason |
| --- | --- |
| Menções com `@` | Excluídas no pedido |
| Links entre páginas (`[[`), equações, imagens, tabelas, bancos de dados e comentários | Fora do escopo do produto |
| Cores de texto por comando (`/vermelho`) | Só o destaque de `Ctrl+Shift+H` |

O que está fora do escopo do produto inteiro fica em [`.specs/README.md`](../../README.md).

## Must never

Extraído dos critérios que já existiam.

| # | Must never | Criterion |
| --- | --- | --- |
| N1 | Perder o que o usuário digitou por causa de uma conversão | F05-18, F05-27 |

## External behavior

None - nenhum serviço de terceiro é chamado.

## Assumptions & Open Questions

| Assumption / decision | Chosen default | Rationale | Confirmed? |
| --- | --- | --- | --- |

**Open questions:** none - all resolved or logged above.

## Answers

- Q1 o "Must never" extraído dos critérios está completo?: "must never: está ok" - criteria F05-18, F05-27

## User Stories

### P1: Escrita no estilo Notion ⭐ MVP

**User Story**: Como usuário do Notion, quero que meus hábitos de digitação funcionem aqui sem adaptação.

**Acceptance Criteria** - Símbolos (convertem ao digitar espaço):

1. **F05-01** WHEN o usuário digita `->` + espaço THEN o app SHALL substituir por `→`.
2. **F05-02** WHEN o usuário digita `<-` + espaço THEN o app SHALL substituir por `←`.
3. **F05-03** WHEN o usuário digita `<->` + espaço THEN o app SHALL substituir por `↔`.
4. **F05-04** WHEN o usuário digita `=>` + espaço THEN o app SHALL substituir por `⇒`.
5. **F05-05** WHEN o usuário digita `>=`, `<=`, `!=` + espaço THEN o app SHALL substituir por `≥`, `≤`, `≠`.
6. **F05-06** WHEN o usuário digita `--` + espaço THEN o app SHALL substituir por `—`.
7. **F05-07** WHEN uma conversão de símbolo acontece, em qualquer posição da linha, THEN o app SHALL manter o espaço digitado depois do símbolo.

**Acceptance Criteria** - Blocos (no início da linha):

8. **F05-10** WHEN o usuário digita no início da linha `-`, `*` ou `+` + espaço THEN o app SHALL criar: lista com marcador.
9. **F05-11** WHEN o usuário digita no início da linha `1.` (ou outro número), `a.` ou `i.` + espaço THEN o app SHALL criar: lista numerada.
10. **F05-12** WHEN o usuário digita no início da linha `[]` ou `[ ]` + espaço; `[x]` + espaço THEN o app SHALL criar: tarefa; tarefa concluída.
11. **F05-13** WHEN o usuário digita no início da linha `#`, `##`, `###` + espaço THEN o app SHALL criar: título 1, 2, 3.
12. **F05-14** WHEN o usuário digita no início da linha `>` + espaço THEN o app SHALL criar: lista recolhível (toggle).
13. **F05-15** WHEN o usuário digita no início da linha `"` + espaço THEN o app SHALL criar: citação.
14. **F05-16** WHEN o usuário digita no início da linha ` ``` ` THEN o app SHALL criar: bloco de código.
15. **F05-17** WHEN o usuário digita no início da linha `---` THEN o app SHALL criar: divisor.
16. **F05-18** WHEN uma linha é convertida em bloco THEN o app SHALL preservar o texto que já existia depois do cursor.

**Acceptance Criteria** - Estilos dentro do texto:

17. **F05-20** WHEN o usuário digita `**texto**` THEN o app SHALL aplicar: **negrito**.
18. **F05-21** WHEN o usuário digita `*texto*` ou `_texto_` THEN o app SHALL aplicar: *itálico*.
19. **F05-22** WHEN o usuário digita `` `texto` `` THEN o app SHALL aplicar: `código`.
20. **F05-23** WHEN o usuário digita `~texto~` ou `~~texto~~` THEN o app SHALL aplicar: ~~tachado~~.
21. **F05-24** WHEN um estilo é aplicado por marcadores THEN o app SHALL removê-los, e o que for digitado em seguida SHALL não herdar o estilo.
22. **F05-25** IF os marcadores estão vazios, têm espaço colado por dentro (`* texto *`) ou `_` está no meio de palavra (`nome_do_arquivo_x`) THEN o app SHALL não converter.
23. **F05-26** WHILE o cursor está em bloco de código ou em código no texto o app SHALL não converter nada.
24. **F05-27** WHEN o usuário pressiona `Ctrl+Z` logo após uma conversão THEN o app SHALL desfazer só a conversão e devolver os caracteres digitados.

**Acceptance Criteria** - Comportamento dos blocos:

25. **F05-30** WHEN o usuário pressiona `Enter` THEN o app SHALL dividir o bloco; listas e tarefas SHALL continuar no bloco seguinte (a nova tarefa desmarcada) e depois de título ou citação SHALL vir texto comum.
26. **F05-39** WHEN o usuário pressiona `Enter` em um toggle THEN o app SHALL criar um item dentro dele, se aberto, ou outro toggle abaixo, se recolhido.
27. **F05-31** WHEN o usuário pressiona `Enter` em item vazio de lista THEN o app SHALL reduzir um nível de recuo; no nível zero, SHALL transformá-lo em texto.
28. **F05-32** WHEN o usuário pressiona `Shift+Enter` THEN o app SHALL quebrar a linha dentro do mesmo bloco.
29. **F05-33** WHEN o usuário pressiona `Backspace` no início de um bloco formatado THEN o app SHALL transformá-lo em texto; em texto recuado SHALL reduzir o recuo; em texto no nível zero SHALL juntá-lo ao anterior.
30. **F05-34** WHEN o usuário pressiona `Tab` ou `Shift+Tab` THEN o app SHALL aumentar ou reduzir o recuo, levando os sub-itens; um item SHALL ficar no máximo um nível abaixo do anterior.
31. **F05-35** O app SHALL recalcular a numeração automaticamente, variando por nível: `1.`, `a.`, `i.`.
32. **F05-36** WHEN o usuário clica na caixa de uma tarefa THEN o app SHALL marcá-la ou desmarcá-la; tarefas concluídas SHALL ficar riscadas e esmaecidas.
33. **F05-37** WHEN o usuário clica na seta de um toggle THEN o app SHALL recolher ou expandir os itens recuados abaixo dele e persistir o estado.
34. **F05-38** WHILE o cursor está em bloco de código, WHEN o usuário pressiona `Enter` THEN o app SHALL criar nova linha, ou sair do bloco em uma última linha vazia; `Tab` SHALL inserir dois espaços.

**Independent Test**: testes que citam os IDs `F05-NN`.

## Sources

- Comportamento conhecido do Notion no Windows. A página oficial (<https://www.notion.com/help/keyboard-shortcuts>) não pôde ser consultada na escrita original. Ao notar diferença, corrija aqui primeiro.
