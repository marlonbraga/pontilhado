# Atalhos de teclado e menu `/` Specification

**Approved**: 2026-12-29 - user: "pode aprovar"

> Migrada da especificação anterior do projeto. Descreve o que já está implementado.

## Problem Statement

Quem usa o Notion quer formatar pelo teclado, com os mesmos atalhos.

## Out of Scope

| Feature | Reason |
| --- | --- |

O que está fora do escopo do produto inteiro fica em [`.specs/README.md`](../../README.md).

## Must never

Extraído dos critérios que já existiam.

| # | Must never | Criterion |
| --- | --- | --- |
| N1 | Um link em um post-it abrir programa ou arquivo local | F06-08 |

## External behavior

None - nenhum serviço de terceiro é chamado.

## Assumptions & Open Questions

| Assumption / decision | Chosen default | Rationale | Confirmed? |
| --- | --- | --- | --- |

**Open questions:** none - all resolved or logged above.

## Answers

- Q1 o "Must never" extraído dos critérios está completo?: "must never: está ok" - criteria F06-08

## User Stories

### P1: Atalhos de teclado e menu `/` ⭐ MVP

**User Story**: Como usuário do Notion, quero formatar sem tirar as mãos do teclado.

**Acceptance Criteria** - Estilos:

1. **F06-01** WHEN o usuário pressiona `Ctrl+B`, `Ctrl+I` ou `Ctrl+U` THEN o app SHALL aplicar negrito, itálico ou sublinhado.
2. **F06-02** WHEN o usuário pressiona `Ctrl+Shift+S` THEN o app SHALL aplicar tachado.
3. **F06-03** WHEN o usuário pressiona `Ctrl+E` THEN o app SHALL aplicar código no texto.
4. **F06-04** WHEN o usuário pressiona `Ctrl+Shift+H` THEN o app SHALL aplicar destaque.
5. **F06-05** WHEN o usuário pressiona `Ctrl+K` com texto selecionado THEN o app SHALL permitir adicionar, trocar ou remover o link.
6. **F06-06** WHEN um atalho de estilo é usado THEN o app SHALL alternar o estilo da seleção (remover se todo o trecho já o tem) ou, sem seleção, valer para o que for digitado a seguir.
7. **F06-07** WHEN o usuário cola um endereço `http(s)` sobre texto selecionado THEN o app SHALL criar um link.
8. **F06-08** WHEN o usuário usa `Ctrl+clique` em um link THEN o app SHALL abrir somente `http`, `https` e `mailto`, ignorando outros esquemas.

**Acceptance Criteria** - Tipos de bloco:

9. **F06-10** WHEN o usuário pressiona `Ctrl+Shift+0` THEN o app SHALL mudar o bloco para: texto.
10. **F06-11** WHEN o usuário pressiona `Ctrl+Shift+1, 2 ou 3` THEN o app SHALL mudar o bloco para: título 1, 2 ou 3.
11. **F06-12** WHEN o usuário pressiona `Ctrl+Shift+4` THEN o app SHALL mudar o bloco para: tarefa.
12. **F06-13** WHEN o usuário pressiona `Ctrl+Shift+5` THEN o app SHALL mudar o bloco para: lista com marcador.
13. **F06-14** WHEN o usuário pressiona `Ctrl+Shift+6` THEN o app SHALL mudar o bloco para: lista numerada.
14. **F06-15** WHEN o usuário pressiona `Ctrl+Shift+7` THEN o app SHALL mudar o bloco para: toggle.
15. **F06-16** WHEN o usuário pressiona `Ctrl+Shift+8` THEN o app SHALL mudar o bloco para: bloco de código.
16. **F06-17** O app SHALL aceitar também `Ctrl+Alt+número` (alternativa quando o Windows reserva `Ctrl+Shift+0`), e `AltGr+número` SHALL continuar digitando `¹`, `²` e `³`.

**Acceptance Criteria** - Edição:

17. **F06-20** WHEN o usuário pressiona `Ctrl+Enter` THEN o app SHALL marcar ou desmarcar a tarefa, ou recolher ou expandir o toggle.
18. **F06-21** WHEN o usuário pressiona `Ctrl+D` THEN o app SHALL duplicar o bloco.
19. **F06-22** WHEN o usuário pressiona `Ctrl+Shift+↑` ou `Ctrl+Shift+↓` THEN o app SHALL mover o bloco, com seus sub-itens.
20. **F06-23** WHEN o usuário pressiona `Ctrl+Z`, `Ctrl+Y` ou `Ctrl+Shift+Z` THEN o app SHALL desfazer (`Ctrl+Z`) ou refazer, inclusive formatação.
21. **F06-24** WHEN o usuário pressiona `Ctrl+A` THEN o app SHALL selecionar o bloco e, de novo, todo o post-it.
22. **F06-25** WHEN o usuário pressiona `Ctrl+C`, `Ctrl+X` ou `Ctrl+V` THEN o app SHALL preservar a formatação entre post-its, copiar como Markdown para outros programas e interpretar o Markdown do texto colado.
23. **F06-26** WHEN o usuário pressiona `Ctrl+Shift+V` THEN o app SHALL colar sem interpretar formatação.

**Acceptance Criteria** - Menu `/`:

24. **F06-30** WHEN o usuário digita `/` no início do bloco ou depois de um espaço THEN o app SHALL abrir a lista de blocos.
25. **F06-31** WHEN o usuário continua digitando THEN o app SHALL filtrar por nomes em português e inglês, sem diferenciar acentos (`/titulo`, `/h1`, `/todo`, `/tarefa`).
26. **F06-32** WHILE a lista está aberta o app SHALL navegar com `↑` e `↓`, aplicar com `Enter`, `Tab` ou clique e fechar com `Esc`, mantendo o texto.
27. **F06-33** WHEN um item é aplicado THEN o app SHALL remover o `/comando` digitado e transformar o bloco atual.
28. **F06-34** IF não há resultados THEN o app SHALL fechar o menu e manter o texto.

**Independent Test**: testes que citam os IDs `F06-NN`. Falta conferir em um Windows 11 real: `Ctrl+Shift+0`; copiar e colar com outros programas.
