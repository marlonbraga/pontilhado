# Persistência local Specification

**Approved**: 2026-12-29 - user: "pode aprovar"

> Migrada da especificação anterior do projeto. Descreve o que já está implementado.

## Problem Statement

O conteúdo não pode se perder e não pode sair do computador do usuário.

## Out of Scope

| Feature | Reason |
| --- | --- |
| Sincronização em nuvem e colaboração | O app é local |

O que está fora do escopo do produto inteiro fica em [`.specs/README.md`](../../README.md).

## Must never

Extraído dos critérios que já existiam.

| # | Must never | Criterion |
| --- | --- | --- |
| N1 | Perder conteúdo escrito | F09-03, F09-04 |
| N2 | Sobrescrever um arquivo que o app não entende | F09-05, F09-07 |
| N3 | O conteúdo sair do computador | F09-09 |

## External behavior

None - nenhum serviço de terceiro é chamado.

## Assumptions & Open Questions

| Assumption / decision | Chosen default | Rationale | Confirmed? |
| --- | --- | --- | --- |

**Open questions:** none - all resolved or logged above.

## Answers

- Q1 o "Must never" extraído dos critérios está completo?: "must never: está ok" - criteria F09-03, F09-04, F09-05, F09-07, F09-09

## User Stories

### P1: Persistência local ⭐ MVP

**User Story**: Como usuário, quero que nada do que escrevi se perca e que tudo fique no meu computador.

**Acceptance Criteria** - Guardar com segurança:

1. **F09-01** O app SHALL guardar cada post-it em um arquivo JSON legível em `%APPDATA%\StickyNotions\notas\<id>.json`, sem banco de dados.
2. **F09-02** WHEN há uma alteração THEN o app SHALL salvá-la meio segundo depois da última mudança e, em digitação contínua, no máximo a cada cinco segundos.
3. **F09-03** WHEN o app é encerrado ou o Windows encerra a sessão THEN o app SHALL salvar o que estiver pendente antes do fim.
4. **F09-04** O app SHALL gravar de forma atômica (arquivo temporário e depois substituição), para que uma queda de energia não deixe um post-it pela metade.
5. **F09-05** IF um arquivo está corrompido THEN o app SHALL abrir mesmo assim, renomeá-lo para `.corrompido` e carregar os demais.
6. **F09-06** IF a gravação falha (disco cheio, sem permissão) THEN o app SHALL avisar o usuário e tentar de novo.
7. **F09-07** O app SHALL registrar no arquivo a versão do formato; IF o arquivo é de versão mais nova THEN o app SHALL ignorá-lo e preservá-lo intacto.
8. **F09-08** WHERE a variável de ambiente `STICKYNOTIONS_DADOS` está definida o app SHALL usar essa pasta de dados.
9. **F09-09** O app SHALL NOT acessar a rede.

**Independent Test**: testes que citam os IDs `F09-NN`. Falta conferir em um Windows 11 real: Desligar o computador logo depois de digitar.
