# Tags Specification

**Approved**: 2026-12-29 - user: "pode aprovar"

> Migrada da especificação anterior do projeto. Descreve o que já está implementado.

## Problem Statement

Com vários post-its, o usuário precisa agrupá-los e encontrá-los.

## Out of Scope

| Feature | Reason |
| --- | --- |

O que está fora do escopo do produto inteiro fica em [`.specs/README.md`](../../README.md).

## Must never

Extraído dos critérios que já existiam.

| # | Must never | Criterion |
| --- | --- | --- |
| N1 | A mesma tag aparecer duplicada no post-it | F04-04 |

## External behavior

None - nenhum serviço de terceiro é chamado.

## Assumptions & Open Questions

| Assumption / decision | Chosen default | Rationale | Confirmed? |
| --- | --- | --- | --- |

**Open questions:** none - all resolved or logged above.

## Answers

- Q1 o "Must never" extraído dos critérios está completo?: "must never: está ok" - criteria F04-04

## User Stories

### P1: Tags ⭐ MVP

**User Story**: Como usuário, quero marcar post-its com tags para agrupá-los e encontrá-los.

**Acceptance Criteria** - Marcar com tags:

1. **F04-01** WHEN o usuário digita um nome em `⋯` → Tags e pressiona `Enter` THEN o app SHALL adicionar a tag.
2. **F04-02** WHEN o usuário clica no `×` de uma tag THEN o app SHALL removê-la.
3. **F04-03** WHEN uma tag é adicionada THEN o app SHALL descartar espaços nas pontas e um `#` inicial e reduzir espaços internos repetidos a um só.
4. **F04-04** IF o usuário adiciona uma tag que já existe com outra caixa ("casa" onde há "Casa") THEN o app SHALL não mudar nada.
5. **F04-05** IF o nome é vazio THEN o app SHALL ignorá-lo; IF passa de 30 caracteres THEN o app SHALL cortar o excedente.
6. **F04-06** WHERE o post-it tem tags o app SHALL mostrá-las no rodapé como `#tag`; sem tags, SHALL não haver rodapé.
7. **F04-07** O gerenciador SHALL filtrar por tag (ver F08) e permitir adicionar e remover tags.

**Independent Test**: testes que citam os IDs `F04-NN`.
