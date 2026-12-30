# Rastreabilidade entre critérios e testes Design

**Spec**: `.specs/features/F12-rastreabilidade/spec.md`
**Status**: Approved
**Reviewed**: review.md

## Visão funcional

`dotnet test` passa a incluir um projeto que lê as especificações, os testes, os workflows e a tabela de exceções. Ele responde uma pergunta: cada critério tem uma verificação declarada? Se não tiver, o teste falha, na máquina de quem desenvolve e no CI. O mesmo projeto gera o relatório de F12-08.

A segunda parte do trabalho usa essa verificação: conferir os 132 critérios de F01 a F11, mais os da F13, e deixar cada um automatizado, manual ou bloqueado.

## Atributos de qualidade

| Atributo | Meta |
| --- | --- |
| Confiabilidade | Um arquivo que a verificação não consegue interpretar é erro, nunca "nada a conferir" |
| Rapidez | A verificação só lê texto; não abre janela nem usa rede |
| Diagnóstico | Cada falha mostra o ID, o arquivo e o que fazer; todas aparecem de uma vez |
| Isolamento | Nenhum teste toca as notas, a chave de início automático, o navegador ou a instância aberta de quem o executa |
| Manutenção | Sem dependência nova; as mesmas ferramentas de hoje (xUnit v3 e PowerShell) |

## C4

### Nível 1: contexto

```mermaid
C4Context
  title Rastreabilidade: contexto
  Person(marlon, "Marlon", "Tech lead: aprova especificações e PRs")
  Person(dev, "Desenvolvedor ou agente", "Escreve critérios e testes")
  System(repo, "Repositório Sticky Notions", "Especificações, app, testes e verificação")
  System_Ext(actions, "GitHub Actions", "Roda o check Compilar e testar")
  Rel(dev, repo, "Roda dotnet test")
  Rel(actions, repo, "Compila e testa a cada push e PR")
  Rel(marlon, actions, "Lê o relatório e o resultado")
```

### Nível 2: contêineres

```mermaid
C4Container
  title Rastreabilidade: contêineres
  System_Boundary(repo, "Repositório Sticky Notions") {
    Container(specs, "Especificações", "Markdown", "Critérios FNN-NN")
    Container(marks, "VERIFICACAO.md", "Markdown", "Critérios manuais e bloqueados")
    Container(tests, "Projetos de teste", "xUnit v3", "Citam os IDs no nome do teste")
    Container(flows, "Workflows", "GitHub Actions", "Citam os IDs no nome do passo")
    Container(full, "app-completo.ps1", "PowerShell", "Opera o executável publicado, só no CI")
    Container(trace, "StickyNotions.Traceability.Tests", "xUnit v3", "Cruza critérios e provas")
  }
  Rel(trace, specs, "Lê os critérios")
  Rel(trace, marks, "Lê as exceções")
  Rel(trace, tests, "Lê as citações")
  Rel(trace, flows, "Lê as citações")
  Rel(flows, full, "Executa por cenário")
```

### Nível 3: componentes de `StickyNotions.Traceability.Tests`

```mermaid
C4Component
  title StickyNotions.Traceability.Tests: componentes
  Container_Boundary(trace, "StickyNotions.Traceability.Tests") {
    Component(repo, "Repository", "C#", "Acha a raiz e lê os arquivos")
    Component(spec, "SpecReader", "C# puro", "Texto para critérios")
    Component(cit, "CitationReader", "C# puro", "Texto para citações")
    Component(marks, "MarkReader", "C# puro", "Tabela para marcas")
    Component(matrix, "TraceabilityMatrix", "C# puro", "Classifica e lista problemas")
    Component(report, "Report", "C# puro", "Matriz para Markdown")
    Component(gate, "RepositoryTraceabilityTests", "xUnit", "Aplica tudo ao repositório real")
  }
  Rel(gate, repo, "Usa")
  Rel(gate, spec, "Usa")
  Rel(gate, cit, "Usa")
  Rel(gate, marks, "Usa")
  Rel(gate, matrix, "Usa")
  Rel(gate, report, "Usa")
```

## Ordem em relação à F13

A F13 (renomear para Sticky Notions) é desenvolvida e entra na `main` antes da F12. A branch de Development da F12 parte da `main` já renomeada. Este documento foi escrito com os nomes antigos e atualizado na F13: `Pontilhado.*` vira `StickyNotions.*`, e `PONTILHADO_DADOS` vira `STICKYNOTIONS_DADOS`.

`TestIsolation` define `STICKYNOTIONS_DADOS`, que prevalece sobre a variável antiga (F13-11) e impede a migração das notas reais (F13-13). Testes da migração recebem as duas pastas por parâmetro.

## Architecture Overview

```mermaid
flowchart LR
    S[spec.md de cada feature] --> M[TraceabilityMatrix]
    T[Testes C# e workflows] --> M
    V[.specs/VERIFICACAO.md] --> M
    M --> R[Relatório: saída do teste e resumo do CI]
    M --> P{Há problemas?}
    P -- sim --> F[Teste falha e lista todos]
    P -- não --> O[Teste passa]
```

O relatório é escrito antes da asserção, para existir também quando o teste falha.

## Decisões de Marlon

| # | Pergunta | Resposta |
| --- | --- | --- |
| D1 | Onde registrar "manual" e "bloqueado" | "A": tabela única em `.specs/` |
| D2 | Como um teste cita o critério | "A": ID no nome do teste |
| D3 | Quem verifica | "A": teste em C#, no `dotnet test` |
| D4 | Teste de critério bloqueado | "A": roda e deve falhar |
| D5 | Bandeja, instância única, início e "Sair" | "C": peças em todo lugar, app completo só no CI, com pequenos ajustes no app sem mudar o comportamento |

Decisões do projeto: [AD-005](../../STATE.md) e [AD-006](../../STATE.md).

## Code Reuse Analysis

| Component | Location | How to Use |
| --- | --- | --- |
| `UiThread`, `EditorHost`, `TestBoard`, `FakeShell` | `tests/StickyNotions.Desktop.Tests/` | Base dos testes novos de interface |
| `SingleInstance(string name)` | `src/StickyNotions.Desktop/Shell/SingleInstance.cs` | Já aceita outro nome; testar com um GUID |
| `DataDirectory` | `src/StickyNotions.Infrastructure/DataDirectory.cs` | `STICKYNOTIONS_DADOS` isola a pasta de dados |
| Passos de instalação | `.github/workflows/ci.yml` | Viram as provas de F11, com os IDs no nome |
| `ArchitectureTests` | `tests/StickyNotions.Infrastructure.Tests/ArchitectureTests.cs` | Modelo dos testes de arquitetura novos |

Testes que já provam um critério e só precisam citá-lo são renomeados, não duplicados.

## Components

### SpecReader

- **Purpose**: extrair os critérios de um `spec.md`.
- **Location**: `tests/StickyNotions.Traceability.Tests/SpecReader.cs`
- **Interfaces**: `Read(string path, string text): SpecContent` - critérios (`Id`, `Path`, `Line`) e problemas.
- **Regra**: um critério é um item numerado sob `**Acceptance Criteria**` que começa com `**FNN-NN**`. São problemas: item sem ID, ID repetido em qualquer especificação, ID cujo `FNN` difere da pasta e `spec.md` sem critérios.

### CitationReader

- **Purpose**: extrair as citações que valem como prova.
- **Location**: `tests/StickyNotions.Traceability.Tests/CitationReader.cs`
- **Interfaces**: `ReadTests(path, text)` e `ReadWorkflow(path, text): IReadOnlyList<Citation>` - `Citation(Id, Path, Line, KnownDefectCard?)`.
- **Regra para C#**: a linha começa com `[Fact(` ou `[Theory(` e tem `DisplayName = "..."`; todo `FNN-NN` no nome é uma citação. Intervalos ("F05-01 a F05-06") não são expandidos. Atributo com `Skip`, `SkipWhen`, `SkipUnless` ou `Explicit` não conta.
- **O que é problema em C#**: atributo `[Fact`/`[Theory` que não fecha na mesma linha e `#if` em arquivo de teste. Blocos `/* */` são descartados antes da leitura.
- **Regra para workflows**: todo `FNN-NN` no `name:` de um passo é uma citação. Não conta se o passo ou o job dele tiver `if:` ou `continue-on-error:`. Exceção: `continue-on-error: true` no passo é a forma de um critério bloqueado, e a citação sai marcada como tolerada.
- **Trecho de um teste**: do atributo até o próximo `[Fact`/`[Theory` ou o fim do arquivo. Se o trecho chama `KnownDefect.StillFails(<card>, ...)`, a citação leva o número do card. Chamada com algo que não seja um número literal é problema, exceto em `StickyNotions.Traceability.Tests`, onde os testes do próprio `KnownDefect` usam uma constante.
- **Amostras**: os textos de exemplo dos testes dos leitores ficam em `tests/StickyNotions.Traceability.Tests/Samples/*.txt`, que a verificação não lê.

### MarkReader

- **Purpose**: ler `.specs/VERIFICACAO.md`.
- **Location**: `tests/StickyNotions.Traceability.Tests/MarkReader.cs`
- **Interfaces**: `Read(text): MarkContent` - marcas (`Id`, `Manual` com motivo ou `Blocked` com card e indicação de roteiro manual) e problemas.
- **Regra**: são problemas uma situação diferente de `manual` e `bloqueado`, motivo vazio, card fora do formato `#N` ou `#N, roteiro manual`, ID repetido e tabela ausente.

### TraceabilityMatrix

- **Purpose**: classificar cada critério e reunir os problemas.
- **Location**: `tests/StickyNotions.Traceability.Tests/TraceabilityMatrix.cs`
- **Interfaces**: `Build(criteria, citations, marks): TraceabilityMatrix` - `Automated`, `ReleaseOnly`, `Manual`, `Blocked`, `Problems`.

| Marca | Citação | Resultado |
| --- | --- | --- |
| nenhuma | ao menos uma em teste ou `ci.yml`, sem `KnownDefect` | automatizado |
| nenhuma | somente em passo do `release.yml` | automatizado, mostrado à parte como "verificado só na Release" |
| nenhuma | nenhuma | problema: sem verificação |
| nenhuma | com `KnownDefect` ou tolerada | problema: falta a marca de bloqueio |
| manual | com ou sem | manual; os testes que o citam cobrem uma parte |
| manual | com `KnownDefect` ou tolerada | problema: deveria estar bloqueado |
| bloqueado #N | ao menos uma com `KnownDefect` do mesmo card | bloqueado |
| bloqueado #N | ao menos uma tolerada, em um passo de workflow | bloqueado |
| bloqueado #N, roteiro manual | com ou sem | bloqueado: o defeito foi visto no roteiro, sem teste que o reproduza |
| bloqueado #N | nenhuma das anteriores | problema: o teste do defeito sumiu |
| qualquer | ID que nenhuma especificação tem | problema: ID inexistente, com arquivo e linha |

### Report

- **Purpose**: transformar a matriz em Markdown (F12-08).
- **Location**: `tests/StickyNotions.Traceability.Tests/Report.cs`
- **Interfaces**: `Write(matrix): string`. `RepositoryTraceabilityTests` o envia para a saída do teste e, se `GITHUB_STEP_SUMMARY` existir, acrescenta-o a esse arquivo.

### KnownDefect

- **Purpose**: manter ativo o teste de um defeito conhecido (D4).
- **Location**: `tests/Shared/KnownDefect.cs`, incluído em todos os projetos por `tests/Directory.Build.props`.
- **Interfaces**: `StillFails(int card, Action test): void`
- **Regra**: se `test` falhar em uma asserção do xUnit (`Xunit.Sdk.IAssertionException`), passa. Se terminar sem erro, falha com "o defeito #N parece corrigido: remova o bloqueio". Qualquer outra exceção sobe, porque indica um teste quebrado.

### TestIsolation

- **Purpose**: impedir que um teste alcance os dados reais (F12-09).
- **Location**: `tests/Shared/TestIsolation.cs`, incluído em todos os projetos.
- **Regra**: um `[ModuleInitializer]` aponta `STICKYNOTIONS_DADOS` para uma pasta temporária única antes do primeiro teste.

### app-completo.ps1

- **Purpose**: provar no executável publicado o que só existe com o processo inteiro.
- **Location**: `tests/app-completo.ps1`
- **Interfaces**: `-Cenario <nome>`; cada cenário é um passo do `ci.yml` com o ID no nome.
- **Regra**: recusa rodar se `GITHUB_ACTIONS` não for `true`. Usa `STICKYNOTIONS_DADOS` em pasta temporária e, no `finally`, encerra só os processos que abriu.
- **Cenários**: F01-06 (reabrir visíveis no lugar e manter escondidos), F10-03 (segunda execução mostra o gerenciador da primeira) e F10-06 (sem post-it visível, abre o gerenciador; com `--inicializacao`, não abre).

### Ajustes no app, sem mudar o comportamento

| Arquivo | Ajuste | Para |
| --- | --- | --- |
| `Shell/StartupRegistration.cs` | Passa de classe estática a instância que recebe o caminho da chave; o app usa a chave de hoje | F10-04 em uma chave de teste |
| `Shell/TrayIcon.cs` | Recebe `StartupRegistration` e expõe o menu como `internal` | F10-02 e F10-04 |
| `Editor/BlockEditor.cs` | O tratador do mouse passa a chamar `internal bool TryOpenLink(Point, ModifierKeys)`, e a abertura usa uma `Action<string>` `internal`, que por padrão abre o navegador | F06-08 sem teclado, mouse nem navegador reais |
| `App.xaml.cs` e `Shell/ExitSequence.cs` | A sequência de "Sair" (gravar, perguntar se falhar, fechar as janelas, encerrar) sai de `App.Shutdown` para uma classe própria, com a pergunta e o encerramento recebidos de fora | F10-05 |

## Data Models

`.specs/VERIFICACAO.md`:

```markdown
| Critério | Situação | Motivo ou card |
| --- | --- | --- |
| F02-08 | manual | Arrastar até o topo depende do gerenciador de janelas do Windows |
```

## Como cada critério sem citação será verificado

Plano inicial para os 42. A conferência dos outros 90 é trabalho da feature (F12-06), e seu resultado fica em `auditoria.md`.

| Critérios | Prova |
| --- | --- |
| F05-07, F05-18, F05-39, F06-06, F06-07 | Testes que já existem em `StickyNotions.Domain.Tests`, renomeados e completados |
| F05-32, F06-01 a F06-04 | Teclas pressionadas no `EditorHost` |
| F06-17 | `Ctrl+Alt+número` no `EditorHost`; `AltGr` exige teclado físico: manual |
| F06-08 | `TryOpenLink` no ponto de um link desenhado no `EditorHost`, com `Ctrl` e sem, e com a abertura substituída |
| F06-25 | Duas partes: o editor não intercepta `Ctrl+C`, `Ctrl+X` e `Ctrl+V`, que são os gestos de `ApplicationCommands.Copy`, `Cut` e `Paste`; e esses comandos, executados no `EditorHost`, dão o resultado descrito. É o caminho que o WPF percorre com a tecla, e satisfaz F12-11; o conteúdo de texto anterior da área de transferência é restaurado |
| F02-03, F02-09, F03-02, F03-05, F03-06, F04-06 | `NoteWindow` real no `StickyNotions.Desktop.Tests` |
| F07-06, F07-07 | `FormattingPopup` real |
| F04-07, F08-02, F08-06, F08-10, F08-11 | `ManagerWindow` real |
| F09-08 | `DataDirectory` com a variável definida |
| F09-09 | Teste em `StickyNotions.Desktop.Tests`: nenhum dos quatro assemblies do app referencia `System.Net.*` |
| F10-02, F10-04 | `TrayIcon` e `StartupRegistration` com chave de teste |
| F10-05 | "Sair" acionado no menu do `TrayIcon`, com `ExitSequence`: o pendente é gravado, as janelas fecham, a visibilidade não muda e o encerramento é pedido |
| F01-06, F10-03, F10-06 | `app-completo.ps1` |
| F11-01, F11-02, F11-03, F11-05, F11-06 | Passos do `ci.yml`, com as verificações que faltam (atalho, chave `Run`, `-ApagarNotas`, hash errado) |
| F11-04 | Passo novo do `release.yml` que confere os arquivos da Release publicada |
| F02-08, F10-01 | Manual: dependem do shell do Windows; o que der para provar por peças também ganha teste |

F09-03 já é citado, mas o fim da sessão do Windows só pode ser provado à mão: vira manual.

### Critérios da própria F12

| Critério | Prova |
| --- | --- |
| F12-01, F12-02, F12-03, F12-10 | `TraceabilityMatrix` e `MarkReader` com amostras, e `RepositoryTraceabilityTests` no repositório real |
| F12-08 | `Report` com uma matriz de cada tipo |
| F12-07 | `KnownDefect` (falha esperada passa; sucesso inesperado falha; outra exceção sobe) e a matriz quando o teste do defeito some |
| F12-09 | Em cada projeto de teste, a pasta de dados está fora de `%APPDATA%`; `app-completo.ps1` recusa rodar fora do CI |
| F12-05 | `RepositoryTraceabilityTests`: nenhum critério de F01 a F11 e F13 sem prova ou marca |
| F12-04, F12-06, F12-11 | Manual: dependem de alguém julgar o texto do PR e se o teste prova o critério. Evidência em `auditoria.md` |

## Error Handling

Os leitores devolvem problemas em vez de lançar exceção, para que uma execução mostre todos. Raiz do repositório não encontrada, nenhuma especificação ou nenhum arquivo de teste lido são falhas imediatas.

## Must never

| # | Mechanism |
| --- | --- |
| N1 | `RepositoryTraceabilityTests` roda no `dotnet test` do check obrigatório; leitura vazia ou formato desconhecido é problema; citação de teste ignorado ou passo opcional não conta |
| N2 | `KnownDefect` mantém o teste ativo, e a matriz exige que a marca e o teste apontem para o mesmo card; retirar um dos dois falha. Limite: se a marca e o teste saírem juntos e outro teste citar o critério, a verificação não percebe; retirar uma marca `bloqueado` exige no PR o card corrigido, e Marlon confere |
| N3 | `TestIsolation` desvia a pasta de dados antes de qualquer teste, e `app-completo.ps1` recusa rodar fora do CI |

## Risks & Concerns

| Concern | Location (file:line) | Impact | Mitigation |
| --- | --- | --- | --- |
| Citar o ID não garante que o teste prove o critério | `tests/StickyNotions.Domain.Tests/BlockCommandsTests.cs:42` | Relatório verde com prova fraca | Conferência um a um registrada em `auditoria.md`, revisada por Marlon no PR |
| Testes de foco e menus podem oscilar no CI | `tests/StickyNotions.Desktop.Tests/EditorMenuTests.cs` | Falha sem defeito | Conferir estado e propriedades, não tempo; o que oscilar vira manual, com o motivo |
| Teste de copiar e colar usa a área de transferência real | `src/StickyNotions.Desktop/Editor/RichClipboard.cs` | Quem roda os testes perde o que tinha copiado | Restaurar o texto anterior; imagens e arquivos copiados não são restaurados |
| `F10-03` usa um nome fixo de instância | `src/StickyNotions.Desktop/App.xaml.cs:15` | Um teste local acionaria o app aberto | Só no CI, depois que o app instalado foi removido |
| O check de formatação já existente alcança os arquivos novos | `.github/workflows/ci.yml` | Falha tardia | `dotnet format` no `Build` do `tasks.md` |
| Não há modelo de ameaças | `docs/agentes/refinement.md` | A etapa pede criá-lo na primeira vez | Dispensado neste card - user: "dispensar sem abrir outro card". A F12 não traz dado, integração nem acesso novo |

## Testes de arquitetura

Além dos três de `ArchitectureTests`, que não mudam:

- Em `StickyNotions.Desktop.Tests`, o único projeto que alcança os quatro assemblies: nenhum deles referencia `System.Net.*` (F09-09).
- Em `StickyNotions.Traceability.Tests`: o próprio `.csproj` não tem `ProjectReference`, porque a verificação lê somente texto.

## Tech Decisions (only non-obvious ones)

| Decision | Choice | Rationale |
| --- | --- | --- |
| Ler o código-fonte ou os assemblies de teste | Código-fonte | Não cria dependência entre projetos de teste e informa arquivo e linha |
| Onde fica o resultado da conferência | `.specs/features/F12-rastreabilidade/auditoria.md`, resumido no PR | 132 linhas são difíceis de revisar só na descrição do PR |
| Critério manual com teste parcial | Conta como manual | F12-11 exige a ação completa; o teste parcial continua útil |
