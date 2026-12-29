# Pontilhado

Post-its virtuais para Windows 11, com fundo de papel pontilhado e os atalhos de escrita do Notion.
Tudo fica no seu computador: sem conta, sem internet, sem banco de dados e sem Docker.

![Post-its com listas, tarefas, código e cores diferentes](docs/imagens/post-its.png)

## Instalar

Precisa de Windows 11 ou 10 (64 bits). Não é preciso instalar o .NET nem ser administrador.

1. Baixe `Pontilhado-<versão>-win-x64.zip` na página de [Releases](../../releases/latest) e extraia.
2. Na pasta extraída, abra o PowerShell e rode:

   ```powershell
   powershell -ExecutionPolicy Bypass -File .\instalar.ps1
   ```

O Pontilhado abre e passa a aparecer no menu Iniciar. Para atualizar, repita os passos com a versão nova.

**Sem instalar:** baixe só o `Pontilhado.exe` e dê dois cliques.

> O executável não tem assinatura digital, então o Windows pode mostrar "O Windows protegeu o computador".
> Clique em **Mais informações → Executar assim mesmo**. Para conferir o arquivo, compare o resultado de
> `Get-FileHash .\Pontilhado.exe` com o `SHA256SUMS.txt` da Release.

**Remover:** `powershell -ExecutionPolicy Bypass -File .\desinstalar.ps1`. Suas notas são mantidas; acrescente `-ApagarNotas` para apagá-las também.

### Instalar a partir do código

Requer o [SDK do .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0).

```powershell
git clone https://github.com/marlonbraga/pontilhado.git
cd pontilhado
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

A lista completa está em [F05](docs/especificacoes/F05-escrita-notion.md) e [F06](docs/especificacoes/F06-teclado-e-menu-barra.md).

### Gerenciador

![Gerenciador com busca, filtros e cartões coloridos](docs/imagens/gerenciador.png)

### Onde ficam as notas

Em `%APPDATA%\Pontilhado\notas`, um arquivo JSON por post-it. Para fazer backup, copie essa pasta.
Para usar outra pasta, defina a variável de ambiente `PONTILHADO_DADOS`.

## Organização do projeto

```
docs/
  especificacoes/     O que o app faz: uma especificação por funcionalidade, com critérios numerados
  arquitetura.md      Como foi construído e por quê
src/
  Pontilhado.Domain/          Regras puras, sem dependências
    Documents/                  Blocos, texto formatado, numeração
    Editing/                    Comandos de edição, atalhos do Notion, menu "/", desfazer
    Markdown/                   Leitura e escrita de Markdown (copiar e colar)
    Notes/                      Post-it, tag, cor, posição
  Pontilhado.Application/     Casos de uso, filtros e salvamento automático
  Pontilhado.Infrastructure/  Arquivos JSON
  Pontilhado.Desktop/         Interface WPF
    Editor/                     Liga o teclado e a tela às regras do domínio
    Notes/  Manager/            Janela do post-it e gerenciador
    Shell/                      Bandeja, instância única, integração com o Windows
tests/                Um projeto de testes para cada projeto de src/
scripts/              Publicar, instalar e desinstalar
```

As dependências apontam para dentro: `Desktop → Infrastructure → Application → Domain`.
A decisão central é que as regras de escrita são funções puras no `Domain`; o `RichTextBox` do WPF apenas mostra o resultado.
Os motivos estão em [arquitetura.md](docs/arquitetura.md).

## Desenvolver

```powershell
dotnet build                               # avisos são tratados como erros
dotnet test                                # todos os testes (os da interface exigem Windows)
dotnet run --project src/Pontilhado.Desktop
dotnet format                              # padroniza o estilo
```

No Linux e no macOS a solução compila, e os testes de `Domain`, `Application` e `Infrastructure` rodam com
`dotnet test --project tests/Pontilhado.Domain.Tests`.

**Fluxo de mudança:** ajuste a especificação, escreva o teste citando o critério (`// F05-12`) e só então o código.
Cada push roda formatação, compilação, testes e uma instalação de verdade em Windows ([ci.yml](.github/workflows/ci.yml)).

**Publicar uma versão:** envie uma tag (`git tag v1.0.1` e `git push origin v1.0.1`) ou crie a Release pela página do GitHub.
O GitHub Actions testa, gera o executável e anexa os arquivos.
