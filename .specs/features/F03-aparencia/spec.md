# Aparência e cores Specification

**Approved**: 2026-12-29 - user: "pode aprovar"

> Migrada da especificação anterior do projeto. Descreve o que já está implementado.

## Problem Statement

O usuário quer um visual de papel pontilhado, legível, e distinguir post-its por cor.

## Out of Scope

| Feature | Reason |
| --- | --- |

O que está fora do escopo do produto inteiro fica em [`.specs/README.md`](../../README.md).

## Must never

Extraído dos critérios que já existiam.

| # | Must never | Criterion |
| --- | --- | --- |
| N1 | Texto ilegível sobre a cor escolhida | F03-04 |

## External behavior

None - nenhum serviço de terceiro é chamado.

## Assumptions & Open Questions

| Assumption / decision | Chosen default | Rationale | Confirmed? |
| --- | --- | --- | --- |

**Open questions:** none - all resolved or logged above.

## Answers

- Q1 o "Must never" extraído dos critérios está completo?: "must never: está ok" - criteria F03-04

## User Stories

### P1: Aparência e cores ⭐ MVP

**User Story**: Como usuário, quero um visual simples que lembre papel pontilhado e a opção de diferenciar post-its por cor.

**Acceptance Criteria** - Papel e cores:

1. **F03-01** O post-it SHALL ter por padrão fundo branco-creme com pontos discretos em grade regular.
2. **F03-02** O app SHALL oferecer oito cores (Creme, o padrão; Amarelo; Pêssego; Rosa; Lilás; Azul; Verde; Grafite), todas com o pontilhado, conforme a paleta abaixo.
3. **F03-03** WHEN o usuário clica em uma cor no menu THEN o app SHALL aplicá-la na hora e persisti-la.
4. **F03-04** O app SHALL manter contraste de pelo menos 7:1 entre texto e fundo em todas as cores (WCAG AAA).
5. **F03-05** O app SHALL usar no texto a fonte Segoe UI Variable, com Segoe UI como alternativa.
6. **F03-06** WHILE o menu `⋯` está fechado o post-it SHALL mostrar somente o conteúdo e, se houver, as tags no rodapé.

**Independent Test**: testes que citam os IDs `F03-NN`.

## Paleta

| Cor | Fundo | Pontos | Texto |
|---|---|---|---|
| Creme | `#FDFBF3` | `#DDD6C3` | `#37352F` |
| Amarelo | `#FFF4C2` | `#E5D38A` | `#37352F` |
| Pêssego | `#FFE6D3` | `#E8C2A4` | `#37352F` |
| Rosa | `#FCE1E8` | `#E3B7C3` | `#37352F` |
| Lilás | `#ECE4F8` | `#CBBCE2` | `#37352F` |
| Azul | `#DFEDF9` | `#B2CBE1` | `#37352F` |
| Verde | `#E2F1E0` | `#B5D1B1` | `#37352F` |
| Grafite | `#2F3134` | `#4A4D52` | `#ECEBE8` |
