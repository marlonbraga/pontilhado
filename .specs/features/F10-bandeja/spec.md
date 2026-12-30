# Bandeja e instância única Specification

**Approved**: 2026-12-29 - user: "pode aprovar"

> Migrada da especificação anterior do projeto. Descreve o que já está implementado.

## Problem Statement

Sem janela na barra de tarefas, o usuário precisa de um jeito de reabrir os post-its escondidos e de encerrar o app.

## Out of Scope

| Feature | Reason |
| --- | --- |

O que está fora do escopo do produto inteiro fica em [`.specs/README.md`](../../README.md).

## Must never

Extraído dos critérios que já existiam.

| # | Must never | Criterion |
| --- | --- | --- |
| N1 | Perder alterações ao sair | F10-05 |

## External behavior

None - nenhum serviço de terceiro é chamado.

## Assumptions & Open Questions

| Assumption / decision | Chosen default | Rationale | Confirmed? |
| --- | --- | --- | --- |

**Open questions:** none - all resolved or logged above.

## Answers

- Q1 o "Must never" extraído dos critérios está completo?: "must never: está ok" - criteria F10-05

## User Stories

### P1: Bandeja e instância única ⭐ MVP

**User Story**: Como usuário, quero que o aplicativo fique disponível sem ocupar a barra de tarefas.

**Acceptance Criteria** - Ficar disponível na bandeja:

1. **F10-01** WHILE o app está aberto ele SHALL ter um ícone na bandeja, e clique duplo SHALL abrir o gerenciador.
2. **F10-02** O menu do ícone SHALL ter: Novo post-it, Gerenciar post-its, Mostrar todos, Esconder todos, Iniciar com o Windows e Sair.
3. **F10-03** IF o app é aberto de novo pelo mesmo usuário THEN o app SHALL manter uma só instância e mostrar o gerenciador dela.
4. **F10-04** O app SHALL trazer "Iniciar com o Windows" desligado, permitir ligar e desligar só para o usuário atual e não exigir administrador.
5. **F10-05** WHEN o usuário escolhe "Sair" THEN o app SHALL salvar tudo e encerrar, sem mudar a visibilidade dos post-its.
6. **F10-06** IF não há post-it visível ao iniciar manualmente THEN o app SHALL abrir o gerenciador.

**Independent Test**: testes que citam os IDs `F10-NN`. Falta conferir em um Windows 11 real: Menu da bandeja; iniciar com o Windows.
