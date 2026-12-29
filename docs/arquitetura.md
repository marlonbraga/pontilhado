# Arquitetura

## Visão geral

```
┌──────────────────────────────────────────────┐
│ Pontilhado.Desktop          (WPF, Windows)   │  janelas, editor, bandeja
└───────┬──────────────────────────┬───────────┘
        │                          │ composição
        ▼                          ▼
┌───────────────────────┐  ┌───────────────────────────┐
│ Pontilhado.Application│◄─┤ Pontilhado.Infrastructure │  arquivos JSON
└───────┬───────────────┘  └───────────┬───────────────┘
        ▼                              │
┌──────────────────────────────────────▼───────┐
│ Pontilhado.Domain        (sem dependências)  │  Note, blocos, regras do Notion
└──────────────────────────────────────────────┘
```

As dependências apontam sempre para dentro. Testes de arquitetura quebram o build se isso mudar.

| Projeto | Responsabilidade |
|---|---|
| `Domain` | Entidade `Note`, documento em blocos, comandos de edição e regras de digitação. Puro: sem disco, relógio ou interface. |
| `Application` | Casos de uso (`NoteBoard`), filtros, salvamento automático e as interfaces de que precisa (`INoteStore`). |
| `Infrastructure` | Implementa `INoteStore` com arquivos JSON. |
| `Desktop` | Interface WPF em MVVM e integração com o Windows. |

## Decisões

### 1. WPF em .NET 10
**Contexto.** O app precisa de janelas sem borda, sempre no topo, e de um editor de texto rico.
**Decisão.** WPF: faz parte do .NET, é maduro, tem `RichTextBox` e pode ser publicado como um único executável. .NET 10 é a versão LTS.
**Consequência.** Só roda em Windows. O executável é grande porque leva o runtime.

### 2. O modelo é a fonte da verdade do editor, não o `RichTextBox`
**Contexto.** Colocar as regras do Notion em eventos do `RichTextBox` as deixaria presas à interface e difíceis de testar.
**Decisão.** `EditorState` (documento + seleção) é imutável e fica no `Domain`. Todo comando é uma função pura `EditorState → EditorState`.
O controle WPF traduz teclas em comandos e desenha o resultado.
**Consequência.** As regras são testadas sem abrir janela, em qualquer sistema operacional. Desfazer/refazer é uma pilha de estados.
Em troca, o controle precisa converter posições entre os dois mundos, e isso tem testes próprios.

### 3. Lista plana de blocos com recuo
**Contexto.** Blocos aninhados podem ser uma árvore ou uma lista com nível de recuo.
**Decisão.** Lista plana. Os filhos de um bloco são os seguintes com recuo maior.
**Consequência.** Dividir, juntar, mover e serializar ficam simples.

### 4. Um arquivo JSON por post-it
**Contexto.** O requisito pede persistência local sem banco de dados.
**Decisão.** Um arquivo por post-it, com gravação atômica.
**Consequência.** Um arquivo danificado afeta só um post-it, e é fácil fazer backup. Todos são carregados na memória, o que é adequado a centenas de post-its.
