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

### AD-005
- **Decision**: Todo critério de aceite tem verificação declarada: o ID no nome de um teste ou de um passo do CI, ou uma linha em `.specs/VERIFICACAO.md` (manual, com motivo; bloqueado, com card). `Pontilhado.Traceability.Tests` faz o CI falhar quando isso não acontece.
- **Reason**: 42 dos 132 critérios não eram citados e nada impedia que surgissem outros. O nome do teste aparece no resultado, ao contrário de um comentário.
- **Trade-off**: Nomes de teste mais longos e uma tabela a manter. O teste de um critério bloqueado continua rodando e deve falhar (`KnownDefect`), em vez de ser ignorado.
- **Scope**: Todas as especificações, testes e workflows
- **Date**: 2026-12-30
- **Status**: active

### AD-006
- **Decision**: A integração com o Windows é testada por peças em qualquer máquina; o aplicativo completo só é testado no CI.
- **Reason**: O nome da instância única e a chave de início automático são por usuário. Na máquina de quem desenvolve, um teste do app completo mexeria no Pontilhado em uso.
- **Trade-off**: Uma falha do app completo só aparece depois do push. Algumas classes recebem de fora o que antes era fixo.
- **Scope**: `Pontilhado.Desktop`, `tests/` e `.github/workflows/`
- **Date**: 2026-12-30
- **Status**: active

## Testing

> De `docs/agentes/`, `.github/workflows/ci.yml`, `tests/Directory.Build.props` e dos testes existentes. Confirmado por Marlon em 2026-12-30, com o `tasks.md` da F12.

| Code layer | Test type | Depth | Location | Command |
| --- | --- | --- | --- | --- |
| Domain | unidade | cada critério e seus casos de borda | `tests/Pontilhado.Domain.Tests` | `dotnet test --project tests/Pontilhado.Domain.Tests` |
| Application | unidade, com armazenamento falso e relógio controlado | cada critério e as falhas | `tests/Pontilhado.Application.Tests` | `dotnet test --project tests/Pontilhado.Application.Tests` |
| Infrastructure | integração com pasta temporária | leitura, gravação, falha e arquivo inválido | `tests/Pontilhado.Infrastructure.Tests` | `dotnet test --project tests/Pontilhado.Infrastructure.Tests` |
| Desktop | integração com controles e janelas reais | a ação do usuário e o resultado visível | `tests/Pontilhado.Desktop.Tests` | `dotnet test --project tests/Pontilhado.Desktop.Tests` |
| Executável, scripts e instalação | sistema, só no CI | um cenário por critério | `tests/app-completo.ps1` e `.github/workflows/` | check `Compilar e testar` |

O nome do teste começa com o ID do critério (AD-005). A solução inteira: `dotnet test --configuration Release`.
