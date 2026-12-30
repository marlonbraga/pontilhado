# Janela flutuante Specification

**Approved**: 2026-12-29 - user: "pode aprovar"

> Migrada da especificação anterior do projeto. Descreve o que já está implementado.

## Problem Statement

Os post-its precisam flutuar sobre a tela e reaparecer onde o usuário os deixou.

## Out of Scope

| Feature | Reason |
| --- | --- |

O que está fora do escopo do produto inteiro fica em [`.specs/README.md`](../../README.md).

## Must never

Extraído dos critérios que já existiam.

| # | Must never | Criterion |
| --- | --- | --- |
| N1 | O post-it reabrir onde o usuário não consegue vê-lo | F02-07 |

## External behavior

None - nenhum serviço de terceiro é chamado.

## Assumptions & Open Questions

| Assumption / decision | Chosen default | Rationale | Confirmed? |
| --- | --- | --- | --- |

**Open questions:** none - all resolved or logged above.

## Answers

- Q1 o "Must never" extraído dos critérios está completo?: "must never: está ok" - criteria F02-07

## User Stories

### P1: Janela flutuante ⭐ MVP

**User Story**: Como usuário, quero posicionar post-its em qualquer lugar da tela e encontrá-los no mesmo lugar depois.

**Acceptance Criteria** - Posicionar e redimensionar:

1. **F02-01** O post-it SHALL não ter barra de título do Windows e SHALL ser arrastado com o mouse pela faixa superior.
2. **F02-02** O post-it SHALL ter como único botão permanente o de menu (`⋯`), no canto superior direito.
3. **F02-09** WHEN o usuário abre o menu `⋯` THEN o app SHALL oferecer: Novo post-it, Cor, Tags, Manter no topo, Gerenciar post-its, Esconder e Excluir.
4. **F02-03** O post-it SHALL permitir redimensionar por todas as bordas, com tamanho mínimo de 180 × 140 e inicial de 300 × 300.
5. **F02-04** WHILE "Manter no topo" está ligado (padrão) o post-it SHALL ficar acima das outras janelas; a opção SHALL poder ser desligada por post-it.
6. **F02-05** O post-it SHALL não ocupar a barra de tarefas.
7. **F02-06** O app SHALL persistir posição, tamanho e "manter no topo".
8. **F02-07** IF a posição salva fica fora da tela (monitor removido, resolução menor) THEN o app SHALL reabrir o post-it em uma área visível.
9. **F02-08** WHEN o post-it é arrastado para o topo da tela THEN o app SHALL não maximizá-lo.

**Independent Test**: testes que citam os IDs `F02-NN`. Falta conferir em um Windows 11 real: Cantos arredondados; arrastar ao topo não maximiza; monitores com escalas diferentes.
