# Arquitetura

## Visão geral

```
┌─────────────────────────────────────────────────────┐
│ StickyNotions.Desktop          (WPF, Windows)       │  janelas, editor, bandeja
└───────┬─────────────────────────────┬───────────────┘
        │                             │ composição
        ▼                             ▼
┌──────────────────────────┐  ┌──────────────────────────────┐
│ StickyNotions.Application│◄─┤ StickyNotions.Infrastructure │  arquivos JSON
└───────┬──────────────────┘  └───────┬──────────────────────┘
        ▼                             │
┌─────────────────────────────────────▼───────────────┐
│ StickyNotions.Domain        (sem dependências)      │  Note, blocos, regras do Notion
└─────────────────────────────────────────────────────┘
```

As dependências apontam sempre para dentro. Testes de arquitetura quebram o build se isso mudar.

| Projeto | Responsabilidade |
|---|---|
| `Domain` | Entidade `Note`, documento em blocos, comandos de edição e regras de digitação. Puro: sem disco, relógio ou interface. |
| `Application` | Casos de uso (`NoteBoard`), filtros, salvamento automático e as interfaces de que precisa (`INoteStore`). |
| `Infrastructure` | Implementa `INoteStore` com arquivos JSON. |
| `Desktop` | Interface WPF em MVVM e integração com o Windows. |

## Decisões

As decisões de arquitetura ficam em [`.specs/STATE.md`](../.specs/STATE.md), no formato da skill `tlc-spec-driven`:

- AD-001: WPF em .NET 10
- AD-002: O modelo é a fonte da verdade do editor, não o `RichTextBox`
- AD-003: Lista plana de blocos com recuo
- AD-004: Um arquivo JSON por post-it
- AD-005: Todo critério tem verificação declarada
- AD-006: App completo testado só no CI
