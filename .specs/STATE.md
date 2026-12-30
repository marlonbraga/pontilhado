# State

## Decisions

### AD-001
- **Decision**: WPF: faz parte do .NET, é maduro, tem `RichTextBox` e pode ser publicado como um único executável. .NET 10 é a versão LTS.
- **Reason**: O app precisa de janelas sem borda, sempre no topo, e de um editor de texto rico.
- **Trade-off**: Só roda em Windows. O executável é grande porque leva o runtime.
- **Scope**: `Pontilhado.Desktop` e a publicação do app
- **Date**: 2026-12-29
- **Status**: active

### AD-002
- **Decision**: `EditorState` (documento + seleção) é imutável e fica no `Domain`. Todo comando é uma função pura `EditorState → EditorState`. O controle WPF traduz teclas em comandos e desenha o resultado.
- **Reason**: Colocar as regras do Notion em eventos do `RichTextBox` as deixaria presas à interface e difíceis de testar.
- **Trade-off**: As regras são testadas sem abrir janela, em qualquer sistema operacional. Desfazer/refazer é uma pilha de estados. Em troca, o controle precisa converter posições entre os dois mundos, e isso tem testes próprios.
- **Scope**: `Pontilhado.Domain` e o editor em `Pontilhado.Desktop`
- **Date**: 2026-12-29
- **Status**: active

### AD-003
- **Decision**: Lista plana. Os filhos de um bloco são os seguintes com recuo maior.
- **Reason**: Blocos aninhados podem ser uma árvore ou uma lista com nível de recuo.
- **Trade-off**: Dividir, juntar, mover e serializar ficam simples.
- **Scope**: Documento em blocos (`Pontilhado.Domain`)
- **Date**: 2026-12-29
- **Status**: active

### AD-004
- **Decision**: Um arquivo por post-it, com gravação atômica.
- **Reason**: O requisito pede persistência local sem banco de dados.
- **Trade-off**: Um arquivo danificado afeta só um post-it, e é fácil fazer backup. Todos são carregados na memória, o que é adequado a centenas de post-its.
- **Scope**: Persistência (`Pontilhado.Infrastructure`)
- **Date**: 2026-12-29
- **Status**: active
