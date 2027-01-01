# Sticky Notions

Post-its virtuais para Windows 11, com fundo de papel pontilhado e os atalhos de escrita do Notion.
Tudo fica no seu computador: sem conta, sem internet, sem banco de dados e sem Docker.

> O Sticky Notions é um projeto independente. Não é um produto oficial da Notion nem é afiliado a ela.

![Post-its com listas, tarefas, código e cores diferentes](docs/imagens/post-its.png)

## Instalar

Precisa de Windows 11 ou 10 (64 bits). Não é preciso instalar o .NET nem ser administrador.

Abra o **PowerShell** em qualquer pasta, cole as linhas abaixo e tecle `Enter`:

```powershell
$script = "$env:TEMP\instalar-sticky-notions.ps1"
Invoke-WebRequest https://raw.githubusercontent.com/marlonbraga/sticky-notions/main/scripts/instalar.ps1 -OutFile $script -UseBasicParsing
powershell -ExecutionPolicy Bypass -File $script
```

O instalador baixa a versão mais recente, confere o arquivo, abre o Sticky Notions e cria o atalho no menu Iniciar.
**Para atualizar,** rode as mesmas linhas de novo. Suas notas são mantidas.

**Se você usa o Pontilhado 1.0.0,** o nome antigo deste programa, rode as mesmas linhas. O instalador o substitui, e suas notas aparecem na primeira abertura.
Se você usa o executável sem instalar, baixe o novo abaixo e feche o Pontilhado antes de abri-lo.

### Usar sem instalar

Baixe o [StickyNotions.exe](https://github.com/marlonbraga/sticky-notions/releases/latest/download/StickyNotions.exe) e dê dois cliques.

O executável não tem assinatura digital, então o Windows pode mostrar "O Windows protegeu o computador".
Clique em **Mais informações → Executar assim mesmo**.

> Na página de [Releases](https://github.com/marlonbraga/sticky-notions/releases/latest), os arquivos **Source code** contêm só o código-fonte, não o programa.

### Remover

```powershell
$script = "$env:TEMP\desinstalar-sticky-notions.ps1"
Invoke-WebRequest https://raw.githubusercontent.com/marlonbraga/sticky-notions/main/scripts/desinstalar.ps1 -OutFile $script -UseBasicParsing
powershell -ExecutionPolicy Bypass -File $script
```

Suas notas são mantidas. Para apagá-las também, acrescente `-ApagarNotas` ao fim da última linha.

### Instalar a partir do código

Só para quem quer compilar o próprio executável. Requer o [Git](https://git-scm.com/download/win) e o [SDK do .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0).

```powershell
git clone https://github.com/marlonbraga/sticky-notions.git
cd sticky-notions
powershell -ExecutionPolicy Bypass -File .\scripts\publicar.ps1
powershell -ExecutionPolicy Bypass -File .\scripts\instalar.ps1
```

## Usar

- **Mover:** arraste pela faixa superior. **Redimensionar:** arraste as bordas.
- **Menu `⋯`:** novo post-it, cor, tags, manter no topo, gerenciar, esconder e excluir.
- **Formatar com o mouse:** selecione um texto e clique com o botão direito.
- **Ícone na bandeja**, ao lado do relógio: clique duplo abre o gerenciador; o botão direito traz mostrar todos, iniciar com o Windows e sair.

### Atalhos principais

| Digite | Resultado | | Tecle | Resultado |
|---|---|---|---|---|
| `->` espaço | → | | `Ctrl+B` `I` `U` | Negrito, itálico, sublinhado |
| `-` espaço | Lista | | `Ctrl+E` | Código no texto |
| `1.` espaço | Lista numerada | | `Ctrl+Shift+S` / `H` | Tachado / destaque |
| `[]` espaço | Tarefa | | `Ctrl+K` | Link |
| `#` `##` `###` espaço | Títulos | | `Ctrl+Shift+0` a `8` | Tipo do bloco |
| `>` espaço | Lista recolhível | | `Ctrl+Enter` | Marca a tarefa |
| `"` espaço | Citação | | `Tab` / `Shift+Tab` | Recuo |
| ` ``` ` | Bloco de código | | `Ctrl+Shift+↑` / `↓` | Move o bloco |
| `---` | Divisor | | `Ctrl+D` | Duplica o bloco |
| `**a**` `*a*` `` `a` `` `~a~` | Estilos | | `/` | Menu de blocos |

A lista completa está em [F05](.specs/features/F05-escrita-notion/spec.md) e [F06](.specs/features/F06-teclado-e-menu-barra/spec.md).

### Gerenciador

![Gerenciador com busca, filtros e cartões coloridos](docs/imagens/gerenciador.png)

### Onde ficam as notas

Em `%APPDATA%\StickyNotions\notas`, um arquivo JSON por post-it. Para fazer backup, copie essa pasta.
Para usar outra pasta, defina a variável de ambiente `STICKYNOTIONS_DADOS`. A `PONTILHADO_DADOS`, da versão 1.0.0, continua aceita.

## Organização do projeto

```
.specs/
  features/              O que o app faz: um spec.md por funcionalidade, com critérios numerados
  STATE.md               Decisões de arquitetura e os motivos
docs/
  arquitetura.md         Como foi construído e por quê
src/
  StickyNotions.Domain/          Regras puras, sem dependências
    Documents/                     Blocos, texto formatado, numeração
    Editing/                       Comandos de edição, atalhos do Notion, menu "/", desfazer
    Markdown/                      Leitura e escrita de Markdown (copiar e colar)
    Notes/                         Post-it, tag, cor, posição
  StickyNotions.Application/     Casos de uso, filtros e salvamento automático
  StickyNotions.Infrastructure/  Arquivos JSON
  StickyNotions.Desktop/         Interface WPF
    Editor/                        Liga o teclado e a tela às regras do domínio
    Notes/  Manager/               Janela do post-it e gerenciador
    Shell/                         Bandeja, instância única, integração com o Windows
tests/                   Um projeto de testes para cada projeto de src/ e um que confere os critérios de aceite
scripts/                 Publicar, instalar e desinstalar
```

As dependências apontam para dentro: `Desktop → Infrastructure → Application → Domain`.
A decisão central é que as regras de escrita são funções puras no `Domain`; o `RichTextBox` do WPF apenas mostra o resultado.
Os motivos estão em [STATE.md](.specs/STATE.md).

## Desenvolver

```powershell
dotnet build                               # avisos são tratados como erros
dotnet test                                # todos os testes (os da interface exigem Windows)
dotnet run --project src/StickyNotions.Desktop
dotnet format                              # padroniza o estilo
```

No Linux e no macOS a solução compila, e os testes de `Domain`, `Application` e `Infrastructure` rodam com
`dotnet test --project tests/StickyNotions.Domain.Tests`.

**Fluxo de mudança:** ajuste a especificação, escreva o teste citando o critério (`// F05-12`) e só então o código.
Cada push roda formatação, compilação, testes e uma instalação de verdade em Windows ([ci.yml](.github/workflows/ci.yml)).

**Publicar uma versão:** envie uma tag (`git tag v1.0.1` e `git push origin v1.0.1`) ou crie a Release pela página do GitHub.
O GitHub Actions testa, gera o executável e anexa os arquivos.
