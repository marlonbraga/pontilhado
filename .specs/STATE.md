# State

## Decisions

### AD-001
- **Decision**: WPF: faz parte do .NET, é maduro, tem `RichTextBox` e pode ser publicado como um único executável. .NET 10 é a versão LTS.
- **Reason**: O app precisa de janelas sem borda, sempre no topo, e de um editor de texto rico.
- **Trade-off**: Só roda em Windows. O executável é grande porque leva o runtime.
- **Scope**: `StickyNotions.Desktop` e a publicação do app
- **Date**: 2026-12-29
- **Status**: active

### AD-002
- **Decision**: `EditorState` (documento + seleção) é imutável e fica no `Domain`. Todo comando é uma função pura `EditorState → EditorState`. O controle WPF traduz teclas em comandos e desenha o resultado.
- **Reason**: Colocar as regras do Notion em eventos do `RichTextBox` as deixaria presas à interface e difíceis de testar.
- **Trade-off**: As regras são testadas sem abrir janela, em qualquer sistema operacional. Desfazer/refazer é uma pilha de estados. Em troca, o controle precisa converter posições entre os dois mundos, e isso tem testes próprios.
- **Scope**: `StickyNotions.Domain` e o editor em `StickyNotions.Desktop`
- **Date**: 2026-12-29
- **Status**: active

### AD-003
- **Decision**: Lista plana. Os filhos de um bloco são os seguintes com recuo maior.
- **Reason**: Blocos aninhados podem ser uma árvore ou uma lista com nível de recuo.
- **Trade-off**: Dividir, juntar, mover e serializar ficam simples.
- **Scope**: Documento em blocos (`StickyNotions.Domain`)
- **Date**: 2026-12-29
- **Status**: active

### AD-004
- **Decision**: Um arquivo por post-it, com gravação atômica.
- **Reason**: O requisito pede persistência local sem banco de dados.
- **Trade-off**: Um arquivo danificado afeta só um post-it, e é fácil fazer backup. Todos são carregados na memória, o que é adequado a centenas de post-its.
- **Scope**: Persistência (`StickyNotions.Infrastructure`)
- **Date**: 2026-12-29
- **Status**: active

### AD-007
- **Decision**: Dados deixados por uma versão anterior são migrados por cópia: copiar tudo para uma pasta de preparação, conferir byte a byte, renomear a pasta antiga em uma só operação, entregar os arquivos no destino e só então apagar a antiga. O estado da migração é o próprio disco, sem arquivo de controle.
- **Reason**: Uma interrupção em qualquer ponto precisa ser retomada sem perder nem duplicar notas. Renomear a pasta direto não serve quando as duas pastas têm notas.
- **Trade-off**: As notas ocupam espaço em dobro por instantes, e uma pasta antiga em uso por outro programa impede a abertura até ser liberada.
- **Scope**: `Infrastructure` e qualquer mudança futura do lugar ou do formato dos dados
- **Date**: 2026-12-30
- **Status**: active

### AD-008
- **Decision**: O nome técnico é `StickyNotions`, e o nome antigo só existe em arquivos `Legacy*`, nos scripts de instalação e em uma lista de exceções conferida por um teste.
- **Reason**: O nome antigo identifica a pasta, o sinal de instância única, a chave de inicialização e o programa de quem usa a v1.0.0. Espalhado, seria trocado por engano em uma revisão futura e quebraria a migração.
- **Trade-off**: Citar o nome antigo em um arquivo novo exige acrescentá-lo à lista.
- **Scope**: Todo o repositório
- **Date**: 2026-12-30
- **Status**: active

## Testing

> De `docs/agentes/`, `.github/workflows/ci.yml`, `tests/Directory.Build.props` e dos testes existentes. Confirmado por Marlon em 2026-12-30, com o `tasks.md` da F13.

| Code layer | Test type | Depth | Location | Command |
| --- | --- | --- | --- | --- |
| Domain | unidade | cada critério e seus casos de borda | `tests/StickyNotions.Domain.Tests` | `dotnet test --project tests/StickyNotions.Domain.Tests` |
| Application | unidade, com armazenamento falso e relógio controlado | cada critério e as falhas | `tests/StickyNotions.Application.Tests` | `dotnet test --project tests/StickyNotions.Application.Tests` |
| Infrastructure | integração com pasta temporária | leitura, gravação, falha e arquivo inválido | `tests/StickyNotions.Infrastructure.Tests` | `dotnet test --project tests/StickyNotions.Infrastructure.Tests` |
| Desktop | integração com controles e janelas reais | a ação do usuário e o resultado visível | `tests/StickyNotions.Desktop.Tests` | `dotnet test --project tests/StickyNotions.Desktop.Tests` |
| Executável, scripts e instalação | sistema, só no CI | um cenário por critério | `tests/instalacao.ps1` e `.github/workflows/` | check `Compilar e testar` |

O nome do teste ou do passo do CI começa com o ID do critério. A solução inteira: `dotnet test --configuration Release`.
