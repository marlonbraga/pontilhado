# Instalação e distribuição Specification

**Approved**: 2026-12-29 - user: "pode aprovar"

> Migrada da especificação anterior do projeto. Descreve o que já está implementado.

## Problem Statement

Instalar não pode exigir .NET, Docker ou permissão de administrador.

## Out of Scope

| Feature | Reason |
| --- | --- |

O que está fora do escopo do produto inteiro fica em [`.specs/README.md`](../../README.md).

## Must never

Extraído dos critérios que já existiam.

| # | Must never | Criterion |
| --- | --- | --- |
| N1 | Apagar as notas do usuário ao atualizar ou desinstalar | F11-03 |
| N2 | Instalar um download que não confere com o SHA-256 | F11-06 |

## External behavior

| Behavior relied on | Verified by | Evidence |
| --- | --- | --- |
| A última Release do GitHub entrega o executável e o SHA-256 que o instalador baixa | test | Passo "Testar instalação com download, como no README" em `.github/workflows/ci.yml` |

## Assumptions & Open Questions

| Assumption / decision | Chosen default | Rationale | Confirmed? |
| --- | --- | --- | --- |

**Open questions:** none - all resolved or logged above.

## Answers

- Q1 o "Must never" extraído dos critérios está completo?: "must never: está ok" - criteria F11-03, F11-06

## User Stories

### P1: Instalação e distribuição ⭐ MVP

**User Story**: Como usuário, quero instalar sem precisar de .NET, Docker ou permissão de administrador.

**Acceptance Criteria** - Instalar, atualizar e remover:

1. **F11-01** O app SHALL ser distribuído como um único `StickyNotions.exe` (x64) que contém o runtime do .NET.
2. **F11-02** WHEN o usuário roda `scripts/instalar.ps1` THEN o script SHALL instalar em `%LOCALAPPDATA%\Programs\StickyNotions` e criar um atalho no menu Iniciar.
3. **F11-06** IF não há um executável por perto THEN o instalador SHALL baixar a versão mais recente e conferir o SHA-256 antes de instalar.
4. **F11-03** WHEN o usuário roda `scripts/desinstalar.ps1` THEN o script SHALL remover o programa, o atalho e a inicialização automática, e SHALL apagar as notas somente com o parâmetro `-ApagarNotas`.
5. **F11-04** WHEN uma tag `v*` é criada no GitHub THEN o workflow SHALL gerar uma Release com o executável, os scripts e o hash SHA-256.
6. **F11-05** WHEN há push na `main` ou pull request THEN o CI SHALL compilar a solução sem avisos e rodar os testes em Windows.

**Independent Test**: testes que citam os IDs `F11-NN`. Falta conferir em um Windows 11 real: Aviso do SmartScreen.
