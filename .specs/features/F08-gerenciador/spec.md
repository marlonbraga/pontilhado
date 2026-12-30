# Gerenciador de post-its Specification

**Approved**: 2026-12-29 - user: "pode aprovar"

> Migrada da especificação anterior do projeto. Descreve o que já está implementado.

## Problem Statement

Post-its escondidos ou espalhados precisam ser vistos e encontrados em um só lugar.

## Out of Scope

| Feature | Reason |
| --- | --- |

O que está fora do escopo do produto inteiro fica em [`.specs/README.md`](../../README.md).

## Must never

Extraído dos critérios que já existiam.

| # | Must never | Criterion |
| --- | --- | --- |
| N1 | Excluir um post-it com conteúdo sem confirmação | F08-06 |

## External behavior

None - nenhum serviço de terceiro é chamado.

## Assumptions & Open Questions

| Assumption / decision | Chosen default | Rationale | Confirmed? |
| --- | --- | --- | --- |

**Open questions:** none - all resolved or logged above.

## Answers

- Q1 o "Must never" extraído dos critérios está completo?: "must never: está ok" - criteria F08-06

## User Stories

### P1: Gerenciador de post-its ⭐ MVP

**User Story**: Como usuário, quero ver todos os meus post-its em um só lugar, inclusive os escondidos.

**Acceptance Criteria** - Ver e encontrar post-its:

1. **F08-01** O gerenciador SHALL listar todos os post-its em cartões com cor, prévia do texto, tags e data da última edição, do mais recente para o mais antigo.
2. **F08-02** WHERE o post-it está escondido o gerenciador SHALL mostrá-lo esmaecido e identificado como "Escondido".
3. **F08-03** WHEN o usuário digita na busca THEN o app SHALL filtrar por conteúdo e tag, sem diferenciar maiúsculas nem acentos.
4. **F08-04** O gerenciador SHALL filtrar por situação (Todos, Visíveis, Escondidos) e por tag, somando os filtros.
5. **F08-05** WHEN o usuário clica em um cartão THEN o app SHALL mostrar o post-it e trazê-lo para a frente.
6. **F08-06** O cartão SHALL ter um menu `⋯` com mostrar/esconder, cor, tags e excluir (com a confirmação de F01-07).
7. **F08-07** O gerenciador SHALL permitir criar post-it, mostrar todos e esconder todos.
8. **F08-08** WHEN um post-it muda THEN o gerenciador SHALL refletir a mudança sem precisar ser reaberto.
9. **F08-09** IF não há post-its ou nada é encontrado THEN o gerenciador SHALL mostrar a mensagem própria: "nenhum post-it ainda" ou "nada encontrado".
10. **F08-10** WHEN o gerenciador é fechado THEN o app SHALL continuar aberto.
11. **F08-11** WHILE o gerenciador está em uso ele SHALL ficar acima dos post-its marcados com "Manter no topo".

**Independent Test**: testes que citam os IDs `F08-NN`.
