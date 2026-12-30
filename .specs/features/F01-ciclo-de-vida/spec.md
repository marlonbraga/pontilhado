# Ciclo de vida do post-it Specification

**Approved**: 2026-12-29 - user: "pode aprovar"

> Migrada da especificação anterior do projeto. Descreve o que já está implementado.

## Problem Statement

O usuário precisa anotar rápido, sem passos para salvar e sem risco de perder ou apagar conteúdo sem querer.

## Out of Scope

| Feature | Reason |
| --- | --- |

O que está fora do escopo do produto inteiro fica em [`.specs/README.md`](../../README.md).

## Must never

Extraído dos critérios que já existiam.

| # | Must never | Criterion |
| --- | --- | --- |
| N1 | Apagar conteúdo sem o usuário confirmar | F01-07 |
| N2 | Apagar conteúdo ao fechar a janela | F01-09 |

## External behavior

None - nenhum serviço de terceiro é chamado.

## Assumptions & Open Questions

| Assumption / decision | Chosen default | Rationale | Confirmed? |
| --- | --- | --- | --- |

**Open questions:** none - all resolved or logged above.

## Answers

- Q1 o "Must never" extraído dos critérios está completo?: "must never: está ok" - criteria F01-07, F01-09

## User Stories

### P1: Ciclo de vida do post-it ⭐ MVP

**User Story**: Como usuário, quero criar, escrever, esconder e excluir post-its rapidamente, sem me preocupar em salvar.

**Acceptance Criteria** - Criar, esconder e excluir:

1. **F01-01** WHEN o usuário cria um post-it pelo menu de outro post-it, pelo gerenciador ou pela bandeja THEN o app SHALL abri-lo vazio, visível e com o cursor pronto para digitar.
2. **F01-02** WHEN um post-it é criado a partir de outro THEN o app SHALL usar a mesma cor e posicioná-lo deslocado, sem cobrir totalmente o original.
3. **F01-03** WHEN o app é executado pela primeira vez THEN o app SHALL criar um post-it de boas-vindas que ensina os atalhos principais, e SHALL NOT recriá-lo depois de excluído.
4. **F01-04** O app SHALL permitir editar o conteúdo diretamente no post-it, sem botão "salvar" (ver F09).
5. **F01-05** WHEN o usuário escolhe "Esconder" THEN o app SHALL fechar a janela e manter o post-it guardado, podendo ser reexibido pelo gerenciador ou pela bandeja.
6. **F01-06** WHEN o app é reiniciado THEN o app SHALL manter escondidos os post-its escondidos e reabrir os visíveis onde estavam.
7. **F01-07** IF o usuário escolhe "Excluir" em um post-it com conteúdo THEN o app SHALL exigir um segundo clique em "Confirmar exclusão"; um post-it sem conteúdo SHALL ser excluído direto.
8. **F01-08** WHEN um post-it é excluído THEN o app SHALL remover o arquivo dele, em definitivo.
9. **F01-09** WHEN o usuário pressiona `Alt+F4` em um post-it THEN o app SHALL escondê-lo, sem nunca apagar conteúdo.

**Independent Test**: testes que citam os IDs `F01-NN`.
