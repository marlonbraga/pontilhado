# Menu de formatação no botão direito Specification

**Approved**: 2026-12-29 - user: "pode aprovar"

> Migrada da especificação anterior do projeto. Descreve o que já está implementado.

## Problem Statement

Nem toda formatação é lembrada por atalho; o usuário quer formatar com o mouse.

## Out of Scope

| Feature | Reason |
| --- | --- |

O que está fora do escopo do produto inteiro fica em [`.specs/README.md`](../../README.md).

## Must never

Extraído dos critérios que já existiam.

| # | Must never | Criterion |
| --- | --- | --- |
| N1 | O usuário perder a seleção ao abrir o menu | F07-01 |

## External behavior

None - nenhum serviço de terceiro é chamado.

## Assumptions & Open Questions

| Assumption / decision | Chosen default | Rationale | Confirmed? |
| --- | --- | --- | --- |

**Open questions:** none - all resolved or logged above.

## Answers

- Q1 o "Must never" extraído dos critérios está completo?: "must never: está ok" - criteria F07-01

## User Stories

### P1: Menu de formatação no botão direito ⭐ MVP

**User Story**: Como usuário, quero selecionar um texto e formatá-lo com o mouse.

**Acceptance Criteria** - Formatar com o mouse:

1. **F07-01** WHEN o usuário clica com o botão direito sobre texto selecionado THEN o app SHALL abrir um menu compacto ao lado do cursor e manter a seleção.
2. **F07-02** O menu SHALL oferecer negrito, itálico, sublinhado, tachado, código, destaque e link.
3. **F07-03** WHERE um estilo já cobre toda a seleção o menu SHALL mostrá-lo ativado, e clicar de novo SHALL removê-lo.
4. **F07-04** O menu SHALL oferecer recortar, copiar e colar.
5. **F07-05** IF não há seleção THEN o app SHALL levar o cursor ao ponto clicado e mostrar apenas colar e selecionar tudo.
6. **F07-06** WHEN o usuário pressiona `Esc`, clica fora ou aplica uma ação THEN o app SHALL fechar o menu.
7. **F07-07** WHEN o mouse passa sobre uma opção THEN o app SHALL mostrar o nome e o atalho dela.

**Independent Test**: testes que citam os IDs `F07-NN`.
